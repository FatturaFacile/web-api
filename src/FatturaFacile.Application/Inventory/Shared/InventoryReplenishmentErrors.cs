// <copyright file="InventoryReplenishmentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the reorder rules. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryReplenishmentErrors
{
    /// <summary>
    /// The code of the refusal of a reorder point below the minimum stock level.
    /// </summary>
    public const string ReorderPointBelowMinimum = "inventory_reorder_point_below_minimum";

    /// <summary>
    /// The code of the refusal of a maximum stock level below the reorder point.
    /// </summary>
    public const string MaximumBelowReorderPoint = "inventory_maximum_below_reorder_point";

    /// <summary>
    /// The code of the refusal of a second rule for an item and warehouse that have one already.
    /// </summary>
    public const string RuleTaken = "inventory_reorder_rule_taken";

    /// <summary>
    /// Creates the refusal of a reorder point below the minimum stock level.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException PointBelowMinimum() =>
        new(ReorderPointBelowMinimum, "reorder_point", "The reorder point cannot be below the minimum stock level.");

    /// <summary>
    /// Creates the refusal of a maximum stock level below the reorder point.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException MaximumBelowPoint() =>
        new(MaximumBelowReorderPoint, "max_stock_level", "The maximum stock level cannot be below the reorder point.");

    /// <summary>
    /// Creates the refusal of a second rule for an item and warehouse that have one already.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException AlreadyRuled() =>
        new(RuleTaken, "stock_item_id", "The stock item id has already been taken.");
}
