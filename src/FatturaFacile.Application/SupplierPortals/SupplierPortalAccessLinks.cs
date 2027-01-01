// <copyright file="SupplierPortalAccessLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Creates single-use access links and mails them; the caller saves the link.</summary>
/// <param name="links">The links.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="companies">The tenants.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="frontend">The address of the web application.</param>
/// <param name="clock">The clock.</param>
public sealed class SupplierPortalAccessLinks(
    IRepository<SupplierMagicLink> links,
    IRepository<Contact> contacts,
    IRepository<Tenant> companies,
    IPortalMailer mailer,
    IOptions<ReportLinkOptions> frontend,
    TimeProvider clock)
{
    /// <summary>The link lifetime in hours.</summary>
    public const int LifetimeHours = 72;

    /// <summary>Issues a link.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="purpose">The purpose.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="email">The recipient; the contact address of the supplier when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    public Task<SupplierMagicLink> IssueAsync(Supplier supplier, string purpose, Guid? subjectId, string? email, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return IssueCoreAsync(supplier, purpose, subjectId, email, cancellationToken);
    }

    private async Task<SupplierMagicLink> IssueCoreAsync(Supplier supplier, string purpose, Guid? subjectId, string? email, CancellationToken cancellationToken)
    {
        var recipient = email;
        if (string.IsNullOrWhiteSpace(recipient) && supplier.ContactId is { } contactId)
        {
            recipient = (await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false))?.Email;
        }

        if (string.IsNullOrWhiteSpace(recipient))
        {
            throw SupplierPortalErrors.Invalid("recipient_required", nameof(email), "No address is on file.");
        }

        var plaintext = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));
        var link = new SupplierMagicLink
        {
            SupplierId = supplier.Id,
            Purpose = purpose,
            SubjectId = subjectId,
            SentTo = recipient.Trim(),
            TokenHash = PortalTokenService.HashToken(plaintext),
            ExpiresAt = clock.GetUtcNow().UtcDateTime.AddHours(LifetimeHours),
        };
        link.AssignTenant(supplier.TenantId);
        await links.AddAsync(link, cancellationToken).ConfigureAwait(false);

        var tenant = supplier.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;

        // The mailed address opens the web application, which redeems the token with a POST: following the link alone changes nothing.
        var url = $"{frontend.Value.FrontendUrl.TrimEnd('/')}/supplier-portal/access?token={plaintext}";
        await mailer.SendMagicLinkAsync(new PortalMagicLinkMail(link.SentTo, supplier.CompanyName, url, LifetimeHours * 60, tenant?.Name ?? string.Empty), cancellationToken).ConfigureAwait(false);
        return link;
    }
}
