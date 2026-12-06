// <copyright file="ToleranceRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The values of a tolerance rule as sent (Laravel "InvoiceMatchToleranceRuleRequest").
/// </summary>
public sealed record ToleranceRuleInput
{
    /// <summary>
    /// Gets the name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets the scope (tenant, item_category, supplier or rule).
    /// </summary>
    public string? Scope { get; init; }

    /// <summary>
    /// Gets the supplier, required for a supplier rule.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the item category, required for a category rule.
    /// </summary>
    public string? ItemCategory { get; init; }

    /// <summary>
    /// Gets the kind of matching the rule is limited to (2_way or 3_way).
    /// </summary>
    public string? MatchType { get; init; }

    /// <summary>
    /// Gets the priority (1 to 65535, 100 when omitted).
    /// </summary>
    public int? Priority { get; init; }

    /// <summary>
    /// Gets the price tolerance in percent (0 to 100).
    /// </summary>
    public decimal? PriceTolerancePercent { get; init; }

    /// <summary>
    /// Gets the price tolerance as an amount.
    /// </summary>
    public decimal? PriceToleranceAmount { get; init; }

    /// <summary>
    /// Gets the quantity tolerance in percent (0 to 100).
    /// </summary>
    public decimal? QuantityTolerancePercent { get; init; }

    /// <summary>
    /// Gets the quantity tolerance as a quantity.
    /// </summary>
    public decimal? QuantityToleranceAmount { get; init; }

    /// <summary>
    /// Gets the three-letter currency the rule is limited to.
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets a value indicating whether the rule is applied (true when omitted).
    /// </summary>
    public bool? IsActive { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; init; }
}
