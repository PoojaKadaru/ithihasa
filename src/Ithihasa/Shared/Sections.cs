namespace Ithihasa.Shared;

public record SectionInfo(string Href, string Icon, string Title, string Blurb);

public static class Sections
{
    public static readonly SectionInfo[] All =
    [
        new("", "🏠", "Home", ""),
        new("ramayana", "🏹", "Ramayana", "The journey of Rama, Sita and Hanuman in seven kandas"),
        new("mahabharata", "⚔️", "Mahabharata", "The great epic of the Pandavas and Kauravas in eighteen parvas"),
        new("gita", "📜", "Bhagavad Gita", "Krishna's eternal teaching to Arjuna, chapter by chapter"),
        new("kurukshetra", "🚩", "Kurukshetra", "The eighteen days of the great war, day by day"),
        new("wisdom", "🌅", "Daily Wisdom", "A verse of timeless wisdom for every day"),
        new("stories", "🎧", "Audio Stories", "Listen to stories from the epics and Puranas"),
        new("lessons", "🌱", "Life Lessons", "What the epics teach us about everyday life"),
        new("gods", "🙏", "Gods & Goddesses", "Deities, their stories and devotional song lyrics"),
        new("quiz", "❓", "Quiz", "Test your knowledge of the epics and the gods"),
    ];
}
