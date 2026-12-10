// <copyright file="TenantAccessRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// A request of a registered user to join (or open) a company, decided by a platform administrator (table
/// "tenant_access_requests").
/// </summary>
/// <remarks>
/// The request is platform-level data: it is not tenant scoped because the tenant is only known once it is decided.
/// </remarks>
public sealed class TenantAccessRequest : BaseEnterpriseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TenantAccessRequest"/> class.
    /// </summary>
    /// <param name="userId">The requester.</param>
    /// <param name="requestedCompanyName">The requested company name.</param>
    /// <param name="requestedTaxId">The requested tax identifier.</param>
    /// <param name="requestedCountry">The requested country.</param>
    public TenantAccessRequest(Guid userId, string requestedCompanyName, string requestedTaxId, string requestedCountry)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("The user is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(requestedCompanyName);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestedTaxId);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestedCountry);
        UserId = userId;
        RequestedCompanyName = requestedCompanyName.Trim();
        RequestedTaxId = requestedTaxId.Trim();
        RequestedCountry = requestedCountry.Trim().ToUpperInvariant();
        Status = TenantAccessRequestStatuses.Pending;
    }

    /// <summary>
    /// Gets the requester.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the company the requester was given access to, once approved or moved.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the requested company name.
    /// </summary>
    public string RequestedCompanyName { get; }

    /// <summary>
    /// Gets the requested tax identifier.
    /// </summary>
    public string RequestedTaxId { get; }

    /// <summary>
    /// Gets the requested country (ISO 3166-1 alpha-2).
    /// </summary>
    public string RequestedCountry { get; }

    /// <summary>
    /// Gets the status, see <see cref="TenantAccessRequestStatuses"/>.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the platform administrator who decided the request.
    /// </summary>
    public Guid? DecidedBy { get; private set; }

    /// <summary>
    /// Gets the decision instant (UTC).
    /// </summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>
    /// Gets the reason of the refusal.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the request still waits for a decision.
    /// </summary>
    public bool IsPending => string.Equals(Status, TenantAccessRequestStatuses.Pending, StringComparison.Ordinal);

    /// <summary>
    /// Approves the request: the requester gets access to the tenant.
    /// </summary>
    /// <param name="tenantId">The company the requester joins.</param>
    /// <param name="decidedBy">The platform administrator.</param>
    /// <param name="at">The decision instant (UTC).</param>
    /// <exception cref="ArgumentException">The tenant is empty.</exception>
    /// <exception cref="InvalidOperationException">The request was decided already.</exception>
    public void Approve(Guid tenantId, Guid decidedBy, DateTime at)
    {
        EnsurePending();
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("The tenant is required.", nameof(tenantId));
        }

        Status = TenantAccessRequestStatuses.Approved;
        TenantId = tenantId;
        DecidedBy = decidedBy;
        DecidedAt = at;
        RejectionReason = null;
    }

    /// <summary>
    /// Refuses the request.
    /// </summary>
    /// <param name="decidedBy">The platform administrator.</param>
    /// <param name="reason">The optional reason.</param>
    /// <param name="at">The decision instant (UTC).</param>
    /// <exception cref="InvalidOperationException">The request was decided already.</exception>
    public void Reject(Guid decidedBy, string? reason, DateTime at)
    {
        EnsurePending();
        Status = TenantAccessRequestStatuses.Rejected;
        TenantId = null;
        DecidedBy = decidedBy;
        DecidedAt = at;
        RejectionReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
    }

    private void EnsurePending()
    {
        if (!IsPending)
        {
            throw new InvalidOperationException("The access request has already been decided.");
        }
    }
}
