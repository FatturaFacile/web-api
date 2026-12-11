// <copyright file="ReorderRuleLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// The consistency rule of the stock levels of a reorder rule: minimum, reorder point and maximum must not decrease.
/// </summary>
public static class ReorderRuleLevels
{
    /// <summary>
    /// Checks that minimum is not above the reorder point and the reorder point is not above the maximum, on the values the rule will
    /// have after the change.
    /// </summary>
    /// <param name="minimum">The minimum stock level.</param>
    /// <param name="reorderPoint">The reorder point.</param>
    /// <param name="maximum">The maximum stock level.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The levels are not consistent.</exception>
    public static void Ensure(decimal minimum, decimal reorderPoint, decimal maximum)
    {
        if (minimum > reorderPoint)
        {
            throw InventoryReplenishmentErrors.PointBelowMinimum();
        }

        if (reorderPoint > maximum)
        {
            throw InventoryReplenishmentErrors.MaximumBelowPoint();
        }
    }
}
