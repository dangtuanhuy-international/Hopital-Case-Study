namespace Hospital.Admin.Desktop.Services;
public sealed class TokenStore
{
    private readonly object _gate = new(); private string? _accessToken; private string? _refreshToken;
    public string? AccessToken { get { lock (_gate) return _accessToken; } }
    public string? RefreshToken { get { lock (_gate) return _refreshToken; } }
    public DateTimeOffset ExpiresAt { get; private set; }
    public void Set(string access, string? refresh, int expiresIn) { lock (_gate) { _accessToken = access; _refreshToken = refresh; ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn); } }
    public void Clear() { lock (_gate) { _accessToken = _refreshToken = null; ExpiresAt = default; } }
}
public sealed class SessionEvents { public event EventHandler? Unauthorized; public void RaiseUnauthorized() => Unauthorized?.Invoke(this, EventArgs.Empty); }
