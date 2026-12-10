// <copyright file="InventoryAdjustment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A stock adjustment (table "inventory_adjustments"): a numbered, reasoned set of stock corrections of one warehouse. The
/// corrections are the <see cref="InventoryAdjustmentLine"/> rows. An adjustment worth more than the approval threshold waits
/// for a manager; the others are posted at once.
/// </summary>
/// <param name="warehouseId">The warehouse.</param>
/// <param name="adjustmentNumber">The number (at most 100 characters, unique per tenant).</param>
/// <param name="reason">The reason.</param>
/// <param name="createdByUserId">The user that created the adjustment.</param>
public sealed class InventoryAdjustment(Guid warehouseId, string adjustmentNumber, string reason, Guid? createdByUserId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of an adjustment that waits for approval.
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The status of an approved (posted) adjustment.
    /// </summary>
    public const string Approved = "approved";

    /// <summary>
    /// The status of a rejected adjustment.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// The maximum length of an adjustment number.
    /// </summary>
    public const int NumberMaxLength = 100;

    /// <summary>
    /// The maximum length of a notes text.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of the reason of a decision.
    /// </summary>
    public const int DecisionReasonMaxLength = 1000;

    /// <summary>
    /// The reasons an adjustment can have.
    /// </summary>
    public static readonly IReadOnlyList<string> Reasons = ["cycle_count_variance", "damage_loss", "obsolete_write_off", "found_stock", "scrap"];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company the adjustment belongs to, if scoped.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Guid WarehouseId { get; } = warehouseId;

    /// <summary>
    /// Gets the adjustment number.
    /// </summary>
    public string AdjustmentNumber { get; } = adjustmentNumber;

    /// <summary>
    /// Gets the reason.
    /// </summary>
    public string Reason { get; } = reason;

    /// <summary>
    /// Gets the status: "draft", "pending_approval", "approved" or "rejected".
    /// </summary>
    public string Status { get; private set; } = Approved;

    /// <summary>
    /// Gets the net valuation change of the lines (quantity delta times unit cost), with two decimals.
    /// </summary>
    public decimal NetValuationChange { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the adjustment is locked while it waits for approval.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the user that created the adjustment.
    /// </summary>
    public Guid? CreatedByUserId { get; } = createdByUserId;

    /// <summary>
    /// Gets the user that approved the adjustment.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when the adjustment was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the journal entry of the cost impact, once posted to the general ledger.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets when the cost impact was posted to the general ledger.
    /// </summary>
    public DateTime? GlPostedAt { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the reason sent with the approval or rejection.
    /// </summary>
    public string? DecisionReason { get; private set; }

    /// <summary>
    /// Gets the notes sent with the approval or rejection.
    /// </summary>
    public string? DecisionNotes { get; private set; }

    /// <summary>
    /// Gets the user the decision was delegated to.
    /// </summary>
    public Guid? DelegatedToUserId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores what the approver sent with the decision.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="delegatedTo">The user the decision is delegated to.</param>
    public void RecordDecision(string? reason, string? notes, Guid? delegatedTo)
    {
        DecisionReason = reason;
        DecisionNotes = notes;
        DelegatedToUserId = delegatedTo;
    }

    /// <summary>
    /// Scopes the adjustment to a company.
    /// </summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Sets the value and the notes of the adjustment.
    /// </summary>
    /// <param name="netValuationChange">The net valuation change.</param>
    /// <param name="notes">The notes.</param>
    public void SetValue(decimal netValuationChange, string? notes)
    {
        NetValuationChange = netValuationChange;
        Notes = notes;
    }

    /// <summary>
    /// Sends the adjustment to approval and locks it.
    /// </summary>
    public void SubmitForApproval()
    {
        Status = PendingApproval;
        IsLocked = true;
    }

    /// <summary>
    /// Approves the adjustment.
    /// </summary>
    /// <param name="userId">The approver.</param>
    /// <param name="at">When it was approved.</param>
    public void Approve(Guid? userId, DateTime at)
    {
        Status = Approved;
        IsLocked = false;
        ApprovedBy = userId;
        ApprovedAt = at;
    }

    /// <summary>
    /// Records the posting of the cost impact to the general ledger.
    /// </summary>
    /// <param name="journalEntryId">The journal entry.</param>
    /// <param name="at">When it was posted.</param>
    public void MarkPostedToLedger(Guid journalEntryId, DateTime at)
    {
        JournalEntryId = journalEntryId;
        GlPostedAt = at;
    }

    /// <summary>
    /// Rejects the adjustment.
    /// </summary>
    public void Reject()
    {
        Status = Rejected;
        IsLocked = false;
    }
}
