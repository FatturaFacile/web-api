// <copyright file="PortalMovementRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// A movement request of a customer.
/// </summary>
/// <param name="Id">The request.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="WarehouseId">The warehouse that keeps the stock.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="LotId">The lot, if the request names one.</param>
/// <param name="RequestType">The kind of request: "withdrawal", "transfer" or "return".</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="RequestedDate">The day the customer wants the movement ("yyyy-MM-dd").</param>
/// <param name="Notes">The notes of the customer.</param>
/// <param name="Status">"pending", "approved" or "rejected".</param>
/// <param name="DecidedBy">The user who decided.</param>
/// <param name="DecidedAt">When the request was decided.</param>
/// <param name="DecisionNote">The note of the decision.</param>
/// <param name="StockReservationId">The reservation made on approval.</param>
/// <param name="CreatedAt">When the request was made.</param>
/// <param name="UpdatedAt">When the request last changed.</param>
public sealed record PortalMovementRequestDto(
    Guid Id,
    Guid ContactId,
    Guid WarehouseId,
    Guid StockItemId,
    Guid? LotId,
    string RequestType,
    decimal Quantity,
    string? RequestedDate,
    string? Notes,
    string Status,
    Guid? DecidedBy,
    DateTime? DecidedAt,
    string? DecisionNote,
    Guid? StockReservationId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps a request.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The DTO.</returns>
    public static PortalMovementRequestDto From(PortalMovementRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new PortalMovementRequestDto(
            request.Id,
            request.ContactId,
            request.WarehouseId,
            request.StockItemId,
            request.LotId,
            request.RequestType,
            request.Quantity,
            request.RequestedDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            request.Notes,
            request.Status,
            request.DecidedBy,
            request.DecidedAt,
            request.DecisionNote,
            request.StockReservationId,
            request.CreatedAt,
            request.UpdatedAt);
    }
}
