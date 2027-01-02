// <copyright file="AsnLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A line of a shipping notice.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The position.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="ItemSku">The article code.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="QuantityShipped">The shipped quantity.</param>
/// <param name="QuantityReceived">The quantity the warehouse received.</param>
/// <param name="SupplierLotNumber">The lot.</param>
/// <param name="ProductionDate">The production date.</param>
/// <param name="LotExpiryDate">The expiry date.</param>
/// <param name="Notes">The notes.</param>
public sealed record AsnLineDto(
    Guid Id,
    int LineNumber,
    Guid PurchaseOrderLineId,
    string? ItemSku,
    string? Description,
    string? Uom,
    string QuantityShipped,
    string QuantityReceived,
    string? SupplierLotNumber,
    DateOnly? ProductionDate,
    DateOnly? LotExpiryDate,
    string? Notes);
