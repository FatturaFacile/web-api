// <copyright file="UsageAuditPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// Reads the filters of the usage and audit view: days written as dates, and the flag that asks for the verification of the chain.
/// </summary>
public static class UsageAuditPeriod
{
    /// <summary>Reads a day.</summary>
    /// <param name="text">The text, a date or a date and time.</param>
    /// <param name="day">The day, at midnight UTC.</param>
    /// <returns>True when the text is a date.</returns>
    public static bool TryParseDay(string? text, out DateTime day)
    {
        day = default;
        if (!DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var parsed))
        {
            return false;
        }

        day = parsed.Date;
        return true;
    }

    /// <summary>Determines whether a text is one of the values of a Laravel "boolean" rule.</summary>
    /// <param name="text">The text.</param>
    /// <returns>True for "true", "false", "1" and "0".</returns>
    public static bool IsFlag(string? text) => IsTrue(text) || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "0", StringComparison.Ordinal);

    /// <summary>Determines whether a flag is set.</summary>
    /// <param name="text">The text.</param>
    /// <returns>True for "true" and "1".</returns>
    public static bool IsTrue(string? text) => string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "1", StringComparison.Ordinal);
}
