// <copyright file="StockReservationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// A stock reservation (the legacy "StockReservationResource").
/// </summary>
/// <param name="Id">The reservation.</param>
/// <param name="StockItemId">The reserved item.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="SourceDocumentType">The table of the document the stock is held for.</param>
/// <param name="SourceDocumentId">The document the stock is held for.</param>
/// <param name="QuantityReserved">The reserved quantity.</param>
/// <param name="Status">The status: "active" or "released".</param>
/// <param name="ExpiresAt">When the reservation lapses, if it does.</param>
/// <param name="AllocatedBy">The user who reserved the stock.</param>
/// <param name="LotId">The lot the reservation is limited to, if any.</param>
/// <param name="Item">The item summary.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="Allocations">The stock records that hold the quantity.</param>
/// <param name="CreatedAt">When the reservation was made.</param>
public sealed record StockReservationDto(
    Guid Id,
    Guid StockItemId,
    Guid WarehouseId,
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    decimal QuantityReserved,
    string Status,
    DateTime? ExpiresAt,
    Guid? AllocatedBy,
    Guid? LotId,
    ReservationItemDto? Item,
    ReservationWarehouseDto? Warehouse,
    IReadOnlyList<ReservationAllocationDto> Allocations,
    DateTime? CreatedAt);
