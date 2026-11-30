using System.Text.RegularExpressions;

namespace Web.Common;

internal static partial class ClinicMobile
{
    [GeneratedRegex(@"\A(?:0|\+98|0098)?(9[0-9]{9})\z", RegexOptions.CultureInvariant)]
    private static partial Regex IranianMobile();

    public static string? Normalize(string? number)
    {
        if (number is null || number.Length > 32) return null;
        var ascii = string.Concat(number.Trim().Select(c => c switch
        {
            >= '۰' and <= '۹' => (char)('0' + c - '۰'),
            >= '٠' and <= '٩' => (char)('0' + c - '٠'),
            _ => c
        }));
        var match = IranianMobile().Match(ascii);
        return match.Success ? "+98" + match.Groups[1].Value : null;
    }
}
