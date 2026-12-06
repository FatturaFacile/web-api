// <copyright file="PrivacyDossierBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Builds the portable dossier of a contact (Laravel "GlobalPrivacyComplianceService::exportSubjectDossier").
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="clock">The clock.</param>
public sealed class PrivacyDossierBuilder(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, IRepository<Invoice> invoices, IDateTimeProvider clock)
{
    /// <summary>
    /// The schema identifier of the dossier.
    /// </summary>
    public const string Schema = "urn:fatturafacile:privacy:portability:1.0";

    /// <summary>
    /// Builds the dossier of a contact.
    /// </summary>
    /// <param name="subjectType">The kind of subject: "contact", or "employee", which is not migrated yet and does not exist.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    /// <exception cref="EntityNotFoundException">The subject does not exist in the company.</exception>
    public Task<SubjectDossierDto> BuildAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subjectType);
        return BuildCoreAsync(subjectType, subjectId, cancellationToken);
    }

    private async Task<SubjectDossierDto> BuildCoreAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        if (!string.Equals(subjectType, PrivacySubjectTypes.Contact, StringComparison.Ordinal))
        {
            throw EntityNotFoundException.For(subjectType, subjectId);
        }

        var contact = await contacts.GetByIdAsync(subjectId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(subjectType, subjectId);

        var contactAddresses = await addresses.ListAsync(a => a.ContactId == subjectId, cancellationToken).ConfigureAwait(false);
        var contactInvoices = await invoices.ListAsync(i => i.ContactId == subjectId, cancellationToken).ConfigureAwait(false);
        return new SubjectDossierDto(
            Schema,
            ["GDPR Art. 15 & 20", "Swiss nLPD Art. 25 & 28"],
            clock.UtcNow,
            PrivacySubjectTypes.Contact,
            contact.Id,
            new SubjectDossierPersonalDataDto(
                contact.CompanyName,
                contact.FirstName,
                contact.LastName,
                contact.Email,
                contact.Phone,
                contact.VatNumber,
                contact.FiscalCode,
                contact.UidNumber,
                contact.Iban,
                [.. contactAddresses.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(a => new SubjectDossierAddressDto(a.Id, a.Type, a.Street, a.HouseNumber, a.PostalCode, a.City, a.StateCanton, a.Country))]),
            new SubjectDossierCommercialRecordsDto(
                [.. contactInvoices.OrderByDescending(i => i.Date).ThenByDescending(i => i.Id).Select(i => new SubjectDossierInvoiceDto(i.Id, i.InvoiceNumber, i.Date, i.DueDate, i.TotalNet, i.TotalTax, i.TotalGross, i.Currency, i.PaymentStatus))]));
    }
}
