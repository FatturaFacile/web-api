// <copyright file="InventoryAdjustmentLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// The limits of the stock adjustment requests.
/// </summary>
public static class InventoryAdjustmentLimits
{
    /// <summary>
    /// The longest notes text.
    /// </summary>
    public const int NotesMaxLength = InventoryAdjustment.NotesMaxLength;
}
