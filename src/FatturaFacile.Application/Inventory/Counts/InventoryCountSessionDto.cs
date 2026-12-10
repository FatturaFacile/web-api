// <copyright file="InventoryCountSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// A physical count session (the legacy "InventoryCountSessionResource") with its freeze, approval and adjustment. The lines are
/// only present when they were loaded; they are blind while the session is blind, whoever asks.
/// </summary>
/// <param name="Id">The session.</param>
/// <param name="SessionNumber">The session number.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WarehouseZoneId">The zone the count is limited to.</param>
/// <param name="CountType">The kind of count.</param>
/// <param name="Status">The status.</param>
/// <param name="ScheduledDate">The day of the count ("yyyy-MM-dd").</param>
/// <param name="EffectiveAt">The moment the stock is valued at, for a retroactive count.</param>
/// <param name="SnapshotAt">The moment the system quantities were taken.</param>
/// <param name="CompletedAt">When the session was completed.</param>
/// <param name="IsLocked">Whether a workflow locked the session.</param>
/// <param name="IsBlind">Whether the sheet hides the system quantities.</param>
/// <param name="FreezesStock">Whether the counted area is frozen.</param>
/// <param name="FreezeScope">The freeze scope: "warehouse", "zone" or "bins".</param>
/// <param name="FrozenAt">When the area was frozen.</param>
/// <param name="AssignedTo">The user the count is assigned to.</param>
/// <param name="CycleCountPlanId">The cycle count plan the session comes from.</param>
/// <param name="InventoryAdjustmentId">The adjustment that posted the differences.</param>
/// <param name="ApprovalMode">The approval mode that decided the differences.</param>
/// <param name="ApprovalLevelRequired">The approval level the differences need.</param>
/// <param name="ApprovedBy">The user that approved the differences.</param>
/// <param name="ApprovedAt">When the differences were approved.</param>
/// <param name="Warehouse">The warehouse, when it was loaded.</param>
/// <param name="Lines">The lines, when they were loaded.</param>
/// <param name="CreatedAt">When the session was created.</param>
public sealed record InventoryCountSessionDto(
    Guid Id,
    string SessionNumber,
    Guid WarehouseId,
    Guid? WarehouseZoneId,
    string CountType,
    string Status,
    string ScheduledDate,
    DateTime? EffectiveAt,
    DateTime? SnapshotAt,
    DateTime? CompletedAt,
    bool IsLocked,
    bool IsBlind,
    bool FreezesStock,
    string? FreezeScope,
    DateTime? FrozenAt,
    Guid? AssignedTo,
    Guid? CycleCountPlanId,
    Guid? InventoryAdjustmentId,
    string? ApprovalMode,
    int ApprovalLevelRequired,
    Guid? ApprovedBy,
    DateTime? ApprovedAt,
    InventoryWarehouseDto? Warehouse,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<IReadOnlyDictionary<string, object?>>? Lines,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Maps a session.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="warehouse">The warehouse, or <see langword="null"/> when it was not loaded.</param>
    /// <param name="lines">The lines, or <see langword="null"/> when they were not loaded.</param>
    /// <param name="revealFirstCount">Whether the first count of a recounted line is shown to a blind session.</param>
    /// <returns>The DTO.</returns>
    public static InventoryCountSessionDto From(InventoryCountSession session, Warehouse? warehouse, IReadOnlyList<InventoryCountLine>? lines, bool revealFirstCount)
    {
        ArgumentNullException.ThrowIfNull(session);
        return new InventoryCountSessionDto(
            session.Id,
            session.SessionNumber,
            session.WarehouseId,
            session.WarehouseZoneId,
            session.CountType,
            session.Status,
            session.ScheduledDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            session.EffectiveAt,
            session.SnapshotAt,
            session.CompletedAt,
            session.IsLocked,
            session.IsBlind,
            session.FreezesStock,
            session.FreezeScope,
            session.FrozenAt,
            session.AssignedTo,
            session.CycleCountPlanId,
            session.InventoryAdjustmentId,
            session.ApprovalMode,
            session.ApprovalLevelRequired,
            session.ApprovedBy,
            session.ApprovedAt,
            warehouse is null ? null : InventoryWarehouseDto.From(warehouse),
            lines?.Select(l => InventoryCountLineMap.From(l, !session.IsBlind, revealFirstCount)).ToList(),
            session.CreatedAt);
    }
}
