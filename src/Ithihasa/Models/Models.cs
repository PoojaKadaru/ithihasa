namespace Ithihasa.Models;

public class Deity
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Sanskrit { get; set; }
    public string Type { get; set; } = "god"; // god | goddess
    public string? Emoji { get; set; }
    public string? Color { get; set; }
    public string? Abode { get; set; }
    public string? Mount { get; set; }
    public string? Consort { get; set; }
    public string? Weapon { get; set; }
    public string? Description { get; set; }
    public string? EpicRole { get; set; }
    public string[] Epics { get; set; } = [];
}

public class Song
{
    public long? Id { get; set; }
    public string DeitySlug { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Language { get; set; }
    public string Lyrics { get; set; } = "";
    public string? Meaning { get; set; }
    public string? Author { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}

public class QuizQuestion
{
    public long? Id { get; set; }
    public string Category { get; set; } = "";
    public string Question { get; set; } = "";
    public string[] Options { get; set; } = [];
    public int AnswerIndex { get; set; }
    public string? Explanation { get; set; }
}

public class QuizScore
{
    public long? Id { get; set; }
    public string PlayerName { get; set; } = "";
    public string Category { get; set; } = "";
    public int Score { get; set; }
    public int Total { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}

// ---------- Static content (wwwroot/data/*.json) ----------

public record Character(string Name, string Role);

public record EpicSection(string Name, string Summary, string[] KeyEvents);

public class EpicContent
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Intro { get; set; } = "";
    public string SectionLabel { get; set; } = "";
    public List<EpicSection> Sections { get; set; } = [];
    public List<Character> Characters { get; set; } = [];
}

public record KeyVerse(string Reference, string Sanskrit, string Translation);

public class GitaChapter
{
    public int Number { get; set; }
    public string Name { get; set; } = "";
    public string SanskritName { get; set; } = "";
    public int Verses { get; set; }
    public string Summary { get; set; } = "";
    public KeyVerse? KeyVerse { get; set; }
}

public record BattleDay(int Day, string Commander, string Title, string[] Events);

public class KurukshetraContent
{
    public string Intro { get; set; } = "";
    public List<string> Facts { get; set; } = [];
    public List<BattleDay> Days { get; set; } = [];
}

public record Wisdom(string Text, string Source);

public record Story(string Id, string Title, string Source, string Emoji, string Text);

public record LifeLesson(string Title, string Source, string Story, string Lesson);
