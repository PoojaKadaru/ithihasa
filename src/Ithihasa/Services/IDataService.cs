using Ithihasa.Models;

namespace Ithihasa.Services;

/// <summary>
/// Gods, song lyrics and quiz data. Backed by Supabase when it is configured in
/// wwwroot/appsettings.json, otherwise by the browser's local storage.
/// </summary>
public interface IDataService
{
    bool IsCloud { get; }

    /// <summary>True when the current user may add, edit or delete lyrics.</summary>
    bool CanEdit { get; }

    Task<List<Deity>> GetDeitiesAsync();
    Task<Deity?> GetDeityAsync(string slug);

    Task<List<Song>> GetSongsAsync(string deitySlug);
    Task<Song> AddSongAsync(Song song);
    Task<Song> UpdateSongAsync(Song song);
    Task DeleteSongAsync(long id);

    Task<List<QuizQuestion>> GetQuizQuestionsAsync(string? category = null);
    Task SaveScoreAsync(QuizScore score);
    Task<List<QuizScore>> GetTopScoresAsync(int count = 10);
}
