// <copyright file="AbcOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// The audit row of a manual ABC class decision.
/// </summary>
/// <param name="Id">The decision.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="PreviousClass">The class before the decision.</param>
/// <param name="NewClass">The class after the decision; <see langword="null"/> when the manual class was released.</param>
/// <param name="Reason">The reason.</param>
/// <param name="SetBy">The user that took the decision.</param>
/// <param name="SetAt">When the decision was taken.</param>
public sealed record AbcOverrideDto(Guid Id, Guid StockItemId, string? PreviousClass, string? NewClass, string Reason, Guid? SetBy, DateTime SetAt)
{
    /// <summary>
    /// Maps a decision.
    /// </summary>
    /// <param name="row">The decision.</param>
    /// <returns>The DTO.</returns>
    public static AbcOverrideDto From(InventoryAbcOverride row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new AbcOverrideDto(row.Id, row.StockItemId, row.PreviousClass, row.NewClass, row.Reason, row.SetBy, row.SetAt);
    }
}
