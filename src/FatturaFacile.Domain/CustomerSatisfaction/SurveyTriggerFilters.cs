// <copyright file="SurveyTriggerFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The conditions an event must meet for a rule to fire; an empty list accepts every value.
/// </summary>
public sealed class SurveyTriggerFilters
{
    /// <summary>Gets or sets the accepted departments.</summary>
    public List<string>? DepartmentCode { get; set; }

    /// <summary>Gets or sets the accepted branches.</summary>
    public List<string>? BranchCode { get; set; }

    /// <summary>Gets or sets the accepted product lines.</summary>
    public List<string>? ProductLineCode { get; set; }

    /// <summary>Gets or sets the accepted customer tiers.</summary>
    public List<string>? CustomerTier { get; set; }

    /// <summary>Gets or sets the smallest accepted amount.</summary>
    public decimal? MinAmount { get; set; }

    /// <summary>Whether an event meets the conditions.</summary>
    /// <param name="facts">What is known of the event.</param>
    /// <returns>True when every condition holds.</returns>
    public bool Accepts(SurveyEventFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return Allows(DepartmentCode, facts.DepartmentCode)
            && Allows(BranchCode, facts.BranchCode)
            && Allows(ProductLineCode, facts.ProductLineCode)
            && Allows(CustomerTier, facts.CustomerTier)
            && (MinAmount is not { } minimum || (facts.Amount ?? 0m) >= minimum);
    }

    private static bool Allows(List<string>? accepted, string? actual) =>
        accepted is null || accepted.Count == 0 || (actual is not null && accepted.Contains(actual, StringComparer.Ordinal));
}
