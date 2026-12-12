// <copyright file="TaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// A WMS task (Laravel "TaskResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="TaskType">The kind of work.</param>
/// <param name="Status">The status.</param>
/// <param name="Priority">The priority.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="SourceBinId">The bin the goods come from.</param>
/// <param name="DestinationBinId">The bin the goods go to.</param>
/// <param name="PlannedQuantity">The planned quantity.</param>
/// <param name="ConfirmedQuantity">The handled quantity.</param>
/// <param name="RemainingQuantity">The quantity still to be handled.</param>
/// <param name="AssignedTo">The operator.</param>
/// <param name="WaveId">The wave.</param>
/// <param name="Reference">The reference.</param>
/// <param name="DueAt">When the task is due.</param>
/// <param name="StartedAt">When the work started.</param>
/// <param name="CompletedAt">When the work ended.</param>
/// <param name="ShortReason">Why the task was closed short.</param>
/// <param name="SkipReason">Why the task was skipped.</param>
/// <param name="SkipCount">How many times it was skipped.</param>
/// <param name="Notes">The notes.</param>
/// <param name="StockMovementId">The posted stock movement.</param>
/// <param name="StockPostedAt">When the movement was posted.</param>
/// <param name="Warehouse">The warehouse reference.</param>
/// <param name="StockItem">The stock item reference.</param>
/// <param name="SourceBin">The source bin reference.</param>
/// <param name="DestinationBin">The destination bin reference.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record TaskDto(
    Guid Id,
    Guid WarehouseId,
    string TaskType,
    string Status,
    int Priority,
    Guid? StockItemId,
    Guid? SourceBinId,
    Guid? DestinationBinId,
    decimal PlannedQuantity,
    decimal ConfirmedQuantity,
    decimal RemainingQuantity,
    Guid? AssignedTo,
    Guid? WaveId,
    string? Reference,
    DateTime? DueAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    string? ShortReason,
    string? SkipReason,
    int SkipCount,
    string? Notes,
    Guid? StockMovementId,
    DateTime? StockPostedAt,
    WmsRefDto? Warehouse,
    TaskItemDto? StockItem,
    TaskBinDto? SourceBin,
    TaskBinDto? DestinationBin,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
