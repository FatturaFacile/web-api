// <copyright file="IssueChildcareFamilyAccessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="IssueChildcareFamilyAccessCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tokens">The access tokens.</param>
/// <param name="portalTokens">The portal token service.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="options">The module options.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class IssueChildcareFamilyAccessCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareReferencePerson> persons,
    IRepository<Contact> contacts,
    IRepository<PortalAccessToken> tokens,
    PortalTokenService portalTokens,
    IPortalMailer mailer,
    IRepository<Tenant> tenants,
    IOptions<ChildcareOptions> options,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<IssueChildcareFamilyAccessCommand>
{
    private const string TokenType = "childcare_family";

    /// <inheritdoc/>
    public Task Handle(IssueChildcareFamilyAccessCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(IssueChildcareFamilyAccessCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var person = await persons.GetByIdAsync(request.ReferencePersonId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        if (!person.IsGuardian || person.PortalContactId is not { } contactId)
        {
            throw ChildcareErrors.RuleViolation("childcare.portal_not_guardian", "Only a guardian with a portal contact gets access to the family portal.");
        }

        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        if (string.IsNullOrWhiteSpace(contact.Email))
        {
            throw ChildcareErrors.RuleViolation("childcare.portal_no_email", "The portal contact has no email address.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var previous = await tokens.ListAsync(t => t.ContactId == contact.Id && t.TokenType == TokenType && t.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var row in previous)
        {
            var tracked = await tokens.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            tracked?.Revoke(now);
        }

        var days = options.Value.FamilyTokenDays;
        var (plaintext, _) = await portalTokens.CreateTokenAsync(contact, TokenType, now.AddDays(days), cancellationToken: cancellationToken).ConfigureAwait(false);
        var company = contact.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await mailer.SendMagicLinkAsync(
            new PortalMagicLinkMail(
                contact.Email,
                contact.DisplayName,
                $"{options.Value.FamilyPortalUrl.TrimEnd('/')}?token={plaintext}",
                days * 24 * 60,
                company?.Name ?? string.Empty),
            cancellationToken).ConfigureAwait(false);
    }
}
