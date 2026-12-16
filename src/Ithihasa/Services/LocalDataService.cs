using Ithihasa.Models;

namespace Ithihasa.Services;

/// <summary>
/// Offline mode used when Supabase is not configured: data lives in this browser's
/// local storage and starts from the seed files in wwwroot/data.
/// </summary>
public class LocalDataService(ContentService content, BrowserStorage storage) : IDataService
{
    private const string SongsKey = "ithihasa.songs";
    private const string ScoresKey = "ithihasa.scores";

    public bool IsCloud => false;
    public bool CanEdit => true;

    public Task<List<Deity>> GetDeitiesAsync() => content.SeedDeities();

    public async Task<Deity?> GetDeityAsync(string slug) =>
        (await content.SeedDeities()).FirstOrDefault(d => d.Slug == slug);

    public async Task<List<Song>> GetSongsAsync(string deitySlug) =>
        (await AllSongs()).Where(s => s.DeitySlug == deitySlug).OrderBy(s => s.Title).ToList();

    public async Task<Song> AddSongAsync(Song song)
    {
        var all = await AllSongs();
        song.Id = (all.Count == 0 ? 0 : all.Max(s => s.Id ?? 0)) + 1;
        song.CreatedAt = DateTimeOffset.UtcNow;
        all.Add(song);
        await storage.SetAsync(SongsKey, all);
        return song;
    }

    public async Task<Song> UpdateSongAsync(Song song)
    {
        var all = await AllSongs();
        var i = all.FindIndex(s => s.Id == song.Id);
        if (i < 0) throw new InvalidOperationException("Song not found.");
        all[i] = song;
        await storage.SetAsync(SongsKey, all);
        return song;
    }

    public async Task DeleteSongAsync(long id)
    {
        var all = await AllSongs();
        all.RemoveAll(s => s.Id == id);
        await storage.SetAsync(SongsKey, all);
    }

    public async Task<List<QuizQuestion>> GetQuizQuestionsAsync(string? category = null)
    {
        var all = await content.SeedQuiz();
        return string.IsNullOrEmpty(category) ? all : all.Where(q => q.Category == category).ToList();
    }

    public async Task SaveScoreAsync(QuizScore score)
    {
        var all = await storage.GetAsync<List<QuizScore>>(ScoresKey) ?? [];
        score.CreatedAt = DateTimeOffset.UtcNow;
        all.Add(score);
        await storage.SetAsync(ScoresKey, all);
    }

    public async Task<List<QuizScore>> GetTopScoresAsync(int count = 10) =>
        (await storage.GetAsync<List<QuizScore>>(ScoresKey) ?? [])
            .OrderByDescending(s => s.Score).ThenBy(s => s.CreatedAt).Take(count).ToList();

    private async Task<List<Song>> AllSongs()
    {
        var saved = await storage.GetAsync<List<Song>>(SongsKey);
        if (saved is not null) return saved;
        var seed = (await content.SeedSongs()).Select((s, i) => { s.Id = i + 1; return s; }).ToList();
        await storage.SetAsync(SongsKey, seed);
        return seed;
    }
}
