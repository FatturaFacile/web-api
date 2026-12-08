// <copyright file="PurchaseRequisition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// An internal request to buy goods or services (Laravel "purchase_requisitions"): written as a draft, checked against the
/// budget, approved along a chain of tiers and then converted into an RFQ or a purchase order.
/// </summary>
public sealed class PurchaseRequisition : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of a title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>The maximum length of the free text fields.</summary>
    public const int TextMaxLength = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="PurchaseRequisition"/> class.
    /// </summary>
    /// <param name="number">The gapless requisition number.</param>
    /// <param name="requesterUserId">The user who asks for the purchase.</param>
    public PurchaseRequisition(string number, Guid requesterUserId)
    {
        RequisitionNumber = CatalogText.Required(number, 100, nameof(number));
        RequesterUserId = requesterUserId;
    }

    private PurchaseRequisition()
    {
        RequisitionNumber = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requisition number.
    /// </summary>
    public string RequisitionNumber { get; }

    /// <summary>
    /// Gets the title.
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the requester.
    /// </summary>
    public Guid RequesterUserId { get; }

    /// <summary>
    /// Gets the department.
    /// </summary>
    public Guid? DepartmentId { get; private set; }

    /// <summary>
    /// Gets the header cost center.
    /// </summary>
    public Guid? CostCenterId { get; private set; }

    /// <summary>
    /// Gets the project.
    /// </summary>
    public Guid? ProjectId { get; private set; }

    /// <summary>
    /// Gets the urgency.
    /// </summary>
    public string Urgency { get; private set; } = "normal";

    /// <summary>
    /// Gets the requested delivery date.
    /// </summary>
    public DateOnly? RequestedDeliveryDate { get; private set; }

    /// <summary>
    /// Gets the economic justification.
    /// </summary>
    public string? EconomicJustification { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the estimated total.
    /// </summary>
    public decimal TotalEstimatedAmount { get; private set; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = RequisitionStatuses.Draft;

    /// <summary>
    /// Gets the JSON snapshot of the last budget check.
    /// </summary>
    public string? BudgetCheckSnapshot { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the requester acknowledged a budget warning.
    /// </summary>
    public bool BudgetWarningAcknowledged { get; private set; }

    /// <summary>
    /// Gets the tier waiting for a decision.
    /// </summary>
    public int? CurrentApprovalLevel { get; private set; }

    /// <summary>
    /// Gets the JSON approval chain (the tiers that must approve).
    /// </summary>
    public string? ApprovalChain { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the requisition is locked by its approval.
    /// </summary>
    public bool IsLocked { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets when it was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets when it was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets when it was rejected.
    /// </summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>
    /// Gets the rejection reason.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets when it was cancelled.
    /// </summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>
    /// Gets when it was fully converted.
    /// </summary>
    public DateTime? ConvertedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the header fields (a blocked or rejected requisition goes back to draft).
    /// </summary>
    /// <param name="header">The header fields.</param>
    public void Revise(RequisitionHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        EconomicJustification = CatalogText.Optional(header.Justification, TextMaxLength, nameof(header));
        var trimmed = (header.Title ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            trimmed = EconomicJustification is { Length: > 0 } text ? text[..Math.Min(120, text.Length)] : RequisitionNumber;
        }

        Title = CatalogText.Required(trimmed, TitleMaxLength, nameof(header));
        DepartmentId = header.DepartmentId;
        CostCenterId = header.CostCenterId;
        ProjectId = header.ProjectId;
        Urgency = CatalogText.Required(header.Urgency, 50, nameof(header));
        RequestedDeliveryDate = header.DeliveryDate;
        Currency = CatalogText.Required(header.Currency, 3, nameof(header)).ToUpperInvariant();
        Notes = CatalogText.Optional(header.Notes, TextMaxLength, nameof(header));
        if (StatusMatch.In(Status, RequisitionStatuses.BudgetExceededBlocked, RequisitionStatuses.Rejected))
        {
            Status = RequisitionStatuses.Draft;
            BudgetCheckSnapshot = null;
            BudgetWarningAcknowledged = false;
        }
    }

    /// <summary>
    /// Stores the estimated total.
    /// </summary>
    /// <param name="total">The total.</param>
    public void SetTotal(decimal total) => TotalEstimatedAmount = total;

    /// <summary>
    /// Records the snapshot of a budget check.
    /// </summary>
    /// <param name="snapshotJson">The JSON snapshot.</param>
    public void RecordBudgetCheck(string snapshotJson) => BudgetCheckSnapshot = snapshotJson;

    /// <summary>
    /// Records that a budget warning was acknowledged.
    /// </summary>
    public void AcknowledgeBudgetWarning() => BudgetWarningAcknowledged = true;

    /// <summary>
    /// Stops the submission because the budget is exceeded under a hard block.
    /// </summary>
    public void BlockForBudget()
    {
        Status = RequisitionStatuses.BudgetExceededBlocked;
        IsLocked = false;
    }

    /// <summary>
    /// Approves the requisition without any approver (no tier is required).
    /// </summary>
    /// <param name="at">The instant.</param>
    public void AutoApprove(DateTime at)
    {
        Status = RequisitionStatuses.Approved;
        SubmittedAt = at;
        ApprovedAt = at;
        CurrentApprovalLevel = null;
        IsLocked = false;
    }

    /// <summary>
    /// Starts the approval chain.
    /// </summary>
    /// <param name="chainJson">The JSON chain.</param>
    /// <param name="firstLevel">The first tier level.</param>
    /// <param name="at">The instant.</param>
    public void StartApproval(string chainJson, int firstLevel, DateTime at)
    {
        Status = RequisitionStatuses.PendingApproval;
        ApprovalChain = chainJson;
        CurrentApprovalLevel = firstLevel;
        SubmittedAt = at;
        IsLocked = true;
    }

    /// <summary>
    /// Moves the approval to the next tier.
    /// </summary>
    /// <param name="level">The tier level.</param>
    public void AdvanceTo(int level) => CurrentApprovalLevel = level;

    /// <summary>
    /// Completes the approval.
    /// </summary>
    /// <param name="at">The instant.</param>
    public void Approve(DateTime at)
    {
        Status = RequisitionStatuses.Approved;
        ApprovedAt = at;
        CurrentApprovalLevel = null;
        IsLocked = false;
    }

    /// <summary>
    /// Rejects the requisition.
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="reason">The reason.</param>
    public void Reject(DateTime at, string? reason)
    {
        Status = RequisitionStatuses.Rejected;
        RejectedAt = at;
        RejectionReason = reason;
        CurrentApprovalLevel = null;
        IsLocked = false;
    }

    /// <summary>
    /// Cancels the requisition.
    /// </summary>
    /// <param name="at">The instant.</param>
    public void Cancel(DateTime at)
    {
        Status = RequisitionStatuses.Cancelled;
        CancelledAt = at;
        IsLocked = false;
    }

    /// <summary>
    /// Sets the status written by the sourcing and conversion flows.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="at">The instant (stored as the conversion time when the requisition is converted).</param>
    /// <param name="locked">Whether the requisition stays locked.</param>
    public void SetFlowStatus(string status, DateTime at, bool locked)
    {
        Status = status;
        IsLocked = locked;
        if (StatusMatch.Is(status, RequisitionStatuses.Converted))
        {
            ConvertedAt = at;
        }
    }
}
