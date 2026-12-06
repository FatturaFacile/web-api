// <copyright file="LandedCostBasis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The basis a receipt line contributes to the allocation of a landed cost.
/// </summary>
/// <param name="PurchaseReceiptId">The receipt of the line.</param>
/// <param name="PurchaseReceiptLineId">The receipt line.</param>
/// <param name="Basis">The basis (value, weight or quantity of the accepted goods).</param>
public sealed record LandedCostBasis(Guid PurchaseReceiptId, Guid PurchaseReceiptLineId, decimal Basis);
