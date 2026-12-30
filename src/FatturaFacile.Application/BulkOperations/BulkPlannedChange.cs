// <copyright file="BulkPlannedChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A checked change of a bulk update.</summary>
/// <param name="Field">The field.</param>
/// <param name="Mode">The change mode.</param>
/// <param name="Value">The stored form of the value, or null when clearing or computing.</param>
/// <param name="Amount">The percentage or amount of an arithmetic change.</param>
/// <param name="Raw">The requested text.</param>
public sealed record BulkPlannedChange(BulkField Field, string Mode, string? Value, decimal Amount, string? Raw)
{
    /// <summary>Gets a value indicating whether the new value depends on the current one.</summary>
    public bool IsArithmetic => Mode.StartsWith("increase_", StringComparison.Ordinal) || Mode.StartsWith("decrease_", StringComparison.Ordinal);
}
