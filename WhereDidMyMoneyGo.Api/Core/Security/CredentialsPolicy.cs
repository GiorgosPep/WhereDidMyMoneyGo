using System.Net.Mail;
using WhereDidMyMoneyGo.Api.Core.Exceptions;

namespace WhereDidMyMoneyGo.Api.Core.Security;

public static class PasswordPolicy
{
    public const int MinLength = 8;

    public static void Validate(string password, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException(fieldName, "Password is required.");
        }

        if (password.Length < MinLength)
        {
            throw new ValidationException(fieldName, $"Password must be at least {MinLength} characters long.");
        }

        if (!password.Any(char.IsDigit) || !password.Any(char.IsLetter))
        {
            throw new ValidationException(fieldName, "Password must contain at least one letter and one digit.");
        }
    }
}

public static class EmailPolicy
{
    public const int MaxLength = 256;

    public static string Normalize(string email)
    {
        return (email ?? string.Empty).Trim().ToLowerInvariant();
    }

    public static void Validate(string email, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException(fieldName, "Email is required.");
        }

        if (email.Length > MaxLength)
        {
            throw new ValidationException(fieldName, "Email is too long.");
        }

        if (!MailAddress.TryCreate(email, out _))
        {
            throw new ValidationException(fieldName, "Invalid email format.");
        }
    }
}