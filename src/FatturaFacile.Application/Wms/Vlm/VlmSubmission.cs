// <copyright file="VlmSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// What a request to a lift asks for, as the service takes it (from the form or from the stop of a pick task).
/// </summary>
/// <param name="RequestType">What the lift is asked to do, see WmsVlmRequestTypes.</param>
/// <param name="TrayCode">The tray.</param>
/// <param name="Bay">The bay; 1 when absent.</param>
/// <param name="PositionCode">The position inside the tray.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="LotId">The lot.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="PickingTaskId">The pick task the request serves.</param>
/// <param name="PickingTaskLineId">The pick stop the request serves.</param>
public sealed record VlmSubmission(
    string RequestType,
    string TrayCode,
    int? Bay,
    string? PositionCode,
    Guid? StockItemId,
    Guid? LotId,
    decimal? Quantity,
    Guid? PickingTaskId,
    Guid? PickingTaskLineId);
