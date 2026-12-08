// <copyright file="BillerIdValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// SIX Paynet Biller ID: 17 digits (a leading "41" for Switzerland) whose last digit is the Luhn check digit of the first
/// sixteen. The checksum guards against typing errors; the gateway stays the authority.
/// </summary>
public static partial class BillerIdValidator
{
    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Separators { get; }

    [GeneratedRegex(@"^41[0-9]{15}\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Shape { get; }

    /// <summary>
    /// Removes the blanks, dots and hyphens of a typed id.
    /// </summary>
    /// <param name="value">The id as typed.</param>
    /// <returns>The id without separators.</returns>
    public static string Normalize(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Separators.Replace(value, string.Empty);
    }

    /// <summary>
    /// Determines whether an id has the shape and the check digit of a Biller ID.
    /// </summary>
    /// <param name="value">The id, in any notation.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValid(string? value)
    {
        if (value is null)
        {
            return false;
        }

        var id = Normalize(value);
        return Shape.IsMatch(id) && LuhnSum(id) % 10 == 0;
    }

    /// <summary>
    /// Computes the check digit that completes sixteen digits.
    /// </summary>
    /// <param name="sixteenDigits">The first sixteen digits.</param>
    /// <returns>The seventeenth digit.</returns>
    public static int CheckDigit(string sixteenDigits)
    {
        ArgumentNullException.ThrowIfNull(sixteenDigits);
        return (10 - (LuhnSum(sixteenDigits + "0") % 10)) % 10;
    }

    private static int LuhnSum(string digits)
    {
        var sum = 0;
        var doubled = false;
        for (var index = digits.Length - 1; index >= 0; index--)
        {
            var digit = digits[index] - '0';
            if (doubled)
            {
                digit *= 2;
                digit = digit > 9 ? digit - 9 : digit;
            }

            sum += digit;
            doubled = !doubled;
        }

        return sum;
    }
}
