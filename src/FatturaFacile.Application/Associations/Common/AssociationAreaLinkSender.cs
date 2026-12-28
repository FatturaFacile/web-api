// <copyright file="AssociationAreaLinkSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Sends a new member-area link to a member, or to the primary guardian of a minor.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="guardianships">The guardianships.</param>
/// <param name="tokens">The access tokens.</param>
/// <param name="portalTokens">The portal token service.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="options">The association options.</param>
/// <param name="timeProvider">The time provider.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AssociationAreaLinkSender(
    IRepository<Contact> contacts,
    IRepository<AssociationGuardianship> guardianships,
    IRepository<PortalAccessToken> tokens,
    PortalTokenService portalTokens,
    IRepository<Tenant> tenants,
    IPortalMailer mailer,
    IOptions<AssociationOptions> options,
    TimeProvider timeProvider)
{
    /// <summary>Issues a link, revoking the previous ones; nothing is sent to a person without an email.</summary>
    /// <param name="member">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(AssociationMember member, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        return SendCoreAsync(member, cancellationToken);
    }

    private async Task SendCoreAsync(AssociationMember member, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var contactId = member.ContactId;
        if (member.IsMinor(today))
        {
            var links = await guardianships.ListAsync(g => g.MinorMemberId == member.Id, cancellationToken).ConfigureAwait(false);
            var primary = links.Where(g => g.IsActiveOn(today)).OrderByDescending(g => g.IsPrimary).FirstOrDefault();
            if (primary is null)
            {
                return;
            }

            contactId = primary.GuardianContactId;
        }

        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        if (contact is null || string.IsNullOrWhiteSpace(contact.Email))
        {
            return;
        }

        var previous = await tokens.ListAsync(
            t => t.ContactId == contact.Id && t.TokenType == AssociationAreaTokenService.TokenType && t.RevokedAt == null,
            cancellationToken).ConfigureAwait(false);
        foreach (var row in previous)
        {
            var tracked = await tokens.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            tracked?.Revoke(now);
        }

        var days = options.Value.AreaTokenDays;
        var (plaintext, _) = await portalTokens.CreateTokenAsync(
            contact,
            AssociationAreaTokenService.TokenType,
            now.AddDays(days),
            cancellationToken: cancellationToken).ConfigureAwait(false);
        var company = contact.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        await mailer.SendMagicLinkAsync(
            new PortalMagicLinkMail(
                contact.Email,
                contact.DisplayName,
                $"{options.Value.AreaUrl.TrimEnd('/')}?token={plaintext}",
                days * 24 * 60,
                company?.Name ?? string.Empty),
            cancellationToken).ConfigureAwait(false);
    }
}
