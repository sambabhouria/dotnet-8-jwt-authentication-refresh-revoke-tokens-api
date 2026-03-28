namespace jw_refresh_tokens_api.Authorization;

using jw_refresh_tokens_api.Entities;

public interface IJwtUtils
{
    public string GenerateJwtToken(User user);
    public int? ValidateJwtToken(string token, bool validateLifetime = true);
    public RefreshToken GenerateRefreshToken(string ipAddress);
}
