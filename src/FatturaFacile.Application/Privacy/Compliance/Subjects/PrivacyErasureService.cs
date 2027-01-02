// <copyright file="PrivacyErasureService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Erases the personal data of a contact (Laravel "GlobalPrivacyComplianceService::executeErasureOrRestriction", GDPR art. 17,
/// nLPD art. 32). The contact details are wiped; the names and the address are anonymised only when no accounting record
/// of the last ten years keeps the contact on a legal hold (CO art. 958f); the commercial records are never deleted, only
/// reported. The audit ledger pseudonyms, employees, leads and users are not part of this API yet.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="addresses">The address repository.</param>
/// <param name="persons">The contact person repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="linked">The counter of the linked records.</param>
/// <param name="surveys">The satisfaction answers.</param>
public sealed class PrivacyErasureService(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<ContactPerson> persons,
    IRepository<Invoice> invoices,
    ContactLinkedRecordCounter linked,
    SurveyPrivacyEraser surveys)
{
    /// <summary>
    /// The years of the statutory retention of the accounting records.
    /// </summary>
    public const int FiscalRecordYears = 10;

    /// <summary>
    /// Erases the contact; the caller saves the changes.
    /// </summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The legal holds and the summary of the erasure.</returns>
    /// <exception cref="EntityNotFoundException">The contact does not exist.</exception>
    public async Task<PrivacyErasureOutcome> ExecuteAsync(Guid contactId, DateTime now, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(PrivacySubjectTypes.Contact, contactId);

        var since = DateOnly.FromDateTime(now.AddYears(-FiscalRecordYears));
        var recentInvoices = await invoices.CountAsync(i => i.ContactId == contactId && i.Date >= since, cancellationToken).ConfigureAwait(false);
        List<Dictionary<string, object?>> holds = [];
        if (recentInvoices > 0)
        {
            holds.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["statute"] = "Swiss CO Art. 958f",
                ["retention_years"] = FiscalRecordYears,
                ["reason"] = $"Contact has {recentInvoices.ToString(System.Globalization.CultureInfo.InvariantCulture)} accounting/invoice record(s) within the mandatory 10-year statutory retention window.",
            });
        }

        var held = holds.Count > 0;
        WipeContact(contact, held);
        contacts.Update(contact);
        List<string> erased = ["email", "phone", "pec", "iban", "qr_iban"];
        if (!held)
        {
            erased.AddRange(["first_name", "last_name", "company_name"]);
        }

        List<Dictionary<string, object?>> anonymised = [];
        List<Dictionary<string, object?>> retained = [];
        await AnonymiseAddressesAsync(contactId, held, anonymised, retained, cancellationToken).ConfigureAwait(false);
        await AnonymisePersonsAsync(contactId, anonymised, cancellationToken).ConfigureAwait(false);
        var answers = await surveys.AnonymiseAsync(contactId, cancellationToken).ConfigureAwait(false);
        if (answers > 0)
        {
            anonymised.Add(new Dictionary<string, object?>(StringComparer.Ordinal) { ["table"] = "survey_responses", ["rows"] = answers });
        }

        foreach (var record in PersonalDataRegistry.LinkedRecords.Where(r => r.SubjectTypes.Contains(PrivacySubjectTypes.Contact, StringComparer.Ordinal)))
        {
            var rows = await linked.CountAsync(record.Table, contactId, cancellationToken).ConfigureAwait(false);
            if (rows > 0)
            {
                retained.Add(RetainedRecord(record.Table, record.Table, PersonalDataRetentionCodes.ToCode(record.Retention), rows, record.Note));
            }
        }

        var summary = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["erased_fields"] = erased,
            ["processing_restricted"] = true,
            ["full_anonymization"] = !held,
            ["executed_at"] = now.ToString("O", System.Globalization.CultureInfo.InvariantCulture),
            ["anonymised_records"] = anonymised,
            ["retained_records"] = retained,
        };
        return new PrivacyErasureOutcome(PrivacyJson.ToElement(holds), PrivacyJson.ToElement(summary));
    }

    private static Dictionary<string, object?> RetainedRecord(string table, string label, string retention, int rows, string reason) =>
        new(StringComparer.Ordinal) { ["table"] = table, ["label"] = label, ["retention"] = retention, ["rows"] = rows, ["reason"] = reason };

    private static void WipeContact(Contact contact, bool held)
    {
        contact.SetChannels(PersonalDataAnonymizer.PseudonymEmail(contact.Id), phone: null);
        contact.SetInvoicing(contact.SdiCode, pec: null, contact.DefaultIncoterm);
        contact.SetBanking(iban: null, qrIban: null);
        if (!held)
        {
            contact.SetLegalProfile(contact.LegalType, PersonalDataAnonymizer.RedactedContact, PersonalDataAnonymizer.Redacted, PersonalDataAnonymizer.Redacted);
        }
    }

    private async Task AnonymiseAddressesAsync(Guid contactId, bool held, List<Dictionary<string, object?>> anonymised, List<Dictionary<string, object?>> retained, CancellationToken cancellationToken)
    {
        var rows = await addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        if (held)
        {
            if (rows.Count > 0)
            {
                retained.Add(RetainedRecord(PersonalDataRegistry.ContactAddresses, "Addresses of contacts", PersonalDataRetentionCodes.ToCode(PersonalDataRetention.FiscalRecord), rows.Count, "Addresses kept while the contact is on accounting hold (CO art. 958f), to be confirmed."));
            }

            return;
        }

        var changed = 0;
        foreach (var address in rows.Where(a => !string.Equals(a.Street, PersonalDataAnonymizer.Redacted, StringComparison.Ordinal)))
        {
            PersonalDataAnonymizer.Anonymise(address);
            addresses.Update(address);
            changed++;
        }

        if (changed > 0)
        {
            anonymised.Add(new Dictionary<string, object?>(StringComparer.Ordinal) { ["table"] = PersonalDataRegistry.ContactAddresses, ["rows"] = changed });
        }
    }

    private async Task AnonymisePersonsAsync(Guid contactId, List<Dictionary<string, object?>> anonymised, CancellationToken cancellationToken)
    {
        var rows = await persons.ListAsync(p => p.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        var changed = 0;
        foreach (var person in rows.Where(p => !PersonalDataAnonymizer.IsAnonymised(p)))
        {
            PersonalDataAnonymizer.Anonymise(person);
            persons.Update(person);
            changed++;
        }

        if (changed > 0)
        {
            anonymised.Add(new Dictionary<string, object?>(StringComparer.Ordinal) { ["table"] = PersonalDataRegistry.ContactPersons, ["rows"] = changed });
        }
    }
}
