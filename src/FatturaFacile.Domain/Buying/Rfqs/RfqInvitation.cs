// <copyright file="RfqInvitation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The invitation of a supplier to an RFQ (Laravel "procurement_rfq_suppliers"): it carries the hashed portal token.
/// </summary>
public sealed class RfqInvitation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RfqInvitation"/> class.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="supplierId">The invited supplier.</param>
    public RfqInvitation(Guid rfqId, Guid supplierId)
    {
        RfqId = rfqId;
        SupplierId = supplierId;
    }

    private RfqInvitation()
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public Guid RfqId { get; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = InvitationStatuses.Pending;

    /// <summary>
    /// Gets the SHA-256 hash of the portal token (the token itself is never stored).
    /// </summary>
    public string? AccessTokenHash { get; private set; }

    /// <summary>
    /// Gets when the token expires.
    /// </summary>
    public DateTime? TokenExpiresAt { get; private set; }

    /// <summary>
    /// Gets when the invitation was sent.
    /// </summary>
    public DateTime? InvitedAt { get; private set; }

    /// <summary>
    /// Gets when the portal was first opened.
    /// </summary>
    public DateTime? FirstViewedAt { get; private set; }

    /// <summary>
    /// Gets when the bid was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets when the supplier answered.
    /// </summary>
    public DateTime? RespondedAt { get; private set; }

    /// <summary>
    /// Gets the decline reason.
    /// </summary>
    public string? DeclinedReason { get; private set; }

    /// <summary>
    /// Gets when the outcome was notified.
    /// </summary>
    public DateTime? NotifiedOutcomeAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sends the invitation with a new token.
    /// </summary>
    /// <param name="tokenHash">The token hash.</param>
    /// <param name="expiresAt">The token expiry.</param>
    /// <param name="at">The instant.</param>
    public void Send(string tokenHash, DateTime expiresAt, DateTime at)
    {
        Status = InvitationStatuses.Sent;
        AccessTokenHash = tokenHash;
        TokenExpiresAt = expiresAt;
        InvitedAt = at;
    }

    /// <summary>
    /// Moves the token expiry (deadline extension, cancellation).
    /// </summary>
    /// <param name="expiresAt">The expiry.</param>
    public void SetTokenExpiry(DateTime expiresAt) => TokenExpiresAt = expiresAt;

    /// <summary>
    /// Records the first view of the portal.
    /// </summary>
    /// <param name="at">The instant.</param>
    public void MarkViewed(DateTime at)
    {
        FirstViewedAt = at;
        if (StatusMatch.In(Status, InvitationStatuses.Pending, InvitationStatuses.Sent, InvitationStatuses.Invited))
        {
            Status = InvitationStatuses.Viewed;
        }
    }

    /// <summary>
    /// Records the decline.
    /// </summary>
    /// <param name="reason">The reason.</param>
    /// <param name="at">The instant.</param>
    public void Decline(string? reason, DateTime at)
    {
        Status = InvitationStatuses.Declined;
        DeclinedReason = reason;
        RespondedAt = at;
    }

    /// <summary>
    /// Records the final submission of a bid.
    /// </summary>
    /// <param name="at">The instant.</param>
    public void MarkBidSubmitted(DateTime at)
    {
        Status = InvitationStatuses.BidSubmitted;
        SubmittedAt = at;
        RespondedAt = at;
    }

    /// <summary>
    /// Records the outcome of the award.
    /// </summary>
    /// <param name="status">The outcome status.</param>
    /// <param name="at">The instant.</param>
    public void MarkOutcome(string status, DateTime at)
    {
        Status = status;
        NotifiedOutcomeAt = at;
    }

    /// <summary>
    /// Records that the RFQ was issued to the supplier (the legacy flow, which sends no portal link).
    /// </summary>
    /// <param name="at">The instant.</param>
    public void MarkInvited(DateTime at) => InvitedAt = at;

    /// <summary>
    /// Records that the buyer entered the quote of the supplier (the legacy flow).
    /// </summary>
    /// <param name="at">The instant.</param>
    public void MarkResponded(DateTime at)
    {
        Status = InvitationStatuses.Responded;
        RespondedAt = at;
    }
}
