// <copyright file="StockMovementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// The refusals of stock movements blocked by counts and closed periods.
/// </summary>
public static class StockMovementErrors
{
    /// <summary>The code of a movement touching a bin frozen by a physical count.</summary>
    public const string BinFrozenCode = "inventory_bin_frozen";

    /// <summary>The code of a movement dated in a closed inventory period.</summary>
    public const string PeriodClosedCode = "inventory_movement_period_closed";

    /// <summary>Builds the refusal of a frozen bin.</summary>
    /// <param name="bin">The bin barcode.</param>
    /// <param name="session">The count session number.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BinFrozen(string bin, string session) =>
        new(
            BinFrozenCode,
            "bin",
            $"Bin [{bin}] is frozen by the physical count {session}: no stock may move there until the count is approved or cancelled.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["bin"] = bin, ["session"] = session });

    /// <summary>Builds the refusal of a closed period.</summary>
    /// <param name="period">The closed period.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PeriodClosed(string period) =>
        new(
            PeriodClosedCode,
            "bin",
            $"Inventory period {period} of the warehouse is closed: no stock movement may be dated in it. Reopen the period to book it.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = period });
}
