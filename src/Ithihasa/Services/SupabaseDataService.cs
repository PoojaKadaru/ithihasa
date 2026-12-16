using System.Net.Http.Json;
using Ithihasa.Models;

namespace Ithihasa.Services;

/// <summary>Talks to Supabase's auto-generated REST API (PostgREST). See supabase/schema.sql.</summary>
public class SupabaseDataService(SupabaseOptions options, AuthService auth) : IDataService
{
    private readonly HttpClient _http = new();

    public bool IsCloud => true;
    public bool CanEdit => auth.IsSignedIn;

    public async Task<List<Deity>> GetDeitiesAsync() =>
        await Get<List<Deity>>("deities?select=*&order=type.desc,name.asc") ?? [];

    public async Task<Deity?> GetDeityAsync(string slug) =>
        (await Get<List<Deity>>($"deities?select=*&slug=eq.{Uri.EscapeDataString(slug)}"))?.FirstOrDefault();

    public async Task<List<Song>> GetSongsAsync(string deitySlug) =>
        await Get<List<Song>>($"songs?select=*&deity_slug=eq.{Uri.EscapeDataString(deitySlug)}&order=title.asc") ?? [];

    public async Task<Song> AddSongAsync(Song song)
    {
        var body = Clone(song);
        body.Id = null;
        body.CreatedAt = null;
        return (await Send<List<Song>>(HttpMethod.Post, "songs", body))!.Single();
    }

    public async Task<Song> UpdateSongAsync(Song song)
    {
        var body = Clone(song);
        body.Id = null;
        body.CreatedAt = null;
        return (await Send<List<Song>>(HttpMethod.Patch, $"songs?id=eq.{song.Id}", body))!.Single();
    }

    public Task DeleteSongAsync(long id) => Send<object>(HttpMethod.Delete, $"songs?id=eq.{id}", null);

    public async Task<List<QuizQuestion>> GetQuizQuestionsAsync(string? category = null)
    {
        var filter = string.IsNullOrEmpty(category) ? "" : $"&category=eq.{Uri.EscapeDataString(category)}";
        return await Get<List<QuizQuestion>>($"quiz_questions?select=*{filter}") ?? [];
    }

    public Task SaveScoreAsync(QuizScore score)
    {
        var body = new QuizScore { PlayerName = score.PlayerName, Category = score.Category, Score = score.Score, Total = score.Total };
        return Send<object>(HttpMethod.Post, "quiz_scores", body, returnRepresentation: false);
    }

    public async Task<List<QuizScore>> GetTopScoresAsync(int count = 10) =>
        await Get<List<QuizScore>>($"quiz_scores?select=*&order=score.desc,created_at.asc&limit={count}") ?? [];

    private Task<T?> Get<T>(string path) => Send<T>(HttpMethod.Get, path, null);

    private async Task<T?> Send<T>(HttpMethod method, string path, object? body, bool returnRepresentation = true)
    {
        var req = new HttpRequestMessage(method, $"{options.Url!.TrimEnd('/')}/rest/v1/{path}");
        req.Headers.Add("apikey", options.PublishableKey);
        if (await auth.GetAccessTokenAsync() is { } token)
            req.Headers.Add("Authorization", $"Bearer {token}");
        if (body is not null)
        {
            req.Content = JsonContent.Create(body, body.GetType(), options: Json.Options);
            req.Headers.Add("Prefer", returnRepresentation ? "return=representation" : "return=minimal");
        }

        var res = await _http.SendAsync(req);
        if (!res.IsSuccessStatusCode)
        {
            var text = await res.Content.ReadAsStringAsync();
            throw new InvalidOperationException(res.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden =>
                    "You need to sign in to make changes.",
                _ => $"Supabase error {(int)res.StatusCode}: {text}",
            });
        }

        if (method == HttpMethod.Delete || !returnRepresentation || res.Content.Headers.ContentLength == 0)
            return default;
        return await res.Content.ReadFromJsonAsync<T>(Json.Options);
    }

    private static Song Clone(Song s) => new()
    {
        Id = s.Id, DeitySlug = s.DeitySlug, Title = s.Title, Language = s.Language,
        Lyrics = s.Lyrics, Meaning = s.Meaning, Author = s.Author, CreatedAt = s.CreatedAt,
    };
}
