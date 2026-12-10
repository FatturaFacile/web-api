// <copyright file="AiGovernanceDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Common;

/// <summary>
/// The reference values of the AI governance (Laravel "config/ai_governance.php") and the helpers shared by its handlers.
/// </summary>
public static partial class AiGovernanceDefaults
{
    /// <summary>The reference exchange rate: how many francs one euro is worth.</summary>
    public const decimal ChfPerEur = 0.94m;

    /// <summary>The currency of a company whose own currency is not CHF or EUR.</summary>
    public const string FallbackCurrency = "CHF";

    /// <summary>The most rows of a JSON export of the register.</summary>
    public const int JsonExportLimit = 10_000;

    /// <summary>The most rows of a CSV export of the register.</summary>
    public const int CsvExportLimit = 100_000;

    /// <summary>The most rows of every table the dictionary of names reads.</summary>
    public const int NameDictionaryMaxRows = 20_000;

    /// <summary>The shortest name the dictionary keeps.</summary>
    public const int NameMinLength = 3;

    /// <summary>The format of a billing period.</summary>
    public const string PeriodFormat = "yyyy-MM";

    [GeneratedRegex(@"^\d{4}-(?<month>0[1-9]|1[0-2])$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PeriodPattern { get; }

    /// <summary>Gets the action category of a feature (Laravel "ai_governance.feature_action_category"): the accounting assistant acts on accounting; every other feature on none.</summary>
    /// <param name="featureCode">The feature.</param>
    /// <returns>The action category.</returns>
    public static string ActionCategoryOf(string featureCode) =>
        string.Equals(featureCode, FeatureCodes.AccountingAssistant, StringComparison.Ordinal) ? ActionCategories.Accounting : ActionCategories.None;

    /// <summary>Resolves the billing period of a request: the given "YYYY-MM", or the current month when it is missing or malformed.</summary>
    /// <param name="period">The requested period.</param>
    /// <param name="now">The current time.</param>
    /// <returns>The billing period.</returns>
    public static string ResolvePeriod(string? period, DateTime now) =>
        period is not null && PeriodPattern.IsMatch(period) ? period : now.ToString(PeriodFormat, CultureInfo.InvariantCulture);

    /// <summary>Determines whether a text is a billing period.</summary>
    /// <param name="period">The text.</param>
    /// <returns>True for a "YYYY-MM" month.</returns>
    public static bool IsPeriod(string? period) => period is not null && PeriodPattern.IsMatch(period);

    /// <summary>Gets the first day of a billing period.</summary>
    /// <param name="period">The billing period, "YYYY-MM".</param>
    /// <returns>The first instant of the month, UTC.</returns>
    public static DateTime PeriodStart(string period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return DateTime.ParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
    }

    /// <summary>Converts an amount between CHF and EUR with the reference rate.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="from">The currency of the amount.</param>
    /// <param name="to">The currency to convert to.</param>
    /// <returns>The converted amount.</returns>
    public static decimal Convert(decimal amount, string from, string to)
    {
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
        {
            return amount;
        }

        var toFrancs = string.Equals(to, "CHF", StringComparison.OrdinalIgnoreCase);
        return toFrancs ? amount * ChfPerEur : amount / ChfPerEur;
    }
}
