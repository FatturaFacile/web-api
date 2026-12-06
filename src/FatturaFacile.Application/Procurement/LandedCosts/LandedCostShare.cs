// <copyright file="LandedCostShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The share of a landed cost that goes to one receipt line.
/// </summary>
/// <param name="PurchaseReceiptId">The receipt of the line.</param>
/// <param name="PurchaseReceiptLineId">The receipt line.</param>
/// <param name="Basis">The basis the share was computed on.</param>
/// <param name="Amount">The share (two decimals).</param>
public sealed record LandedCostShare(Guid PurchaseReceiptId, Guid PurchaseReceiptLineId, decimal Basis, decimal Amount);
