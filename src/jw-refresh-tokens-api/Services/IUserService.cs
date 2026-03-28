namespace jw_refresh_tokens_api.Services;

using jw_refresh_tokens_api.Entities;
using jw_refresh_tokens_api.Models.Users;

public interface IUserService
{
    AuthenticateResponse Authenticate(AuthenticateRequest model, string ipAddress);
    AuthenticateResponse RefreshToken(string token, string ipAddress);
    void RevokeToken(string token, string ipAddress);
    IEnumerable<User> GetAll();
    User GetById(int id);
}
