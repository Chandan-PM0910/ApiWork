public interface IJwtService
{
    string GenerateAccessToken(ApplicationUser user);

    string GenerateRefreshToken();
}