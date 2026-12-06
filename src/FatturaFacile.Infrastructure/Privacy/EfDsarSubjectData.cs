// <copyright file="EfDsarSubjectData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.Privacy;

/// <summary>
/// The personal data of the customer and supplier contacts for the privacy requests. The invoices of a contact are protected
/// for ten years (the fiscal archive: Art. 958f CO, Art. 2220 c.c.); the contact keeps its name and fiscal identity while
/// they are, and only loses its channels and bank details. The employees, candidates and leads of other modules are not
/// ported, so those subject kinds have no records here.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="clock">The clock.</param>
public sealed class EfDsarSubjectData(IRepository<Contact> contacts, IRepository<Invoice> invoices, IDateTimeProvider clock) : IDsarSubjectData
{
    /// <summary>
    /// The years the fiscal records are kept.
    /// </summary>
    public const int FiscalRecordYears = 10;

    private const string InvoicesTable = "invoices";
    private const string ContactsTable = "contacts";
    private const string FiscalModule = "MOD_026_INVOICES";

    /// <inheritdoc/>
    public async Task<FiscalLockReport> InspectFiscalLockAsync(string subjectType, string entityId, CancellationToken cancellationToken)
    {
        if (ContactIdOf(subjectType, entityId) is not { } contactId)
        {
            return FiscalLockReport.None;
        }

        var cutoff = new DateOnly(clock.UtcNow.Year - FiscalRecordYears, 1, 1);
        var rows = await invoices.ListAsync(i => i.ContactId == contactId && i.Date >= cutoff, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0
            ? FiscalLockReport.None
            : new FiscalLockReport([new FiscalLockRecord(InvoicesTable, FiscalModule, rows.Count, new DateOnly(rows.Max(i => i.Date).Year + FiscalRecordYears, 12, 31))]);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ErasedTable>> PreviewErasureAsync(string subjectType, string entityId, bool fiscalLocked, CancellationToken cancellationToken) =>
        await FindContactAsync(subjectType, entityId, cancellationToken).ConfigureAwait(false) is null ? [] : [new ErasedTable(ContactsTable, 1)];

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ErasedTable>> EraseAsync(string subjectType, string entityId, bool fiscalLocked, CancellationToken cancellationToken)
    {
        var contact = await FindContactAsync(subjectType, entityId, cancellationToken).ConfigureAwait(false);
        if (contact is null)
        {
            return [];
        }

        contact.SetChannels(email: null, phone: null);
        contact.SetBanking(iban: null, qrIban: null);
        if (!fiscalLocked)
        {
            contact.SetLegalProfile(contact.LegalType, "Anonymized contact", firstName: null, lastName: null);
            contact.SetFiscalIdentifiers(vatNumber: null, fiscalCode: null, uidNumber: null, eoriNumber: null);
            contact.SetInvoicing(sdiCode: null, pec: null, contact.DefaultIncoterm);
        }

        contacts.Update(contact);
        return [new ErasedTable(ContactsTable, 1)];
    }

    /// <inheritdoc/>
    public async Task<DsarSubjectExport> ExportAsync(string subjectType, string? entityId, CancellationToken cancellationToken)
    {
        if (entityId is null || ContactIdOf(subjectType, entityId) is not { } contactId)
        {
            return DsarSubjectExport.Empty;
        }

        var tables = new Dictionary<string, IReadOnlyList<IReadOnlyDictionary<string, object?>>>(StringComparer.Ordinal);
        if (await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) is { } contact)
        {
            tables[ContactsTable] =
            [
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["id"] = contact.Id,
                    ["type"] = contact.Type,
                    ["country"] = contact.Country,
                    ["company_name"] = contact.CompanyName,
                    ["first_name"] = contact.FirstName,
                    ["last_name"] = contact.LastName,
                    ["email"] = contact.Email,
                    ["phone"] = contact.Phone,
                    ["vat_number"] = contact.VatNumber,
                    ["fiscal_code"] = contact.FiscalCode,
                    ["iban"] = contact.Iban,
                },
            ];
        }

        var rows = await invoices.ListAsync(i => i.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            tables[InvoicesTable] =
            [
                .. rows.OrderBy(i => i.Date).ThenBy(i => i.Id).Select(i => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["id"] = i.Id,
                    ["invoice_number"] = i.InvoiceNumber,
                    ["date"] = i.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ["total_gross"] = i.TotalGross,
                }),
            ];
        }

        return new DsarSubjectExport(tables);
    }

    private static Guid? ContactIdOf(string subjectType, string entityId) =>
        (string.Equals(subjectType, DsarSubjectTypes.CustomerContact, StringComparison.Ordinal) || string.Equals(subjectType, DsarSubjectTypes.SupplierContact, StringComparison.Ordinal)) && Guid.TryParse(entityId, out var id) ? id : null;

    private async Task<Contact?> FindContactAsync(string subjectType, string entityId, CancellationToken cancellationToken) =>
        ContactIdOf(subjectType, entityId) is { } id ? await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
}
