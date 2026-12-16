using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Ithihasa.Services;

/// <summary>Email + password sign-in against Supabase Auth (GoTrue REST API).</summary>
public class AuthService(SupabaseOptions options, BrowserStorage storage)
{
    private const string StorageKey = "ithihasa.session";
    private readonly HttpClient _http = new();
    private Session? _session;
    private Task? _init;

    public event Action? Changed;

    public bool IsSignedIn => _session is not null;
    public string? Email => _session?.User?.Email;

    /// <summary>Loads the saved session once; every caller awaits the same load.</summary>
    public Task InitializeAsync() => _init ??= options.IsConfigured ? LoadAsync() : Task.CompletedTask;

    private async Task LoadAsync()
    {
        _session = await storage.GetAsync<Session>(StorageKey);
        if (_session is not null && _session.ExpiresAtUtc < DateTimeOffset.UtcNow.AddMinutes(1))
            await RefreshAsync();
    }

    /// <summary>
    /// The signed-in user's JWT, or null when signed out. Publishable (sb_publishable_…) keys are
    /// not JWTs, so they go only in the apikey header and never as a bearer token.
    /// </summary>
    public async Task<string?> GetAccessTokenAsync()
    {
        await InitializeAsync();
        if (_session is not null && _session.ExpiresAtUtc < DateTimeOffset.UtcNow.AddMinutes(1))
            await RefreshAsync();
        return _session?.AccessToken;
    }

    public Task<string?> SignInAsync(string email, string password) =>
        TokenRequest("password", new { email, password });

    public async Task<string?> SignUpAsync(string email, string password)
    {
        var res = await Send(HttpMethod.Post, "signup", new { email, password });
        if (!res.IsSuccessStatusCode) return await ErrorText(res);
        var body = await res.Content.ReadFromJsonAsync<Session>(Json.Options);
        if (body?.AccessToken is { Length: > 0 })
        {
            await Save(body);
            return null;
        }
        return "Account created. Check your email to confirm it, then sign in.";
    }

    public async Task SignOutAsync()
    {
        if (_session is not null)
        {
            try { await Send(HttpMethod.Post, "logout", null, _session.AccessToken); } catch { /* best effort */ }
        }
        _session = null;
        await storage.RemoveAsync(StorageKey);
        Changed?.Invoke();
    }

    private async Task RefreshAsync()
    {
        var error = _session?.RefreshToken is { } rt
            ? await TokenRequest("refresh_token", new { refresh_token = rt })
            : "no refresh token";
        if (error is not null)
        {
            _session = null;
            await storage.RemoveAsync(StorageKey);
            Changed?.Invoke();
        }
    }

    private async Task<string?> TokenRequest(string grantType, object body)
    {
        var res = await Send(HttpMethod.Post, $"token?grant_type={grantType}", body);
        if (!res.IsSuccessStatusCode) return await ErrorText(res);
        var session = await res.Content.ReadFromJsonAsync<Session>(Json.Options);
        if (session is null) return "Unexpected response from Supabase.";
        await Save(session);
        return null;
    }

    private async Task Save(Session session)
    {
        session.ExpiresAtUtc = DateTimeOffset.UtcNow.AddSeconds(session.ExpiresIn);
        _session = session;
        await storage.SetAsync(StorageKey, session);
        Changed?.Invoke();
    }

    private Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body, string? bearer = null)
    {
        var req = new HttpRequestMessage(method, $"{options.Url!.TrimEnd('/')}/auth/v1/{path}");
        req.Headers.Add("apikey", options.PublishableKey);
        if (bearer is not null) req.Headers.Add("Authorization", $"Bearer {bearer}");
        if (body is not null) req.Content = JsonContent.Create(body);
        return _http.SendAsync(req);
    }

    private static async Task<string> ErrorText(HttpResponseMessage res)
    {
        try
        {
            var err = await res.Content.ReadFromJsonAsync<AuthError>(Json.Options);
            return err?.ErrorDescription ?? err?.Msg ?? err?.Message ?? $"Error {(int)res.StatusCode}";
        }
        catch
        {
            return $"Error {(int)res.StatusCode}";
        }
    }

    private class Session
    {
        public string AccessToken { get; set; } = "";
        public string? RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
        public DateTimeOffset ExpiresAtUtc { get; set; }
        public SessionUser? User { get; set; }
    }

    private class SessionUser
    {
        public string? Email { get; set; }
    }

    private class AuthError
    {
        [JsonPropertyName("error_description")] public string? ErrorDescription { get; set; }
        public string? Msg { get; set; }
        public string? Message { get; set; }
    }
}
