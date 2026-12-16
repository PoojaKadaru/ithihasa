using System.Collections.Concurrent;
using System.Net.Http.Json;
using Ithihasa.Models;

namespace Ithihasa.Services;

/// <summary>Loads the read-only content bundled in wwwroot/data (cached offline by the service worker).</summary>
public class ContentService(HttpClient http)
{
    private readonly ConcurrentDictionary<string, object> _cache = new();

    private async Task<T> Load<T>(string file) where T : class
    {
        if (_cache.TryGetValue(file, out var hit)) return (T)hit;
        var data = await http.GetFromJsonAsync<T>($"data/{file}", Json.Options)
                   ?? throw new InvalidOperationException($"Could not load {file}");
        _cache[file] = data;
        return data;
    }

    public Task<EpicContent> Ramayana() => Load<EpicContent>("ramayana.json");
    public Task<EpicContent> Mahabharata() => Load<EpicContent>("mahabharata.json");
    public Task<List<GitaChapter>> Gita() => Load<List<GitaChapter>>("gita.json");
    public Task<KurukshetraContent> Kurukshetra() => Load<KurukshetraContent>("kurukshetra.json");
    public Task<List<Wisdom>> Wisdom() => Load<List<Wisdom>>("wisdom.json");
    public Task<List<Story>> Stories() => Load<List<Story>>("stories.json");
    public Task<List<LifeLesson>> Lessons() => Load<List<LifeLesson>>("lessons.json");

    // Seed data used by the offline (no Supabase) mode.
    public Task<List<Deity>> SeedDeities() => Load<List<Deity>>("deities.json");
    public Task<List<Song>> SeedSongs() => Load<List<Song>>("songs.json");
    public Task<List<QuizQuestion>> SeedQuiz() => Load<List<QuizQuestion>>("quiz.json");

    public async Task<Wisdom> WisdomOfTheDay(DateTime? date = null)
    {
        var all = await Wisdom();
        var d = date ?? DateTime.Today;
        return all[(d.Year * 400 + d.DayOfYear) % all.Count];
    }
}
