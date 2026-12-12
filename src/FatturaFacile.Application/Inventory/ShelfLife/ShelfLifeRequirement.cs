// <copyright file="ShelfLifeRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The minimum residual shelf life a sale of an item asks for (the legacy "ShelfLifeRequirement"): the customer or channel rule that
/// governs it, else the default of the item, else nothing.
/// </summary>
/// <param name="Source">Where the requirement comes from: "rule", "item_default" or "none".</param>
/// <param name="RuleId">The rule, when the requirement comes from one.</param>
/// <param name="MinResidualDays">The days of shelf life that must be left, if any.</param>
/// <param name="MinResidualPercent">The share of the shelf life that must be left, if any.</param>
/// <param name="EnforcementMode">"hard_block" refuses the sale, "warn_with_override" lets a manager authorise it.</param>
/// <param name="ReferenceDateType">The date the residual shelf life is measured at.</param>
public sealed record ShelfLifeRequirement(
    string Source,
    Guid? RuleId,
    int? MinResidualDays,
    decimal? MinResidualPercent,
    string EnforcementMode,
    string ReferenceDateType)
{
    /// <summary>
    /// The source of a requirement that comes from a customer or channel rule.
    /// </summary>
    public const string RuleSource = "rule";

    /// <summary>
    /// The source of a requirement that comes from the defaults of the item.
    /// </summary>
    public const string ItemDefaultSource = "item_default";

    /// <summary>
    /// The source of no requirement.
    /// </summary>
    public const string NoSource = "none";

    /// <summary>
    /// Gets the requirement of a sale that asks for nothing.
    /// </summary>
    public static ShelfLifeRequirement None { get; } = new(NoSource, RuleId: null, MinResidualDays: null, MinResidualPercent: null, CustomerShelfLifeRule.WarnWithOverride, CustomerShelfLifeRule.ShipmentDate);

    /// <summary>
    /// Gets a value indicating whether the requirement asks for anything.
    /// </summary>
    public bool IsDefined => MinResidualDays is not null || MinResidualPercent is not null;

    /// <summary>
    /// Gets a value indicating whether the requirement refuses a sale that fails it.
    /// </summary>
    public bool IsHardBlock => string.Equals(EnforcementMode, CustomerShelfLifeRule.HardBlock, StringComparison.Ordinal);
}
