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
public sealed class WmsTask : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>The longest reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The priority of a task when none is given.</summary>
    public const int DefaultPriority = 50;

    /// <summary>The longest short or skip reason.</summary>
    public const int ReasonMaxLength = 255;

    /// <summary>The skips after which a task is parked for a supervisor instead of going back to the queue.</summary>
    public const int MaxSkips = 3;

    /// <summary>The priority points a task loses every time it is skipped.</summary>
    public const int SkipPenalty = 10;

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
    public int LockVersion { get; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse of the task.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the kind of work, see <see cref="WmsTaskTypes"/>.</summary>
    public string TaskType { get; }

    /// <summary>Gets the status, see <see cref="WmsTaskStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the priority (higher goes first).</summary>
    public int Priority { get; private set; }

    /// <summary>Gets the stock item to handle.</summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>Gets the bin the goods come from.</summary>
    public Guid? SourceBinId { get; private set; }

    /// <summary>Gets the bin the goods go to.</summary>
    public Guid? DestinationBinId { get; private set; }

    /// <summary>Gets the quantity to handle.</summary>
    public decimal PlannedQuantity { get; private set; }

    /// <summary>Gets the quantity handled so far.</summary>
    public decimal ConfirmedQuantity { get; private set; }

    /// <summary>Gets the operator the task is assigned to.</summary>
    public Guid? AssignedTo { get; private set; }

    /// <summary>Gets the wave that groups the task.</summary>
    public Guid? WaveId { get; private set; }

    /// <summary>Gets the reference of the document or the process that created the task.</summary>
    public string? Reference { get; private set; }

    /// <summary>Gets when the task is due.</summary>
    public DateTime? DueAt { get; private set; }

    /// <summary>Gets when the work started.</summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>Gets when the work ended.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets why the task was closed short.</summary>
    public string? ShortReason { get; private set; }

    /// <summary>Gets why the task was skipped.</summary>
    public string? SkipReason { get; private set; }

    /// <summary>Gets how many times the task was skipped.</summary>
    public int SkipCount { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the key of the stock posting the confirmation made.</summary>
    public string? StockPostingKey { get; private set; }

    /// <summary>Gets the stock movement the confirmation posted.</summary>
    public Guid? StockMovementId { get; private set; }

    /// <summary>Gets when the stock movement was posted.</summary>
    public DateTime? StockPostedAt { get; private set; }

    /// <summary>Gets the quantity still to be handled, never negative.</summary>
    public decimal RemainingQuantity => Math.Max(PlannedQuantity - ConfirmedQuantity, 0m);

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

    /// <summary>Changes the quantity to handle.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is negative.</exception>
    public void Plan(decimal quantity) => PlannedQuantity = quantity >= 0m
        ? quantity
        : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "The planned quantity cannot be negative.");

    /// <summary>Reserves the task for an operator, or puts it back in the queue when none is given.</summary>
    /// <param name="userId">The operator.</param>
    /// <exception cref="InvalidOperationException">The task is not open or assigned.</exception>
    public void Assign(Guid? userId)
    {
        RequireQueued();
        AssignedTo = userId;
        Status = userId is null ? WmsTaskStatuses.Open : WmsTaskStatuses.Assigned;
    }

    /// <summary>Starts the work on the task.</summary>
    /// <param name="userId">The operator.</param>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The task is not open or assigned.</exception>
    public void Start(Guid userId, DateTime at)
    {
        RequireQueued();
        AssignedTo = userId;
        Status = WmsTaskStatuses.InProgress;
        StartedAt = at;
    }

    /// <summary>Completes the task in progress with the whole planned quantity.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The task is not in progress.</exception>
    public void Confirm(DateTime at)
    {
        Require(WmsTaskStatuses.InProgress);
        ConfirmedQuantity = PlannedQuantity;
        Status = WmsTaskStatuses.Completed;
        CompletedAt = at;
    }

    /// <summary>Completes the task in progress with less than planned.</summary>
    /// <param name="quantity">The quantity handled, zero allowed.</param>
    /// <param name="reason">Why less was handled.</param>
    /// <param name="at">When.</param>
    /// <exception cref="ArgumentOutOfRangeException">The quantity is not below the planned one.</exception>
    /// <exception cref="InvalidOperationException">The task is not in progress.</exception>
    public void CompleteShort(decimal quantity, string reason, DateTime at)
    {
        Require(WmsTaskStatuses.InProgress);
        ConfirmedQuantity = quantity >= 0m && quantity < PlannedQuantity
            ? quantity
            : throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "A short quantity is below the planned quantity.");
        ShortReason = CatalogText.Required(reason, ReasonMaxLength, nameof(reason));
        Status = WmsTaskStatuses.ShortCompleted;
        CompletedAt = at;
    }

    /// <summary>
    /// Sends the task back to the queue with a lower priority and no operator; after <see cref="MaxSkips"/> skips it is parked as
    /// skipped for a supervisor.
    /// </summary>
    /// <param name="reason">Why the operator cannot do it.</param>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The task is closed.</exception>
    public void Skip(string reason, DateTime at)
    {
        RequireActive();
        SkipReason = CatalogText.Required(reason, ReasonMaxLength, nameof(reason));
        SkipCount++;
        var parked = SkipCount >= MaxSkips;
        Status = parked ? WmsTaskStatuses.Skipped : WmsTaskStatuses.Open;
        Priority = Math.Max(0, Priority - SkipPenalty);
        AssignedTo = null;
        StartedAt = null;
        CompletedAt = parked ? at : null;
    }

    /// <summary>Cancels a task that is not closed yet.</summary>
    /// <param name="at">When.</param>
    /// <exception cref="InvalidOperationException">The task is closed.</exception>
    public void Cancel(DateTime at)
    {
        RequireActive();
        Status = WmsTaskStatuses.Cancelled;
        CompletedAt = at;
    }

    /// <summary>Records the stock movement the confirmation posted.</summary>
    /// <param name="postingKey">The key of the posting.</param>
    /// <param name="movementId">The stock movement.</param>
    /// <param name="at">When.</param>
    public void RecordStockPosting(string postingKey, Guid movementId, DateTime at)
    {
        StockPostingKey = postingKey;
        StockMovementId = movementId;
        StockPostedAt = at;
    }

    /// <summary>Puts the task in a wave.</summary>
    /// <param name="waveId">The wave.</param>
    public void JoinWave(Guid waveId) => WaveId = waveId;

    /// <summary>Takes the task out of its wave.</summary>
    public void LeaveWave() => WaveId = null;

    private void Require(string status)
    {
        if (!string.Equals(Status, status, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"The task is {Status}, not {status}.");
        }
    }

    private void RequireQueued()
    {
        if (Status is not (WmsTaskStatuses.Open or WmsTaskStatuses.Assigned))
        {
            throw new InvalidOperationException($"The task is {Status}, not queued.");
        }
    }

    private void RequireActive()
    {
        if (!WmsTaskStatuses.Active.Contains(Status, StringComparer.Ordinal))
        {
            throw new InvalidOperationException($"The task is {Status}, it is closed.");
        }
    }
}
