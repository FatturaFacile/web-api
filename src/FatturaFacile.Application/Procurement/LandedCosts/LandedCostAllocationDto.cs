// <copyright file="LandedCostAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The share of a landed cost that goes to a receipt line, as the landed cost resource shows it.
/// </summary>
/// <param name="PurchaseReceiptId">The receipt.</param>
/// <param name="PurchaseReceiptLineId">The receipt line.</param>
/// <param name="StockItemId">The stock item that capitalised the share.</param>
/// <param name="BasisValue">The allocation basis (four decimals).</param>
/// <param name="AllocatedAmount">The share (two decimals).</param>
public sealed record LandedCostAllocationDto(Guid PurchaseReceiptId, Guid PurchaseReceiptLineId, Guid? StockItemId, string BasisValue, string AllocatedAmount);
