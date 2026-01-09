using AuthLab.API.Models;

namespace AuthLab.API.Services;

public interface ITokenService
{
    string CreateAccessToken(User user);
    RefreshToken CreateRefreshToken(int userId);
}
