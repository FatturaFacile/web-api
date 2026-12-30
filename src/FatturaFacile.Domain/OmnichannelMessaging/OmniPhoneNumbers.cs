// <copyright file="OmniPhoneNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Turns typed phone numbers into E.164, knowing CH, IT, DE, FR and AT.</summary>
public static class OmniPhoneNumbers
{
    private static readonly (string Code, string Country, int Min, int Max)[] Countries =
    [
        ("41", "CH", 9, 9),
        ("39", "IT", 6, 11),
        ("49", "DE", 7, 13),
        ("33", "FR", 9, 9),
        ("43", "AT", 7, 13),
    ];

    /// <summary>Normalizes a number.</summary>
    /// <param name="raw">The typed number.</param>
    /// <param name="defaultCountry">The country of numbers written nationally.</param>
    /// <returns>The E.164 form, or null when the number cannot be understood.</returns>
    public static string? Normalize(string? raw, string defaultCountry)
    {
        ArgumentNullException.ThrowIfNull(defaultCountry);
        var value = raw?.Trim() ?? string.Empty;
        var digits = string.Concat(value.Where(char.IsAsciiDigit));
        if (digits.Length == 0)
        {
            return null;
        }

        var international = value.TrimStart('(', ' ') is ['+', ..];
        if (!international && digits.StartsWith("00", StringComparison.Ordinal))
        {
            international = true;
            digits = digits[2..];
        }

        var full = international ? DropTrunkZero(digits) : FromNational(digits, defaultCountry.ToUpperInvariant());
        return full is not null && IsValid("+" + full) ? "+" + full : null;
    }

    /// <summary>Whether a number is in the Swiss mobile ranges 75 to 79.</summary>
    /// <param name="e164">The number.</param>
    /// <returns>True for a Swiss mobile.</returns>
    public static bool IsSwissMobile(string e164)
    {
        ArgumentNullException.ThrowIfNull(e164);
        return e164.Length == 12 && e164.StartsWith("+417", StringComparison.Ordinal) && e164[4] is >= '5' and <= '9' && e164[1..].All(char.IsAsciiDigit);
    }

    /// <summary>Whether a number is an Italian mobile (+39 3...).</summary>
    /// <param name="e164">The number.</param>
    /// <returns>True for an Italian mobile.</returns>
    public static bool IsItalianMobile(string e164)
    {
        ArgumentNullException.ThrowIfNull(e164);
        return e164.Length is 12 or 13 && e164.StartsWith("+393", StringComparison.Ordinal) && e164[1..].All(char.IsAsciiDigit);
    }

    private static bool IsValid(string e164)
    {
        var digits = e164[1..];
        if (digits.Length is < 7 or > 15 || digits[0] == '0')
        {
            return false;
        }

        foreach (var (code, _, min, max) in Countries)
        {
            if (digits.StartsWith(code, StringComparison.Ordinal))
            {
                var national = digits.Length - code.Length;
                return national >= min && national <= max;
            }
        }

        return true;
    }

    /// <summary>Removes the optional trunk zero of "+41 (0) 79 ..."; Italy keeps its zero.</summary>
    /// <param name="digits">The international digits.</param>
    /// <returns>The digits without the trunk zero.</returns>
    private static string DropTrunkZero(string digits)
    {
        foreach (var (code, country, _, _) in Countries)
        {
            if (!string.Equals(country, "IT", StringComparison.Ordinal) && digits.StartsWith(code + "0", StringComparison.Ordinal))
            {
                return code + digits[(code.Length + 1)..];
            }
        }

        return digits;
    }

    private static string? FromNational(string digits, string country)
    {
        // Italian numbers are written without a trunk prefix.
        if (string.Equals(country, "IT", StringComparison.Ordinal))
        {
            return "39" + digits;
        }

        var (code, _, _, _) = Array.Find(Countries, c => string.Equals(c.Country, country, StringComparison.Ordinal));
        return code is not null && digits[0] == '0' ? code + digits[1..] : null;
    }
}
