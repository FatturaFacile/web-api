// <copyright file="KpiFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The resolved filter of a cockpit.</summary>
public sealed record KpiFilter
{
    /// <summary>Gets the first day.</summary>
    public required DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public required DateOnly To { get; init; }

    /// <summary>Gets the comparison.</summary>
    public string Comparison { get; init; } = KpiVocabulary.Yoy;

    /// <summary>Gets the legal entities; empty means every one.</summary>
    public IReadOnlyList<Guid> CompanyIds { get; init; } = [];

    /// <summary>Gets the cost centers; empty means every one.</summary>
    public IReadOnlyList<Guid> CostCenterIds { get; init; } = [];

    /// <summary>Gets the display currency.</summary>
    public string Currency { get; init; } = "CHF";

    /// <summary>Gets a value indicating whether intercompany amounts are eliminated.</summary>
    public bool Eliminate { get; init; }

    /// <summary>Gets the days of the period, both ends included.</summary>
    public int Days => To.DayNumber - From.DayNumber + 1;

    /// <summary>Resolves the filter bar against a day.</summary>
    /// <param name="input">The validated filter.</param>
    /// <param name="today">The current day.</param>
    /// <param name="accountingCurrency">The accounting currency of the company.</param>
    /// <returns>The filter.</returns>
    public static KpiFilter Resolve(KpiFilterInput input, DateOnly today, string accountingCurrency)
    {
        ArgumentNullException.ThrowIfNull(input);
        var (from, to) = KpiFilterInputValidator.IsCustom(input)
            ? (KpiFilterInputValidator.Day(input.From) ?? today, KpiFilterInputValidator.Day(input.To) ?? today)
            : input.Preset switch
            {
                "mtd" => (new DateOnly(today.Year, today.Month, 1), today),
                "qtd" => (new DateOnly(today.Year, ((today.Month - 1) / 3 * 3) + 1, 1), today),
                "last_12m" => (today.AddYears(-1).AddDays(1), today),
                _ => (new DateOnly(today.Year, 1, 1), today),
            };
        var fallback = KpiVocabulary.Currencies.Contains(accountingCurrency, StringComparer.Ordinal) ? accountingCurrency : "CHF";
        return new KpiFilter
        {
            From = from,
            To = to,
            Comparison = input.Comparison ?? KpiVocabulary.Yoy,
            CompanyIds = [.. input.CompanyIds.Select(Guid.Parse).Distinct()],
            CostCenterIds = [.. input.CostCenterIds.Select(Guid.Parse).Distinct()],
            Currency = input.Currency ?? fallback,
            Eliminate = string.Equals(input.Eliminations, "1", StringComparison.Ordinal) || string.Equals(input.Eliminations, "true", StringComparison.OrdinalIgnoreCase),
        };
    }

    /// <summary>Tells whether a day falls between two days, both included.</summary>
    /// <param name="day">The day.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool Between(DateOnly? day, DateOnly from, DateOnly to) => day >= from && day <= to;

    /// <summary>Tells whether a record of a legal entity and cost center is in scope.</summary>
    /// <param name="companyId">The legal entity of the record.</param>
    /// <param name="costCenterId">The cost center of the record.</param>
    /// <returns><see langword="true"/> when in scope.</returns>
    public bool Covers(Guid? companyId, Guid? costCenterId) => IncludesCompany(companyId) && IncludesCostCenter(costCenterId);

    /// <summary>Tells whether a record of a legal entity is in scope.</summary>
    /// <param name="companyId">The legal entity of the record.</param>
    /// <returns><see langword="true"/> when in scope.</returns>
    public bool IncludesCompany(Guid? companyId) => CompanyIds.Count == 0 || (companyId is { } id && CompanyIds.Contains(id));

    /// <summary>Tells whether a record of a cost center is in scope.</summary>
    /// <param name="costCenterId">The cost center of the record.</param>
    /// <returns><see langword="true"/> when in scope.</returns>
    public bool IncludesCostCenter(Guid? costCenterId) => CostCenterIds.Count == 0 || (costCenterId is { } id && CostCenterIds.Contains(id));

    /// <summary>The period the current one is compared with; a budget comparison has none.</summary>
    /// <returns>The same filter over the prior period, or <see langword="null"/>.</returns>
    public KpiFilter? Prior() => Comparison switch
    {
        KpiVocabulary.Yoy => this with { From = From.AddYears(-1), To = To.AddYears(-1) },
        KpiVocabulary.Mom => this with { From = From.AddMonths(-1), To = To.AddMonths(-1) },
        KpiVocabulary.Ytd => this with { From = new DateOnly(From.Year - 1, 1, 1), To = To.AddYears(-1) },
        _ => null,
    };

}
