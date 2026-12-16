# 🪔 Ithihasa

**इतिहास — "thus indeed it happened."** A Progressive Web App about the Indian epics, built with **.NET 10 Blazor WebAssembly** and **Supabase**. It runs in any browser and installs on Android and iPhone like a native app.

## Sections

| Section | What's inside |
| --- | --- |
| 🏹 **Ramayana** | Introduction, the 7 kandas with key events, key characters, and the gods in the Ramayana |
| ⚔️ **Mahabharata** | The 18 parvas, key characters, and the gods in the Mahabharata |
| 📜 **Bhagavad Gita** | All 18 chapters with a summary and a key verse (transliteration and translation) |
| 🚩 **Kurukshetra** | Facts about the war and a day-by-day timeline of all 18 days, filterable by commander |
| 🌅 **Daily Wisdom** | A different verse each day, plus "another", listen and share |
| 🎧 **Audio Stories** | Stories read aloud with the device's text-to-speech (Hanuman's leap, Shabari, Prahlada…) |
| 🌱 **Life Lessons** | Practical lessons from the epics |
| 🙏 **Gods & Goddesses** | 18 deities with abode, vahana, consort, weapons and their role in the epics. **Add, edit and delete song lyrics** for each deity |
| ❓ **Quiz** | 40 questions in 4 topics, 10 random per round, with explanations and a leaderboard (stored in Supabase) |

## How data works

The app has two modes, picked automatically from `src/Ithihasa/wwwroot/appsettings.json`:

* **Offline mode** (no Supabase settings): gods, lyrics and quiz come from the JSON files in `wwwroot/data`. Lyrics you add and quiz scores are saved in the browser's local storage on that device only.
* **Supabase mode**: gods, lyrics, quiz questions and scores live in your Supabase database and are shared across every device. Anyone can read; only signed-in users can add, edit or delete lyrics.

Read-only content (epic summaries, Gita, Kurukshetra, wisdom, stories, lessons) is always bundled with the app, so it works offline once installed.

## Run it locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd src/Ithihasa
dotnet watch
```

Open the URL it prints (e.g. http://localhost:5000). The app starts in offline mode.

## Connect Supabase

1. Create a free project at [supabase.com](https://supabase.com).
2. In the dashboard open **SQL Editor**, paste and run [`supabase/schema.sql`](supabase/schema.sql), then [`supabase/seed.sql`](supabase/seed.sql). Both are safe to run again.
3. Open **Project Settings → API Keys** and copy the **Project URL** and the **publishable key** (`sb_publishable_…`; the legacy `anon` key also works). Never use the secret / `service_role` key in this app.
4. Put them in `src/Ithihasa/wwwroot/appsettings.json`:

   ```json
   {
     "Supabase": {
       "Url": "https://YOUR-PROJECT.supabase.co",
       "PublishableKey": "sb_publishable_..."
     }
   }
   ```

   The publishable key is designed to be public; Row Level Security in `schema.sql` protects the data.
5. Run the app, tap **Sign in → Create account**, confirm the email Supabase sends, and sign in. You can now manage lyrics on the Gods pages.
6. To make yourself the only editor, turn off **Authentication → Sign In / Providers → Allow new users to sign up** after creating your account.

To add more gods or quiz questions, use the Supabase **Table Editor**, or edit `wwwroot/data/*.json` and regenerate the seed with `python3 scripts/generate_seed.py`.

### Database tables

| Table | Purpose |
| --- | --- |
| `deities` | Gods and goddesses (public read) |
| `songs` | Song lyrics per deity (public read; signed-in users insert, update, delete) |
| `quiz_questions` | Quiz bank by category: `ramayana`, `mahabharata`, `gita`, `gods` (public read) |
| `quiz_scores` | Leaderboard (public read; anyone can add a score) |

## Install on your phone

The app must be served over HTTPS to be installable. The included workflow publishes it to GitHub Pages:

1. **Settings → Pages → Source: GitHub Actions**. (GitHub Pages on a private repository needs a paid GitHub plan; otherwise make the repo public or use another static host such as Azure Static Web Apps, Netlify or Cloudflare Pages with the `out/wwwroot` folder.)
2. Optional: **Settings → Secrets and variables → Actions → Variables**, add `SUPABASE_URL` and `SUPABASE_PUBLISHABLE_KEY`.
3. **Actions → Deploy to GitHub Pages → Run workflow**.
4. On the phone, open the site and choose **Install app** (Android Chrome) or **Share → Add to Home Screen** (iPhone Safari).

## Project layout

```
src/Ithihasa/
  Pages/            One Razor page per section (Gods, GodDetail, Quiz, Gita, …)
  Shared/           Reusable components (EpicPage, DeityCard, SpeakButton, …)
  Layout/           App shell: sidebar on desktop, bottom tab bar on phones
  Services/         ContentService (bundled JSON), IDataService with Supabase and local-storage versions, AuthService
  Models/           Data models
  wwwroot/data/     Content and seed data (JSON)
  wwwroot/js/       Text-to-speech and share helpers
supabase/           schema.sql and seed.sql
scripts/            generate_seed.py (builds seed.sql from the JSON files)
```

The app calls Supabase's REST API (PostgREST) and Auth API directly with `HttpClient`, which keeps the download small.

## Content note

Summaries are based on Valmiki's Ramayana, Vyasa's Mahabharata and the Bhagavad Gita, simplified for easy reading. Details differ between regional retellings. Seed lyrics are traditional mantras and stotras in the public domain.
