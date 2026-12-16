-- Ithihasa database schema for Supabase (PostgreSQL).
-- Run this first in the Supabase dashboard: SQL Editor > New query > paste > Run.
-- Then run seed.sql to load the gods, sample lyrics and quiz questions.

-- ---------- Tables ----------

create table if not exists public.deities (
  slug        text primary key,
  name        text not null,
  sanskrit    text,
  type        text not null default 'god' check (type in ('god', 'goddess')),
  emoji       text,
  color       text,
  abode       text,
  mount       text,
  consort     text,
  weapon      text,
  description text,
  epic_role   text,
  epics       text[] not null default '{}',
  created_at  timestamptz not null default now()
);

create table if not exists public.songs (
  id          bigint generated always as identity primary key,
  deity_slug  text not null references public.deities (slug) on update cascade on delete cascade,
  title       text not null check (char_length(title) between 1 and 200),
  language    text,
  lyrics      text not null check (char_length(lyrics) between 1 and 20000),
  meaning     text,
  author      text,
  created_by  uuid default auth.uid() references auth.users (id) on delete set null,
  created_at  timestamptz not null default now(),
  updated_at  timestamptz not null default now()
);

create index if not exists songs_deity_slug_idx on public.songs (deity_slug);

create table if not exists public.quiz_questions (
  id           bigint generated always as identity primary key,
  category     text not null check (category in ('ramayana', 'mahabharata', 'gita', 'gods')),
  question     text not null,
  options      text[] not null check (cardinality(options) between 2 and 6),
  answer_index int not null check (answer_index >= 0),
  explanation  text,
  created_at   timestamptz not null default now(),
  check (answer_index < cardinality(options))
);

create index if not exists quiz_questions_category_idx on public.quiz_questions (category);

create table if not exists public.quiz_scores (
  id          bigint generated always as identity primary key,
  player_name text not null check (char_length(player_name) between 1 and 40),
  category    text not null default '',
  score       int not null check (score >= 0),
  total       int not null check (total between 1 and 50),
  created_at  timestamptz not null default now(),
  check (score <= total)
);

create index if not exists quiz_scores_score_idx on public.quiz_scores (score desc, created_at);

-- Keep songs.updated_at current.
create or replace function public.touch_updated_at() returns trigger
language plpgsql as $$
begin
  new.updated_at = now();
  return new;
end;
$$;

drop trigger if exists songs_touch_updated_at on public.songs;
create trigger songs_touch_updated_at before update on public.songs
  for each row execute function public.touch_updated_at();

-- ---------- API access (grants) ----------
-- Supabase exposes tables through its REST API. Grant only what the app needs.

grant usage on schema public to anon, authenticated;
grant select on public.deities, public.songs, public.quiz_questions, public.quiz_scores to anon, authenticated;
grant insert, update, delete on public.songs to authenticated;
grant insert on public.quiz_scores to anon, authenticated;

-- ---------- Row Level Security ----------
-- Everyone can read. Only signed-in users can add, edit or delete lyrics.
-- Anyone can submit a quiz score. Gods and quiz questions are edited in the dashboard.

alter table public.deities        enable row level security;
alter table public.songs          enable row level security;
alter table public.quiz_questions enable row level security;
alter table public.quiz_scores    enable row level security;

drop policy if exists "Deities are public" on public.deities;
create policy "Deities are public" on public.deities for select to anon, authenticated using (true);

drop policy if exists "Songs are public" on public.songs;
create policy "Songs are public" on public.songs for select to anon, authenticated using (true);

drop policy if exists "Signed-in users add songs" on public.songs;
create policy "Signed-in users add songs" on public.songs for insert to authenticated with check (true);

drop policy if exists "Signed-in users edit songs" on public.songs;
create policy "Signed-in users edit songs" on public.songs for update to authenticated using (true) with check (true);

drop policy if exists "Signed-in users delete songs" on public.songs;
create policy "Signed-in users delete songs" on public.songs for delete to authenticated using (true);

drop policy if exists "Quiz questions are public" on public.quiz_questions;
create policy "Quiz questions are public" on public.quiz_questions for select to anon, authenticated using (true);

drop policy if exists "Scores are public" on public.quiz_scores;
create policy "Scores are public" on public.quiz_scores for select to anon, authenticated using (true);

drop policy if exists "Anyone can submit a score" on public.quiz_scores;
create policy "Anyone can submit a score" on public.quiz_scores for insert to anon, authenticated with check (true);

-- Tip: to let only yourself edit lyrics, turn off new sign-ups after creating your account
-- (Authentication > Sign In / Providers > "Allow new users to sign up"), or change the songs
-- policies above to check (created_by = auth.uid()).
