namespace WhereDidMyMoneyGo.Api.Core.Security;

public class BCryptPasswordHasher : IPasswordHasher
{
    // 12 = ~250ms ανά hash σε σύγχρονο CPU. Αρκετά αργό για να εμποδίζει
    // brute force, αρκετά γρήγορο για να μη χαλάει το UX του login.
    private const int WorkFactor = 12;

    public string Hash(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Ο hash δεν είναι έγκυρο BCrypt format — π.χ. placeholder από
            // χειροκίνητο INSERT. Δεν σκάμε, απλώς αποτυγχάνει το login.
            return false;
        }
    }
}