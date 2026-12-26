using System.Text.RegularExpressions;

namespace WhereDidMyMoneyGo.Api.Core.Extensions;

public static partial class ConfigurationExtensions
{
    [GeneratedRegex(@"\$\{([^}]+)\}")]
    private static partial Regex PlaceholderPattern();

    /// <summary>
    /// Αντικαθιστά κάθε ${VAR} με την τιμή της αντίστοιχης environment variable.
    /// Πετάει exception αν η μεταβλητή δεν υπάρχει — καλύτερα να σκάσει στο startup
    /// παρά να τρέχει η εφαρμογή με λάθος ρυθμίσεις.
    /// </summary>
    public static string ResolvePlaceholders(this string value)
        => PlaceholderPattern().Replace(value, match =>
        {
            var name = match.Groups[1].Value;
            var env = Environment.GetEnvironmentVariable(name);

            if (string.IsNullOrEmpty(env))
                throw new InvalidOperationException(
                    $"Environment variable '{name}' is not set. Check your .env file.");

            return env;
        });

    public static string GetRequiredConnectionString(this IConfiguration configuration, string name)
    {
        var value = configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Connection string '{name}' not found.");

        return value.ResolvePlaceholders();
    }
}