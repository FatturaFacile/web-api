// <copyright file="SubscriptionPortalGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The door of the customer portal (Laravel "PortalTokenService::resolveToken"): the secret token of the magic link is the credential, only
/// its SHA-256 is stored and looked up, and it identifies the contact and the company, which becomes the company of the request. A link that
/// is unknown, expired, revoked, used or of another area is the same 404 (Laravel answers 410 for an expired one). The activity of the portal
/// is not logged.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="tokens">The portal links of the company.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubscriptionPortalGate(
    ICrossTenantReader<PortalAccessToken> crossTenant,
    IRepository<PortalAccessToken> tokens,
    IRepository<Tenant> companies,
    ITenantProvider tenants,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>Opens a portal link and sets the company of the request.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link, which records that it was opened.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The link does not open the customer portal.</exception>
    public async Task<PortalAccessToken> OpenAsync(string? token, CancellationToken cancellationToken)
    {
        var trimmed = token?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw SubscriptionBillingErrors.PortalLinkInvalid();
        }

        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(trimmed)));
        var found = await crossTenant.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId || !found[0].OpensCustomerPortal)
        {
            throw SubscriptionBillingErrors.PortalLinkInvalid();
        }

        _ = await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw SubscriptionBillingErrors.PortalLinkInvalid();
        tenants.SetTenant(tenantId);
        var link = await tokens.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw SubscriptionBillingErrors.PortalLinkInvalid();
        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        if (!link.IsValid(now))
        {
            throw SubscriptionBillingErrors.PortalLinkInvalid();
        }

        link.Touch(now);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return link;
    }
}
