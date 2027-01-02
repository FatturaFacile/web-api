// <copyright file="ReceivingReceiptLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A line of a prefilled goods receipt.
/// </summary>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="QuantityReceived">The expected quantity.</param>
/// <param name="LotNumber">The lot.</param>
/// <param name="ExpirationDate">The expiry date.</param>
public sealed record ReceivingReceiptLineDto(
    Guid PurchaseOrderLineId,
    string QuantityReceived,
    string? LotNumber,
    DateOnly? ExpirationDate);
