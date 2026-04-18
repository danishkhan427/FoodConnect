using System.Globalization;
using System.Text.Json;

namespace FoodConnect.UI.Helpers;

public static class DateTimeDisplayHelper
{
    private static readonly TimeZoneInfo PakistanTimeZone = ResolvePakistanTimeZone();
    private const string DefaultFormat = "dd/MM/yyyy hh:mm tt";

    public static string FormatPakistan(DateTime dateTime, string? format = null)
    {
        var utc = dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
        };

        var pakistanTime = TimeZoneInfo.ConvertTimeFromUtc(utc, PakistanTimeZone);
        return pakistanTime.ToString(format ?? DefaultFormat);
    }

    public static string FormatPakistan(JsonElement value, string? format = null, string fallback = "N/A")
    {
        if (value.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(
                value.GetString(),
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var parsed))
        {
            return FormatPakistan(parsed.UtcDateTime, format);
        }

        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var unixMs))
        {
            var utc = DateTimeOffset.FromUnixTimeMilliseconds(unixMs).UtcDateTime;
            return FormatPakistan(utc, format);
        }

        if (value.TryGetDateTime(out var date))
        {
            return FormatPakistan(date, format);
        }

        return fallback;
    }

    private static TimeZoneInfo ResolvePakistanTimeZone()
    {
        // Windows ID
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            // Continue to IANA fallback
        }
        catch (InvalidTimeZoneException)
        {
            // Continue to IANA fallback
        }

        // Linux/macOS/Browser IANA ID
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Karachi");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }
}
