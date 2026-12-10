// <copyright file="InventoryCountSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A physical count of a warehouse (table "inventory_count_sessions"): one <see cref="InventoryCountLine"/> per stock quant it
/// covers, each with the system quantity at the snapshot. A session may freeze the counted area until its differences are decided.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="sessionNumber">The number (at most 100 characters, unique per tenant).</param>
/// <param name="countType">The kind of count.</param>
/// <param name="scheduledDate">The day of the count.</param>
public sealed class InventoryCountSession(Guid warehouseId, string sessionNumber, string countType, DateOnly scheduledDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a session that is being counted.
    /// </summary>
    public const string InProgress = "in_progress";

    /// <summary>
    /// The status of a session whose differences wait for approval.
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The status of a session whose differences were posted.
    /// </summary>
    public const string Reconciled = "reconciled";

    /// <summary>
    /// The status of a cancelled session.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The freeze scope of the whole warehouse.
    /// </summary>
    public const string ScopeWarehouse = "warehouse";

    /// <summary>
    /// The freeze scope of one zone.
    /// </summary>
    public const string ScopeZone = "zone";

    /// <summary>
    /// The freeze scope of the counted bins.
    /// </summary>
    public const string ScopeBins = "bins";

    /// <summary>
    /// The maximum length of a session number.
    /// </summary>
    public const int NumberMaxLength = 100;

    /// <summary>
    /// The maximum length of a notes text.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The kinds of count.
    /// </summary>
    public static readonly IReadOnlyList<string> CountTypes = ["full_physical", "cycle_count_abc", "spot_check", "zone_sweep"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the session belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the zone the count is limited to, if any.
    /// </summary>
    public Guid? WarehouseZoneId { get; private set; }

    /// <summary>
    /// Gets the session number.
    /// </summary>
    public string SessionNumber { get; } = sessionNumber;

    /// <summary>
    /// Gets the kind of count.
    /// </summary>
    public string CountType { get; } = countType;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = InProgress;

    /// <summary>
    /// Gets the day of the count.
    /// </summary>
    public DateOnly ScheduledDate { get; } = scheduledDate;

    /// <summary>
    /// Gets the moment the counted stock is valued at (a retroactive count), if any.
    /// </summary>
    public DateTime? EffectiveAt { get; private set; }

    /// <summary>
    /// Gets the moment the system quantities were taken.
    /// </summary>
    public DateTime? SnapshotAt { get; private set; }

    /// <summary>
    /// Gets when the session was completed, if it was.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the session is locked by a workflow.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the sheet hides the system quantities.
    /// </summary>
    public bool IsBlind { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the counted area is frozen.
    /// </summary>
    public bool FreezesStock { get; private set; }

    /// <summary>
    /// Gets the scope of the freeze: "warehouse", "zone" or "bins".
    /// </summary>
    public string? FreezeScope { get; private set; }

    /// <summary>
    /// Gets when the area was frozen, if it was.
    /// </summary>
    public DateTime? FrozenAt { get; private set; }

    /// <summary>
    /// Gets the user the count is assigned to, if any.
    /// </summary>
    public Guid? AssignedTo { get; private set; }

    /// <summary>
    /// Gets the cycle count plan the session comes from, if any.
    /// </summary>
    public Guid? CycleCountPlanId { get; private set; }

    /// <summary>
    /// Gets the adjustment that posted the differences, if any.
    /// </summary>
    public Guid? InventoryAdjustmentId { get; private set; }

    /// <summary>
    /// Gets the approval mode that decided the differences, if any.
    /// </summary>
    public string? ApprovalMode { get; private set; }

    /// <summary>
    /// Gets the approval level the differences need.
    /// </summary>
    public int ApprovalLevelRequired { get; private set; }

    /// <summary>
    /// Gets the user that approved the differences, if any.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when the differences were approved, if they were.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Assigns the company of the session.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Opens the session: the scope, the snapshot, the blind flag, the freeze and the assignee.
    /// </summary>
    /// <param name="zoneId">The zone the count is limited to, if any.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="effectiveAt">The moment the stock is valued at, if retroactive.</param>
    /// <param name="snapshotAt">The moment the system quantities were taken.</param>
    /// <param name="isBlind">Whether the sheet hides the system quantities.</param>
    /// <param name="assignedTo">The assignee, if any.</param>
    public void Open(Guid? zoneId, string? notes, DateTime? effectiveAt, DateTime snapshotAt, bool isBlind, Guid? assignedTo)
    {
        WarehouseZoneId = zoneId;
        Notes = notes;
        EffectiveAt = effectiveAt;
        SnapshotAt = snapshotAt;
        IsBlind = isBlind;
        AssignedTo = assignedTo;
        Status = InProgress;
    }

    /// <summary>
    /// Freezes the counted area.
    /// </summary>
    /// <param name="scope">The freeze scope.</param>
    /// <param name="at">When the area is frozen.</param>
    public void Freeze(string scope, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        FreezesStock = true;
        FreezeScope = scope;
        FrozenAt = at;
    }

    /// <summary>
    /// Ties the session to the cycle count plan that scheduled it.
    /// </summary>
    /// <param name="planId">The plan.</param>
    public void FromPlan(Guid? planId) => CycleCountPlanId = planId;

    /// <summary>
    /// Locks or unlocks the session (a workflow decides its differences).
    /// </summary>
    /// <param name="locked">Whether the session is locked.</param>
    public void Lock(bool locked) => IsLocked = locked;

    /// <summary>
    /// Marks the differences as waiting for approval at a level.
    /// </summary>
    /// <param name="mode">The approval mode.</param>
    /// <param name="level">The approval level the differences need.</param>
    public void RequireApproval(string mode, int level)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);
        Status = PendingApproval;
        ApprovalMode = mode;
        ApprovalLevelRequired = level;
    }

    /// <summary>
    /// Completes the session: the differences were approved and posted by an adjustment.
    /// </summary>
    /// <param name="adjustmentId">The adjustment that posted the differences, if any.</param>
    /// <param name="approvedBy">The user that approved the differences, if any.</param>
    /// <param name="at">When the session is completed.</param>
    public void Complete(Guid? adjustmentId, Guid? approvedBy, DateTime at)
    {
        Status = Reconciled;
        InventoryAdjustmentId = adjustmentId;
        ApprovedBy = approvedBy;
        ApprovedAt = at;
        CompletedAt = at;
    }

    /// <summary>
    /// Records the freeze scope of a session that does not freeze the stock.
    /// </summary>
    /// <param name="scope">The scope the session would freeze.</param>
    public void SetScope(string scope)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        FreezeScope = scope;
    }

    /// <summary>
    /// Gets a value indicating whether counts can still be recorded: the session is in progress and no workflow locked it.
    /// </summary>
    /// <returns><see langword="true"/> when the counters can work.</returns>
    public bool AcceptsCounts() => string.Equals(Status, InProgress, StringComparison.Ordinal) && !IsLocked;

    /// <summary>
    /// Gets a value indicating whether the session is still open: its counts may change and its freeze holds.
    /// </summary>
    /// <returns><see langword="true"/> when in progress or waiting for approval.</returns>
    public bool IsOpen() => string.Equals(Status, InProgress, StringComparison.Ordinal) || string.Equals(Status, PendingApproval, StringComparison.Ordinal);

    /// <summary>
    /// Assigns the session to the user who counts it.
    /// </summary>
    /// <param name="assignee">The counter, or <see langword="null"/> to clear the assignment.</param>
    public void Assign(Guid? assignee) => AssignedTo = assignee;

    /// <summary>
    /// Freezes the stock of the session from <paramref name="at"/> on.
    /// </summary>
    /// <param name="at">When the freeze starts.</param>
    public void FreezeNow(DateTime at)
    {
        FreezesStock = true;
        FrozenAt = at;
    }

    /// <summary>
    /// Releases the stock freeze.
    /// </summary>
    public void Unfreeze() => FreezesStock = false;

    /// <summary>
    /// Cancels the session: nothing is posted and the freeze ends.
    /// </summary>
    /// <param name="at">When it was cancelled.</param>
    public void Cancel(DateTime at)
    {
        Status = Cancelled;
        CompletedAt = at;
    }

    /// <summary>
    /// Submits the differences: the session is reconciled at once, or waits for the approval of the adjustment.
    /// </summary>
    /// <param name="adjustmentId">The adjustment that carries the differences.</param>
    /// <param name="mode">The approval mode of the policy.</param>
    /// <param name="levels">The approval levels the differences need (0 when none).</param>
    /// <param name="pending">Whether the differences wait for an approval.</param>
    /// <param name="approvedBy">The approver, when nothing needs approval.</param>
    /// <param name="at">When the differences were submitted.</param>
    public void SubmitDifferences(Guid adjustmentId, string mode, int levels, bool pending, Guid? approvedBy, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);

        Status = pending ? PendingApproval : Reconciled;
        CompletedAt = at;
        InventoryAdjustmentId = adjustmentId;
        ApprovedBy = approvedBy;
        ApprovedAt = pending ? null : at;
        ApprovalLevelRequired = levels;
        ApprovalMode = mode;
    }

    /// <summary>
    /// Reconciles the session once its differences are approved and posted.
    /// </summary>
    /// <param name="approvedBy">The last approver.</param>
    /// <param name="at">When the differences were approved.</param>
    public void Reconcile(Guid? approvedBy, DateTime at)
    {
        Status = Reconciled;
        IsLocked = false;
        ApprovedBy = approvedBy;
        ApprovedAt = at;
    }

    /// <summary>
    /// Puts a rejected session back in progress, to be recounted and submitted again.
    /// </summary>
    public void ReturnToCounting()
    {
        Status = InProgress;
        IsLocked = false;
        InventoryAdjustmentId = null;
        CompletedAt = null;
        ApprovalLevelRequired = 0;
    }
}
