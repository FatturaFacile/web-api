// <copyright file="CreditLimitRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>
/// A request to change the credit limit of a customer, decided by an approver other than the requester; the Laravel table
/// "credit_limit_requests".
/// </summary>
public sealed class CreditLimitRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the limit in force when the request was made.</summary>
    public decimal CurrentLimit { get; set; }

    /// <summary>Gets or sets the limit asked.</summary>
    public decimal RequestedLimit { get; set; }

    /// <summary>Gets or sets the automatic proposal of the latest score, when the customer was scored.</summary>
    public decimal? ProposedLimit { get; set; }

    /// <summary>Gets or sets the limit granted.</summary>
    public decimal? ApprovedLimit { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the status, one of <see cref="CreditLimitRequestStatuses"/>.</summary>
    public string Status { get; set; } = CreditLimitRequestStatuses.Pending;

    /// <summary>Gets or sets the score the proposal comes from.</summary>
    public Guid? ScoreId { get; set; }

    /// <summary>Gets or sets the reason of the request.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the user who asked.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the user who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when the request was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the note of the decision.</summary>
    public string? DecisionNote { get; set; }

    /// <summary>Gets or sets the last day the limit is valid.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
