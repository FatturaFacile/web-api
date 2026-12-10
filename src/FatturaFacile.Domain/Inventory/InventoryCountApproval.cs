// <copyright file="InventoryCountApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// One level of the multi-level approval of the differences of a count session (the legacy "inventory_count_approvals"): level 1 is
/// the warehouse manager, level 2 the finance approver, who waits for level 1.
/// </summary>
/// <param name="sessionId">The session.</param>
/// <param name="adjustmentId">The adjustment that carries the differences.</param>
/// <param name="level">The level (1 or 2).</param>
/// <param name="requiredRole">The role that decides the level.</param>
public sealed class InventoryCountApproval(Guid sessionId, Guid adjustmentId, int level, string requiredRole) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a level waiting for a decision.
    /// </summary>
    public const string Pending = "pending";

    /// <summary>
    /// The status of an approved level.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The status of a rejected level.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The status of a level that no longer needs a decision because another level was rejected.
    /// </summary>
    public const string Cancelled = "cancelled";

    /// <summary>
    /// The role of level 1.
    /// </summary>
    public const string WarehouseManagerRole = "warehouse_manager";

    /// <summary>
    /// The role of level 2.
    /// </summary>
    public const string FinanceRole = "finance";

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 1000;

    private InventoryCountApproval()
        : this(Guid.Empty, Guid.Empty, level: 1, requiredRole: WarehouseManagerRole)
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the session.
    /// </summary>
    public Guid InventoryCountSessionId { get; } = sessionId;

    /// <summary>
    /// Gets the adjustment that carries the differences.
    /// </summary>
    public Guid InventoryAdjustmentId { get; } = adjustmentId;

    /// <summary>
    /// Gets the level (1 or 2).
    /// </summary>
    public int Level { get; } = level;

    /// <summary>
    /// Gets the role that decides the level.
    /// </summary>
    public string RequiredRole { get; } = requiredRole;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = Pending;

    /// <summary>
    /// Gets who decided the level.
    /// </summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>
    /// Gets when the level was decided.
    /// </summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>
    /// Gets the notes (or the reason of a rejection).
    /// </summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Approves the level.
    /// </summary>
    /// <param name="userId">The approver.</param>
    /// <param name="at">When it was approved.</param>
    /// <param name="notes">The notes.</param>
    public void Approve(Guid? userId, DateTime at, string? notes) => Decide(Approved, userId, at, notes);

    /// <summary>
    /// Rejects the level.
    /// </summary>
    /// <param name="userId">The approver.</param>
    /// <param name="at">When it was rejected.</param>
    /// <param name="reason">The reason.</param>
    public void Reject(Guid? userId, DateTime at, string reason) => Decide(Rejected, userId, at, reason);

    /// <summary>
    /// Cancels the level because another one was rejected.
    /// </summary>
    public void Cancel() => Status = Cancelled;

    private void Decide(string status, Guid? userId, DateTime at, string? notes)
    {
        Status = status;
        DecidedBy = userId;
        DecidedAt = at;
        Notes = notes;
    }
}
