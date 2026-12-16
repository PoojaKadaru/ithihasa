namespace Ithihasa.Services;

public class SupabaseOptions
{
    public string? Url { get; set; }
    public string? PublishableKey { get; set; }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(Url) && !string.IsNullOrWhiteSpace(PublishableKey);
}
