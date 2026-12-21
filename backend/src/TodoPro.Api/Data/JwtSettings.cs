namespace TodoPro.Api.Data;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 10;
    public int RefreshTokenDays { get; set; } = 7;
    public bool CookieSecure { get; set; }
    public string CookieSameSite { get; set; } = "Lax";
}