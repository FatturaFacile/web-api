// <copyright file="QuoteApprovalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The request of the approval of one level of the approval ladder for a quote (Laravel "QuoteApprovalRequest", table
/// "quote_approval_requests").
/// </summary>
/// <param name="quoteId">The quote.</param>
/// <param name="level">The level that must decide.</param>
/// <param name="requiredRole">The role that decides the level.</param>
public sealed class QuoteApprovalRequest(Guid quoteId, int level, string requiredRole) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the quote.
    /// </summary>
    public Guid QuoteId { get; } = quoteId;

    /// <summary>
    /// Gets the level.
    /// </summary>
    public int Level { get; } = level;

    /// <summary>
    /// Gets the role that decides the level.
    /// </summary>
    public string RequiredRole { get; } = requiredRole;

    /// <summary>
    /// Gets the status, one of <see cref="QuoteApprovalStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = QuoteApprovalStatuses.Pending;

    /// <summary>
    /// Gets the thresholds that triggered the level, as a JSON array.
    /// </summary>
    public string? Triggers { get; private set; }

    /// <summary>
    /// Gets the user that submitted the quote.
    /// </summary>
    public Guid? RequestedBy { get; private set; }

    /// <summary>
    /// Gets the user that approved the level.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the user that rejected the quote.
    /// </summary>
    public Guid? RejectedBy { get; private set; }

    /// <summary>
    /// Gets the instant of the decision.
    /// </summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Assigns the owning tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who asked the approval and which thresholds were breached.
    /// </summary>
    /// <param name="requestedBy">The requesting user.</param>
    /// <param name="triggers">The triggers, as a JSON array.</param>
    public void Open(Guid? requestedBy, string? triggers)
    {
        RequestedBy = requestedBy;
        Triggers = triggers;
    }

    /// <summary>
    /// Approves the level.
    /// </summary>
    /// <param name="approvedBy">The deciding user.</param>
    /// <param name="at">The instant.</param>
    public void Approve(Guid? approvedBy, DateTime at)
    {
        Status = QuoteApprovalStatuses.Approved;
        ApprovedBy = approvedBy;
        DecidedAt = at;
    }

    /// <summary>
    /// Rejects the quote at this level.
    /// </summary>
    /// <param name="rejectedBy">The deciding user.</param>
    /// <param name="at">The instant.</param>
    /// <param name="reason">The reason.</param>
    public void Reject(Guid? rejectedBy, DateTime at, string? reason)
    {
        Status = QuoteApprovalStatuses.Rejected;
        RejectedBy = rejectedBy;
        DecidedAt = at;
        RejectionReason = reason;
    }
}
