// <copyright file="WmsTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A unit of warehouse work (putaway, pick, replenish, count, move), table "wms_tasks" (Laravel "WmsTask"). The task slices add the
/// operator workflow; the wave and slotting slices plan and create tasks.
/// </summary>
public sealed class WmsTask : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The priority of a task when none is given.</summary>
    public const int DefaultPriority = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="WmsTask"/> class, open.
    /// </summary>
    /// <param name="warehouseId">The warehouse of the task.</param>
    /// <param name="taskType">The kind of work, see <see cref="WmsTaskTypes"/>.</param>
    /// <param name="plannedQuantity">The quantity to handle.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is unknown or the quantity is negative.</exception>
    public WmsTask(Guid warehouseId, string taskType, decimal plannedQuantity)
    {
        WarehouseId = warehouseId;
        TaskType = WmsTaskTypes.All.Contains(taskType, StringComparer.Ordinal)
            ? taskType
            : throw new ArgumentOutOfRangeException(nameof(taskType), taskType, "The task type is unknown.");
        PlannedQuantity = plannedQuantity >= 0m
            ? plannedQuantity
            : throw new ArgumentOutOfRangeException(nameof(plannedQuantity), plannedQuantity, "The planned quantity cannot be negative.");
        Status = WmsTaskStatuses.Open;
        Priority = DefaultPriority;
    }

    /// <summary>Initializes a new instance of the <see cref="WmsTask"/> class for the persistence layer.</summary>
    private WmsTask()
    {
        TaskType = WmsTaskTypes.Pick;
        Status = WmsTaskStatuses.Open;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse of the task.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the kind of work, see <see cref="WmsTaskTypes"/>.</summary>
    public string TaskType { get; }

    /// <summary>Gets the status, see <see cref="WmsTaskStatuses"/>.</summary>
    public string Status { get; }

    /// <summary>Gets the priority (higher goes first).</summary>
    public int Priority { get; private set; }

    /// <summary>Gets the stock item to handle.</summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>Gets the bin the goods come from.</summary>
    public Guid? SourceBinId { get; private set; }

    /// <summary>Gets the bin the goods go to.</summary>
    public Guid? DestinationBinId { get; private set; }

    /// <summary>Gets the quantity to handle.</summary>
    public decimal PlannedQuantity { get; }

    /// <summary>Gets the quantity handled so far.</summary>
    public decimal ConfirmedQuantity { get; }

    /// <summary>Gets the operator the task is assigned to.</summary>
    public Guid? AssignedTo { get; }

    /// <summary>Gets the wave that groups the task.</summary>
    public Guid? WaveId { get; private set; }

    /// <summary>Gets the reference of the document or the process that created the task.</summary>
    public string? Reference { get; private set; }

    /// <summary>Gets when the task is due.</summary>
    public DateTime? DueAt { get; private set; }

    /// <summary>Gets when the work started.</summary>
    public DateTime? StartedAt { get; }

    /// <summary>Gets when the work ended.</summary>
    public DateTime? CompletedAt { get; }

    /// <summary>Gets why the task was closed short.</summary>
    public string? ShortReason { get; }

    /// <summary>Gets why the task was skipped.</summary>
    public string? SkipReason { get; }

    /// <summary>Gets how many times the task was skipped.</summary>
    public int SkipCount { get; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the key of the stock posting the confirmation made.</summary>
    public string? StockPostingKey { get; }

    /// <summary>Gets the stock movement the confirmation posted.</summary>
    public Guid? StockMovementId { get; }

    /// <summary>Gets when the stock movement was posted.</summary>
    public DateTime? StockPostedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the stock item and the bins of the work.</summary>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="sourceBinId">The bin the goods come from.</param>
    /// <param name="destinationBinId">The bin the goods go to.</param>
    public void Route(Guid? stockItemId, Guid? sourceBinId, Guid? destinationBinId)
    {
        StockItemId = stockItemId;
        SourceBinId = sourceBinId;
        DestinationBinId = destinationBinId;
    }

    /// <summary>Sets the priority, the reference, the due moment and the notes.</summary>
    /// <param name="priority">The priority.</param>
    /// <param name="reference">The reference.</param>
    /// <param name="dueAt">When the task is due.</param>
    /// <param name="notes">The notes.</param>
    public void Schedule(int priority, string? reference, DateTime? dueAt, string? notes)
    {
        Priority = priority;
        Reference = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));
        DueAt = dueAt;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>Puts the task in a wave.</summary>
    /// <param name="waveId">The wave.</param>
    public void JoinWave(Guid waveId) => WaveId = waveId;

    /// <summary>Takes the task out of its wave.</summary>
    public void LeaveWave() => WaveId = null;
}
