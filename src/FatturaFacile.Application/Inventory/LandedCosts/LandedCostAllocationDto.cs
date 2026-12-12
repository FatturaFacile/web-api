// <copyright file="LandedCostAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The share of a landed cost that one receipt layer takes.
/// </summary>
/// <param name="ReceiptId">The goods receipt.</param>
/// <param name="ItemId">The item.</param>
/// <param name="LotId">The lot, if the receipt was lot tracked.</param>
/// <param name="CostLayerId">The cost layer (the receipt movement).</param>
/// <param name="ValuationMethod">The valuation method of the item.</param>
/// <param name="BasisValue">The basis the share is computed on.</param>
/// <param name="AllocatedAmount">The share.</param>
/// <param name="ToInventoryAmount">The part that stays on the stock on hand.</param>
/// <param name="ToCogsAmount">The part that belongs to goods already sold.</param>
/// <param name="ToVarianceAmount">The part that goes to the purchase price variance.</param>
public sealed record LandedCostAllocationDto(
    Guid ReceiptId,
    Guid ItemId,
    Guid? LotId,
    Guid? CostLayerId,
    string ValuationMethod,
    decimal BasisValue,
    decimal AllocatedAmount,
    decimal ToInventoryAmount,
    decimal ToCogsAmount,
    decimal ToVarianceAmount);
