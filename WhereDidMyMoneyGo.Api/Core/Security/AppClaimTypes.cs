namespace WhereDidMyMoneyGo.Api.Core.Security;

/// <summary>
/// Σύντομα ονόματα claims. Χρησιμοποιούμε δικά μας αντί για τα μακρουλά
/// ClaimTypes.* URIs του .NET, ώστε το JWT payload να μένει μικρό και ευανάγνωστο.
/// </summary>
public static class AppClaimTypes
{
    public const string UserId = "uid";
    public const string Email = "email";
    public const string Role = "role";
    public const string Capability = "cap";
}