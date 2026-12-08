// <copyright file="RfqPortalAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Opens the anonymous supplier portal with a personal token (Laravel "ValidateRfqInvitationToken"): an unknown token is a
/// 401, a cancelled RFQ or an expired link is a 410. Only the invitation is read across tenants, by the hash of the token; the
/// request then switches to the tenant of the invitation, so the repositories only see that tenant's records.
/// </summary>
/// <param name="invitations">The cross-tenant invitation reader.</param>
/// <param name="rfqs">The RFQ repository.</param>
/// <param name="tenantRecords">The tenant repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
public sealed class RfqPortalAccess(
    ICrossTenantReader<RfqInvitation> invitations,
    IRepository<Rfq> rfqs,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The code of the answer to a missing or unknown token.
    /// </summary>
    public const string InvalidTokenCode = "rfq_invitation_token_invalid";

    /// <summary>
    /// The code of the answer to a cancelled RFQ.
    /// </summary>
    public const string CancelledCode = "rfq_cancelled";

    /// <summary>
    /// The code of the answer to an expired link.
    /// </summary>
    public const string ExpiredCode = "rfq_invitation_expired";

    /// <summary>
    /// Opens the portal.
    /// </summary>
    /// <param name="token">The plaintext token of the route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation, its RFQ and tenant (the request now runs in that tenant).</returns>
    /// <exception cref="UnauthenticatedException">The token is missing or unknown, or its tenant is gone (401).</exception>
    /// <exception cref="GoneException">The RFQ is cancelled or the link expired (410).</exception>
    public Task<RfqPortalSession> OpenAsync(string? token, CancellationToken cancellationToken) => OpenCoreAsync(token, cancellationToken);

    private async Task<RfqPortalSession> OpenCoreAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthenticatedException(InvalidTokenCode, "RFQ invitation token is missing or invalid.");
        }

        var hash = RfqTokens.Hash(token);
        var invitation = (await invitations.ListAsync(i => i.AccessTokenHash == hash, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw new UnauthenticatedException(InvalidTokenCode, "RFQ invitation token is invalid.");
        var tenantId = invitation.TenantId
            ?? throw new UnauthenticatedException(InvalidTokenCode, "Tenant associated with this invitation could not be resolved.");

        // From here on the tenant filter of the repositories confines every read, the RFQ included, to the inviting tenant.
        tenants.SetTenant(tenantId);
        var rfq = await rfqs.GetByIdAsync(invitation.RfqId, cancellationToken).ConfigureAwait(false);

        if (rfq is null || StatusMatch.Is(rfq.Status, RfqStatuses.Cancelled))
        {
            throw new GoneException(CancelledCode, "This Request for Quotation has been cancelled or is no longer available.");
        }

        if (invitation.TokenExpiresAt is not { } expiresAt || clock.UtcNow > expiresAt)
        {
            throw new GoneException(ExpiredCode, "This RFQ invitation link has expired.");
        }

        var tenant = await tenantRecords.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new UnauthenticatedException(InvalidTokenCode, "Tenant associated with this invitation could not be resolved.");

        return new RfqPortalSession(invitation, rfq, tenant);
    }
}
