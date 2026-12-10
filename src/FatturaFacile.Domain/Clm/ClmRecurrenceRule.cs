// <copyright file="ClmRecurrenceRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// An iCal recurrence rule of an obligation (for example "FREQ=MONTHLY;INTERVAL=3;UNTIL=20281231"), as the Laravel
/// "RecurrenceRuleCalculator" reads it: DAILY, WEEKLY, MONTHLY, QUARTERLY and YEARLY with an interval and an optional end day.
/// "COUNT" is read but, like in the legacy code, never enforced.
/// </summary>
/// <param name="Frequency">The frequency.</param>
/// <param name="Interval">The number of periods between two occurrences (at least 1).</param>
/// <param name="Count">The "COUNT" part, or null.</param>
/// <param name="Until">The last day an occurrence may fall on, or null.</param>
public sealed record ClmRecurrenceRule(string Frequency, int Interval, int? Count, DateOnly? Until)
{
    private const int MonthsPerQuarter = 3;

    private static readonly string[] Frequencies = ["DAILY", "WEEKLY", "MONTHLY", "QUARTERLY", "YEARLY"];

    private static readonly string[] UntilFormats = ["yyyyMMdd", "yyyy-MM-dd", "yyyyMMdd'T'HHmmss'Z'", "yyyyMMdd'T'HHmmss"];

    /// <summary>Reads a rule.</summary>
    /// <param name="rule">The rule text.</param>
    /// <returns>The rule, or null when the text is not a supported rule.</returns>
    public static ClmRecurrenceRule? Parse(string? rule)
    {
        if (string.IsNullOrWhiteSpace(rule))
        {
            return null;
        }

        var parts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var part in rule.Trim().ToUpperInvariant().Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = part.IndexOf('=', StringComparison.Ordinal);
            if (separator >= 0)
            {
                parts[part[..separator].Trim()] = part[(separator + 1)..].Trim();
            }
        }

        if (!parts.TryGetValue("FREQ", out var frequency) || !Frequencies.Contains(frequency, StringComparer.Ordinal))
        {
            return null;
        }

        var interval = parts.TryGetValue("INTERVAL", out var intervalText) && int.TryParse(intervalText, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedInterval) ? Math.Max(1, parsedInterval) : 1;
        int? count = parts.TryGetValue("COUNT", out var countText) && int.TryParse(countText, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedCount) ? Math.Max(1, parsedCount) : null;
        DateOnly? until = null;
        if (parts.TryGetValue("UNTIL", out var untilText))
        {
            if (!DateTime.TryParseExact(untilText, UntilFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var untilDay))
            {
                return null;
            }

            until = DateOnly.FromDateTime(untilDay);
        }

        return new ClmRecurrenceRule(frequency, interval, count, until);
    }

    /// <summary>Gets the day of the occurrence that follows a given one.</summary>
    /// <param name="current">The current due day.</param>
    /// <returns>The next day, or null when it would fall after the end day of the rule or outside the calendar.</returns>
    public DateOnly? NextDue(DateOnly current)
    {
        DateOnly next;
        try
        {
            next = Frequency switch
            {
                "DAILY" => current.AddDays(Interval),
                "WEEKLY" => current.AddDays(checked(Interval * 7)),
                "MONTHLY" => current.AddMonths(Interval),
                "QUARTERLY" => current.AddMonths(checked(Interval * MonthsPerQuarter)),
                _ => current.AddYears(Interval),
            };
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
        catch (OverflowException)
        {
            return null;
        }

        return Until is { } last && next > last ? null : next;
    }
}
