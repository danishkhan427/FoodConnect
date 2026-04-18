namespace FoodConnect.Shared.Validation;

/// <summary>
/// Validates and normalizes restaurant contact numbers (digits; optional leading +).
/// </summary>
public static class ContactPhoneValidator
{
    public const int MinDigits = 10;
    public const int MaxDigits = 15;

    public static int CountDigits(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;
        return value.Count(char.IsDigit);
    }

    public static bool IsValid(string? value)
    {
        var n = CountDigits(value);
        return n >= MinDigits && n <= MaxDigits;
    }

    /// <summary>
    /// Stores as +digits or digits only (no spaces).
    /// </summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;
        var t = value.Trim();
        var hasPlus = t.StartsWith('+');
        var digits = new string(t.Where(char.IsDigit).ToArray());
        if (digits.Length == 0)
            return string.Empty;
        return hasPlus ? "+" + digits : digits;
    }
}
