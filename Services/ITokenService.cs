using CompanyManagement.Api.Models;

namespace CompanyManagement.Api.Services;

public interface ITokenService
{
    (string Token, DateTime Expiration) CreateToken(ApplicationUser user, IList<string> roles);
}
