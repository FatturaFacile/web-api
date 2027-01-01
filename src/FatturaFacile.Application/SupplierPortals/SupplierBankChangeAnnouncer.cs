// <copyright file="SupplierBankChangeAnnouncer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Warns the supplier about a bank detail change, the classic payment fraud vector: every portal user that is not
/// suspended and the address of the supplier itself. It runs after the change is stored, so a failed delivery is logged
/// and never undoes it.
/// </summary>
/// <param name="users">The portal users.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="companies">The tenants.</param>
/// <param name="notifier">The transport.</param>
/// <param name="logger">The logger.</param>
public sealed partial class SupplierBankChangeAnnouncer(
    IRepository<SupplierPortalUser> users,
    IRepository<Contact> contacts,
    IRepository<Tenant> companies,
    ISupplierBankChangeNotifier notifier,
    ILogger<SupplierBankChangeAnnouncer> logger)
{
    /// <summary>Sends the notices of a stored change.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="change">The change.</param>
    /// <param name="kind">What happened.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every notice was handed over.</returns>
    public Task AnnounceAsync(Supplier supplier, SupplierBankChange change, SupplierBankChangeNoticeKind kind, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(change);
        return AnnounceCoreAsync(supplier, change, kind, cancellationToken);
    }

    [LoggerMessage(EventId = 2800, Level = LogLevel.Warning, Message = "The {Kind} notice of bank change {RequestId} for supplier {SupplierId} could not be delivered")]
    private static partial void NoticeFailed(ILogger logger, Exception exception, SupplierBankChangeNoticeKind kind, Guid requestId, Guid supplierId);

    private async Task AnnounceCoreAsync(Supplier supplier, SupplierBankChange change, SupplierBankChangeNoticeKind kind, CancellationToken cancellationToken)
    {
        var supplierId = supplier.Id;
        var accounts = await users.ListAsync(u => u.SupplierId == supplierId && u.Status != SupplierPortalVocabulary.UserSuspended, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(supplier.ContactId ?? supplierId, cancellationToken).ConfigureAwait(false);
        var company = supplier.TenantId is { } tenantId ? await companies.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var recipients = accounts
            .OrderBy(u => u.Email, StringComparer.Ordinal)
            .Select(u => (Address: u.Email, u.Name, u.Locale))
            .Append((Address: contact?.Email ?? string.Empty, Name: supplier.CompanyName, Locale: contact?.DocumentLanguage))
            .Where(r => !string.IsNullOrWhiteSpace(r.Address))
            .DistinctBy(r => r.Address.Trim(), StringComparer.OrdinalIgnoreCase);
        foreach (var (address, name, locale) in recipients)
        {
            var notice = new SupplierBankChangeNotice(kind, change.Id, supplierId, address.Trim(), name, company?.Name ?? string.Empty, SupplierBankChangeDesk.Mask(change.Iban), locale);
            try
            {
                await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                NoticeFailed(logger, exception, kind, change.Id, supplierId);
            }
        }
    }
}
