using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ithihasa.Services;

public static class Json
{
    // Supabase (PostgREST) and the bundled data files both use snake_case.
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}
