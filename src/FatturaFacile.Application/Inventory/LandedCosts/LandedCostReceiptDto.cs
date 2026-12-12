// <copyright file="LandedCostReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// A goods receipt a landed cost is spread over.
/// </summary>
/// <param name="ReceiptId">The goods receipt.</param>
/// <param name="ReceiptNumber">Its number, if the receipt is known.</param>
public sealed record LandedCostReceiptDto(Guid ReceiptId, string? ReceiptNumber);
