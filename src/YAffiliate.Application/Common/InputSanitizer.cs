using System.Text.RegularExpressions;

namespace YAffiliate.Application.Common;

public static class InputSanitizer
{
    /// <summary>
    /// Removes HTML tags and common script injection patterns from the specified input string.
    /// </summary>
    /// <remarks>This method is intended to reduce the risk of cross-site scripting (XSS) by removing HTML
    /// tags and specific script-related keywords. It does not guarantee complete protection against all forms of
    /// injection or malicious content. For critical security scenarios, consider using a comprehensive HTML
    /// sanitizer.</remarks>
    /// <param name="input">The input string to sanitize. Can be null, empty, or contain HTML and script-related content.</param>
    /// <returns>A sanitized string with HTML tags and certain script-related patterns removed. Returns an empty string if the
    /// input is null, empty, or consists only of whitespace.</returns>
    public static string Sanitize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // HTML tag’lerini kaldır
        var sanitized = Regex.Replace(input, "<.*?>", string.Empty);

        // script injection azaltma
        sanitized = sanitized.Replace("script", "", StringComparison.OrdinalIgnoreCase);
        sanitized = sanitized.Replace("javascript:", "", StringComparison.OrdinalIgnoreCase);
        sanitized = sanitized.Replace("onload=", "", StringComparison.OrdinalIgnoreCase);
        sanitized = sanitized.Replace("onclick=", "", StringComparison.OrdinalIgnoreCase);

        return sanitized.Trim();
    }
}
