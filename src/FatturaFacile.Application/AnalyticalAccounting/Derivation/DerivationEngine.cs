// <copyright file="DerivationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>
/// Resolves the analytical dimensions of a posting line (Laravel "AnalyticalDerivationService"). Dimensions given explicitly always
/// win (MANUAL); the remaining ones come from the matching rules in priority order (lowest number first, then the most specific rule,
/// then the lowest id), the first rule that defines a dimension supplying it; what is still empty falls back to the defaults of the
/// resolved cost center (MASTER_DEFAULT). Every dimension carries its provenance.
/// </summary>
public static class DerivationEngine
{
    /// <summary>The provenance of a dimension the user chose.</summary>
    public const string Manual = "MANUAL";

    /// <summary>The provenance of a dimension a derivation rule supplied.</summary>
    public const string Rule = "RULE";

    /// <summary>The provenance of a dimension that comes from the defaults of the cost center.</summary>
    public const string MasterDefault = "MASTER_DEFAULT";

    private const int DimensionCount = 5;

    private static readonly string[] SourcePriority = [Manual, Rule, MasterDefault];

    private static readonly string[] Names = ["cost_center_id", "profit_center_id", "project_id", "product_line_id", "cost_element_type"];

    /// <summary>Resolves the dimensions of a posting line.</summary>
    /// <param name="rules">The rules to try; inactive ones and the ones outside their validity are skipped.</param>
    /// <param name="context">The criteria of the line and its date.</param>
    /// <param name="chosen">The dimensions the user chose.</param>
    /// <param name="centerDefaults">The master defaults of the centers, by center.</param>
    /// <returns>The dimensions with their provenance.</returns>
    public static DerivationResolution Resolve(
        IEnumerable<AnalyticalDerivationRule> rules,
        DerivationContext context,
        DerivationDimensions chosen,
        IReadOnlyDictionary<Guid, CenterDefaults> centerDefaults)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(chosen);
        ArgumentNullException.ThrowIfNull(centerDefaults);

        var values = new string?[DimensionCount];
        var provenance = new Dictionary<string, string>(StringComparer.Ordinal);
        var given = Flatten(chosen);
        for (var i = 0; i < DimensionCount; i++)
        {
            if (!string.IsNullOrEmpty(given[i]))
            {
                values[i] = given[i];
                provenance[Names[i]] = Manual;
            }
        }

        var used = new List<Guid>();
        foreach (var rule in Matching(rules, context))
        {
            var targets = Flatten(new DerivationDimensions(rule.CostCenterId, rule.ProfitCenterId, rule.ProjectId, rule.ProductLineId, rule.CostElementType));
            for (var i = 0; i < DimensionCount; i++)
            {
                if (values[i] is null && targets[i] is not null)
                {
                    values[i] = targets[i];
                    provenance[Names[i]] = Rule;
                    if (!used.Contains(rule.Id))
                    {
                        used.Add(rule.Id);
                    }
                }
            }
        }

        if (values[0] is { } cost && Guid.TryParse(cost, out var costId) && centerDefaults.TryGetValue(costId, out var defaults))
        {
            var fallback = Flatten(new DerivationDimensions(ProfitCenterId: defaults.ProfitCenterId, ProjectId: defaults.ProjectId, ProductLineId: defaults.ProductLineId, CostElementType: defaults.CostElementType));
            for (var i = 1; i < DimensionCount; i++)
            {
                if (values[i] is null && fallback[i] is not null)
                {
                    values[i] = fallback[i];
                    provenance[Names[i]] = MasterDefault;
                }
            }
        }

        return new DerivationResolution(Expand(values), provenance, SourceOf(provenance), used);
    }

    /// <summary>Lists the rules that apply to a context, best first.</summary>
    /// <param name="rules">The rules.</param>
    /// <param name="context">The criteria of the line and its date.</param>
    /// <returns>The matching rules ordered by priority, then specificity (more criteria first), then id.</returns>
    public static IReadOnlyList<AnalyticalDerivationRule> Matching(IEnumerable<AnalyticalDerivationRule> rules, DerivationContext context)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(context);
        var matched = new List<(AnalyticalDerivationRule Rule, int Specificity)>();
        foreach (var rule in rules)
        {
            if (IsValidOn(rule, context.Date) && Specificity(rule, context) is { } specificity)
            {
                matched.Add((rule, specificity));
            }
        }

        return matched
            .OrderBy(m => m.Rule.Priority)
            .ThenByDescending(m => m.Specificity)
            .ThenBy(m => m.Rule.Id.ToString(), StringComparer.Ordinal)
            .Select(m => m.Rule)
            .ToList();
    }

    /// <summary>Tells whether a date falls inside a validity window whose ends may be open.</summary>
    /// <param name="from">The first day, or null when the window has no start.</param>
    /// <param name="to">The last day, or null when the window has no end.</param>
    /// <param name="date">The date.</param>
    /// <returns>True when the date is inside the window.</returns>
    public static bool IsWithin(DateOnly? from, DateOnly? to, DateOnly date) =>
        (from is null || date >= from) && (to is null || date <= to);

    /// <summary>Gets the name of a dimension in the JSON of the API.</summary>
    /// <param name="index">The position: cost center, profit center, project, product line, cost element type.</param>
    /// <returns>The name.</returns>
    public static string NameOf(int index) => Names[index];

    private static bool Agrees(Guid? expected, Guid? actual, ref int specificity)
    {
        if (expected is null)
        {
            return true;
        }

        var agrees = expected == actual;
        if (agrees)
        {
            specificity++;
        }

        return agrees;
    }

    private static bool Agrees(string? expected, string? actual, ref int specificity)
    {
        if (expected is null)
        {
            return true;
        }

        var agrees = string.Equals(expected, actual, StringComparison.Ordinal);
        if (agrees)
        {
            specificity++;
        }

        return agrees;
    }

    private static string SourceOf(Dictionary<string, string> provenance) =>
        Array.Find(SourcePriority, provenance.ContainsValue) ?? Manual;

    private static bool IsValidOn(AnalyticalDerivationRule rule, DateOnly date) =>
        rule.IsActive && IsWithin(rule.ValidFrom, rule.ValidTo, date);

    private static int? Specificity(AnalyticalDerivationRule rule, DerivationContext context)
    {
        var specificity = 0;
        if (!Agrees(rule.AccountingCauseId, context.AccountingCauseId, ref specificity))
        {
            return null;
        }

        if (!Agrees(rule.JournalType, context.JournalType, ref specificity))
        {
            return null;
        }

        if (!Agrees(rule.ProductId, context.ProductId, ref specificity))
        {
            return null;
        }

        if (!Agrees(rule.ProductCategoryId, context.ProductCategoryId, ref specificity))
        {
            return null;
        }

        if (!Agrees(rule.AccountId, context.AccountId, ref specificity))
        {
            return null;
        }

        var counterparty = Agrees(rule.CounterpartyType, context.CounterpartyType, ref specificity)
            && Agrees(rule.CounterpartyId, context.CounterpartyId, ref specificity);
        return counterparty ? specificity : null;
    }

    private static string?[] Flatten(DerivationDimensions dimensions)
    {
        var values = new string?[DimensionCount];
        values[0] = dimensions.CostCenterId?.ToString();
        values[1] = dimensions.ProfitCenterId?.ToString();
        values[2] = dimensions.ProjectId?.ToString();
        values[3] = dimensions.ProductLineId?.ToString();
        values[4] = dimensions.CostElementType;
        return values;
    }

    private static DerivationDimensions Expand(string?[] values) =>
        new(Parse(values[0]), Parse(values[1]), Parse(values[2]), Parse(values[3]), values[4]);

    private static Guid? Parse(string? value) =>
        value is null ? null : Guid.Parse(value, CultureInfo.InvariantCulture);
}
