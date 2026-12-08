// <copyright file="RequisitionApprovalLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Requisitions;

/// <summary>
/// An immutable entry of the approval history of a requisition (Laravel "purchase_requisition_approval_logs").
/// </summary>
public sealed class RequisitionApprovalLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The submission action.</summary>
    public const string Submitted = "submitted";

    /// <summary>The budget check action.</summary>
    public const string BudgetChecked = "budget_checked";

    /// <summary>The approval action.</summary>
    public const string Approved = "approved";

    /// <summary>The rejection action.</summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// Initializes a new instance of the <see cref="RequisitionApprovalLog"/> class.
    /// </summary>
    /// <param name="requisitionId">The requisition.</param>
    /// <param name="stepLevel">The approval tier (0 for the submission and the budget check).</param>
    /// <param name="action">The action: submitted, budget_checked, approved, rejected or recalled.</param>
    /// <param name="channel">The channel: web, mobile, email_one_click or push_one_click.</param>
    /// <param name="actedAt">The instant.</param>
    public RequisitionApprovalLog(Guid requisitionId, int stepLevel, string action, string channel, DateTime actedAt)
    {
        PurchaseRequisitionId = requisitionId;
        ApprovalStepLevel = stepLevel;
        Action = action;
        Channel = channel;
        ActedAt = actedAt;
    }

    private RequisitionApprovalLog()
    {
        Action = string.Empty;
        Channel = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requisition.
    /// </summary>
    public Guid PurchaseRequisitionId { get; }

    /// <summary>
    /// Gets the tier.
    /// </summary>
    public int ApprovalStepLevel { get; }

    /// <summary>
    /// Gets the acting user.
    /// </summary>
    public Guid? ApproverUserId { get; private set; }

    /// <summary>
    /// Gets the action.
    /// </summary>
    public string Action { get; }

    /// <summary>
    /// Gets the channel.
    /// </summary>
    public string Channel { get; }

    /// <summary>
    /// Gets the comment.
    /// </summary>
    public string? Comment { get; private set; }

    /// <summary>
    /// Gets the client address.
    /// </summary>
    public string? IpAddress { get; private set; }

    /// <summary>
    /// Gets the client user agent.
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Gets the JSON metadata.
    /// </summary>
    public string? Metadata { get; private set; }

    /// <summary>
    /// Gets the instant of the action.
    /// </summary>
    public DateTime ActedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the optional details of the entry.
    /// </summary>
    /// <param name="approverUserId">The acting user.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="ipAddress">The client address.</param>
    /// <param name="userAgent">The client user agent.</param>
    /// <param name="metadata">The JSON metadata.</param>
    public void SetDetails(Guid? approverUserId, string? comment, string? ipAddress, string? userAgent, string? metadata)
    {
        ApproverUserId = approverUserId;
        Comment = comment;
        IpAddress = ipAddress;
        UserAgent = userAgent is { Length: > 500 } ? userAgent[..500] : userAgent;
        Metadata = metadata;
    }
}
