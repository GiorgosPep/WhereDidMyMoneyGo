using WhereDidMyMoneyGo.Api.Model;

namespace WhereDidMyMoneyGo.Api.Core.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user, IEnumerable<string> capabilities);
}