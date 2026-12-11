// <copyright file="PurchaseOrderLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// A purchase order that can still receive goods, with its open lines.
/// </summary>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="PoNumber">The order number.</param>
/// <param name="Status">The status.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The company name of the supplier.</param>
/// <param name="SupplierCode">The code of the supplier.</param>
/// <param name="OrderDate">The order date.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery date.</param>
/// <param name="Lines">The open lines.</param>
public sealed record PurchaseOrderLookupDto(
    Guid PurchaseOrderId,
    string PoNumber,
    string Status,
    Guid SupplierId,
    string? SupplierName,
    string? SupplierCode,
    DateOnly OrderDate,
    DateOnly? ExpectedDeliveryDate,
    IReadOnlyList<PurchaseOrderLookupLineDto> Lines);
