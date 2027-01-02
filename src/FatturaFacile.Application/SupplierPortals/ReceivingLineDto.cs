// <copyright file="ReceivingLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A line still expected from a notice.
/// </summary>
/// <param name="AsnLineId">The notice line.</param>
/// <param name="LineNumber">The position.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The article code.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="QuantityShipped">Shipped.</param>
/// <param name="QuantityReceived">Received.</param>
/// <param name="QuantityExpected">Still expected.</param>
/// <param name="LotNumber">The lot.</param>
/// <param name="ProductionDate">The production date.</param>
/// <param name="ExpirationDate">The expiry date.</param>
public sealed record ReceivingLineDto(
    Guid AsnLineId,
    int LineNumber,
    Guid PurchaseOrderLineId,
    Guid? StockItemId,
    string? Sku,
    string? Description,
    string? Uom,
    string QuantityShipped,
    string QuantityReceived,
    string QuantityExpected,
    string? LotNumber,
    DateOnly? ProductionDate,
    DateOnly? ExpirationDate);
