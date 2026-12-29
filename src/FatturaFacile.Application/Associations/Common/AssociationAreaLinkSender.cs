// <copyright file="AssociationAreaLinkSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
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
/// <param name="members">The members.</param>
/// <param name="protector">The field protection.</param>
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
    IRepository<AssociationMember> members,
    ISecretProtector protector,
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

    /// <summary>Sends a contact, member or guardian, its personal link, revoking the previous ones.</summary>
    /// <param name="contact">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The contact cannot use the member area.</exception>
    public Task SendToContactAsync(Contact contact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return SendToContactCoreAsync(contact, cancellationToken);
    }

    /// <summary>Revokes the live links of a contact. The caller saves.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RevokeAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var previous = await tokens.ListAsync(
            t => t.ContactId == contactId && t.TokenType == AssociationAreaTokenService.TokenType && t.RevokedAt == null,
            cancellationToken).ConfigureAwait(false);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var row in previous)
        {
            var tracked = await tokens.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            tracked?.Revoke(now);
        }
    }

    private async Task SendToContactCoreAsync(Contact contact, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var found = await members.ListAsync(m => m.ContactId == contact.Id, cancellationToken).ConfigureAwait(false);
        var links = await guardianships.ListAsync(g => g.GuardianContactId == contact.Id, cancellationToken).ConfigureAwait(false);
        var guardian = links.Any(g => g.IsActiveOn(today));
        if (found.Count == 0 && !guardian)
        {
            throw AssociationErrors.RuleViolation("associations.area_not_a_person", $"This {nameof(contact)} is neither a member nor a guardian.");
        }

        if (found.Count > 0 && found[0].IsMinor(protector, today) && !guardian)
        {
            throw AssociationErrors.RuleViolation("associations.area_minor", "A minor uses the member area through a guardian.");
        }

        if (string.IsNullOrWhiteSpace(contact.Email))
        {
            throw AssociationErrors.RuleViolation("associations.area_no_email", $"The {nameof(contact)} has no email address.");
        }

        await IssueAsync(contact, cancellationToken).ConfigureAwait(false);
    }

    private async Task SendCoreAsync(AssociationMember member, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var contactId = member.ContactId;
        if (member.IsMinor(protector, today))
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

        await IssueAsync(contact, cancellationToken).ConfigureAwait(false);
    }

    private async Task IssueAsync(Contact contact, CancellationToken cancellationToken)
    {
        await RevokeAsync(contact.Id, cancellationToken).ConfigureAwait(false);

        var now = timeProvider.GetUtcNow().UtcDateTime;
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
                contact.Email!,
                contact.DisplayName,
                $"{options.Value.AreaUrl.TrimEnd('/')}?token={plaintext}",
                days * 24 * 60,
                company?.Name ?? string.Empty),
            cancellationToken).ConfigureAwait(false);
    }
}
