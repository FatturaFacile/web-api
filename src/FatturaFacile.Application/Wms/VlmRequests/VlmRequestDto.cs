// <copyright file="VlmRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// A request sent to a vertical lift module (Laravel "VlmRequestResource").
/// </summary>
/// <param name="Id">The request.</param>
/// <param name="VlmDeviceId">The lift.</param>
/// <param name="CorrelationId">The id the gateway quotes back in its callback.</param>
/// <param name="RequestType">What the lift is asked to do: "pick", "put_away" or "inventory".</param>
/// <param name="Status">The status: "queued", "dispatched", "in_progress", "completed", "failed" or "cancelled".</param>
/// <param name="TrayCode">The tray.</param>
/// <param name="Bay">The bay.</param>
/// <param name="PositionCode">The position inside the tray.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot.</param>
/// <param name="Quantity">The quantity asked.</param>
/// <param name="QuantityConfirmed">The quantity the operator handled at the bay.</param>
/// <param name="PickingTaskId">The pick task the request serves.</param>
/// <param name="PickingTaskLineId">The pick stop the request serves.</param>
/// <param name="ExternalReference">The reference the gateway gave.</param>
/// <param name="Attempts">How many times the request was sent.</param>
/// <param name="ErrorMessage">Why the request failed.</param>
/// <param name="DispatchedAt">When the gateway accepted the request.</param>
/// <param name="CompletedAt">When the request reached an end state.</param>
/// <param name="Device">The lift in brief.</param>
/// <param name="StockItem">The stock item in brief.</param>
/// <param name="CreatedAt">When the request was made.</param>
/// <param name="UpdatedAt">When the request last changed.</param>
public sealed record VlmRequestDto(
    Guid Id,
    Guid VlmDeviceId,
    string CorrelationId,
    string RequestType,
    string Status,
    string TrayCode,
    int Bay,
    string? PositionCode,
    Guid? StockItemId,
    Guid? LotId,
    decimal? Quantity,
    decimal? QuantityConfirmed,
    Guid? PickingTaskId,
    Guid? PickingTaskLineId,
    string? ExternalReference,
    int Attempts,
    string? ErrorMessage,
    DateTime? DispatchedAt,
    DateTime? CompletedAt,
    VlmRequestDeviceDto? Device,
    VlmRequestItemDto? StockItem,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
