// <copyright file="MemberErasureService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>
/// Erasure of a person of the registry. Records that a law obliges the association to keep hold back the identity for the
/// retention period; everything else is blanked and deleted. A record is kept when its retention period is not configured.
/// </summary>
/// <param name="receipts">The fee receipts.</param>
/// <param name="donors">The donors.</param>
/// <param name="donations">The donations.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="parameters">The legal parameters.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="documents">The personal documents.</param>
/// <param name="certificates">The medical certificates.</param>
/// <param name="credentials">The credentials.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="tokens">The access links.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MemberErasureService(
    IRepository<AssociationReceipt> receipts,
    IRepository<AssociationDonor> donors,
    IRepository<AssociationDonation> donations,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationLegalParameter> parameters,
    IRepository<Invoice> invoices,
    IRepository<AssociationMemberDocument> documents,
    IRepository<AssociationMedicalCertificate> certificates,
    IRepository<AssociationCredential> credentials,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<PortalAccessToken> tokens)
{
    /// <summary>The retention of the fiscal records, in years.</summary>
    public const string FiscalRetentionYears = "retention.fiscal_records_years";

    /// <summary>The retention of the members book after leaving, in years.</summary>
    public const string MembersBookRetentionYears = "retention.members_book_years_after_leaving";

    /// <summary>The last name given to an anonymized person, followed by part of the identifier.</summary>
    public const string AnonymisedName = "Anonymised";

    /// <summary>Tells which records keep the identity of a person.</summary>
    /// <param name="member">The person.</param>
    /// <param name="today">The reference date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holds still running.</returns>
    public Task<IReadOnlyList<ErasureHoldDto>> HoldsAsync(AssociationMember member, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        return HoldsCoreAsync(member, today, cancellationToken);
    }

    /// <summary>Erases what can be erased now; the caller saves and then deletes the files.</summary>
    /// <param name="member">The person, tracked.</param>
    /// <param name="now">The current time (UTC).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report and the files.</returns>
    public Task<MemberErasureResult> EraseAsync(AssociationMember member, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(member);
        return EraseCoreAsync(member, now, cancellationToken);
    }

    private static DateOnly? Latest(IEnumerable<DateOnly> dates) => dates.Cast<DateOnly?>().Max();

    private async Task<IReadOnlyList<ErasureHoldDto>> HoldsCoreAsync(AssociationMember member, DateOnly today, CancellationToken cancellationToken)
    {
        List<ErasureHoldDto> holds = [];
        var issued = await receipts.ListAsync(r => r.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        if (issued.Count > 0)
        {
            holds.Add(await HoldAsync("fee_receipts", issued.Count, Latest(issued.Select(r => r.IssuedOn)), FiscalRetentionYears, today, cancellationToken).ConfigureAwait(false));
        }

        var donorIds = (await donors.ListAsync(d => d.MemberId == member.Id, cancellationToken).ConfigureAwait(false)).Select(d => (Guid?)d.Id).ToList();
        var given = donorIds.Count == 0
            ? []
            : await donations.ListAsync(d => donorIds.Contains(d.DonorId), cancellationToken).ConfigureAwait(false);
        if (given.Count > 0)
        {
            holds.Add(await HoldAsync("donations", given.Count, Latest(given.Select(d => d.ReceivedOn)), FiscalRetentionYears, today, cancellationToken).ConfigureAwait(false));
        }

        var books = await memberships.CountAsync(m => m.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        if (books > 0)
        {
            var left = member.LeftOn ?? (string.Equals(member.Status, "active", StringComparison.Ordinal) ? today : null);
            holds.Add(await HoldAsync("members_book", books, left, MembersBookRetentionYears, today, cancellationToken).ConfigureAwait(false));
        }

        // The contact may be a customer too: its accounting records keep the identity (CO art. 958f).
        var since = today.AddYears(-PrivacyErasureService.FiscalRecordYears);
        var billed = await invoices.ListAsync(i => i.ContactId == member.ContactId && i.Date >= since, cancellationToken).ConfigureAwait(false);
        if (billed.Count > 0)
        {
            var until = new DateOnly(billed.Max(i => i.Date).Year + PrivacyErasureService.FiscalRecordYears, 12, 31);
            holds.Add(new ErasureHoldDto("sales_documents", billed.Count, "legal_retention", until));
        }

        return [.. holds.Where(h => h.Until is null || h.Until >= today)];
    }

    private async Task<ErasureHoldDto> HoldAsync(string record, int count, DateOnly? last, string code, DateOnly today, CancellationToken cancellationToken)
    {
        if (last is not { } date)
        {
            return new ErasureHoldDto(record, count, "still_in_use", Until: null);
        }

        var rows = await parameters.ListAsync(p => p.Code == code && p.Year == today.Year, cancellationToken).ConfigureAwait(false);
        var value = rows.OrderByDescending(p => p.TenantId.HasValue).FirstOrDefault()?.Value;
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var years) && years is >= 0 and <= 100
            ? new ErasureHoldDto(record, count, "legal_retention", new DateOnly(date.Year + years, 12, 31))
            : new ErasureHoldDto(record, count, "retention_period_not_configured", Until: null);
    }

    private async Task<MemberErasureResult> EraseCoreAsync(AssociationMember member, DateTime now, CancellationToken cancellationToken)
    {
        var holds = await HoldsCoreAsync(member, DateOnly.FromDateTime(now), cancellationToken).ConfigureAwait(false);
        var files = await EraseAccessoryDataAsync(member, cancellationToken).ConfigureAwait(false);
        List<string> erased = ["health_and_notes", "documents", "medical_certificates", "credentials", "phone", "area_access"];
        if (holds.Count > 0)
        {
            member.ProcessingRestrictedAt ??= now;
            return new MemberErasureResult(new ErasureReportDto("partial", erased, holds), files);
        }

        await AnonymiseAsync(member, now, cancellationToken).ConfigureAwait(false);
        erased.Add("identity");
        return new MemberErasureResult(new ErasureReportDto("full", erased, []), files);
    }

    private async Task<List<string>> EraseAccessoryDataAsync(AssociationMember member, CancellationToken cancellationToken)
    {
        member.HealthNotesProtected = null;
        member.AllergiesProtected = null;
        member.EmergencyContactProtected = null;
        member.IdentityDocumentProtected = null;
        member.InternalNotesProtected = null;
        member.CustomFieldsProtected = null;
        member.BirthPlaceProtected = null;
        member.GenderProtected = null;

        // Deletions are soft: the personal values are blanked before the row is deleted.
        List<string> files = [];
        foreach (var document in await documents.ListAsync(d => d.MemberId == member.Id, cancellationToken).ConfigureAwait(false))
        {
            files.Add(document.Path);
            (document.Title, document.OriginalName, document.Path, document.MimeType) = (AnonymisedName, AnonymisedName, string.Empty, null);
            documents.Remove(document);
        }

        foreach (var certificate in await certificates.ListAsync(c => c.MemberId == member.Id, cancellationToken).ConfigureAwait(false))
        {
            if (certificate.Path is { Length: > 0 } path)
            {
                files.Add(path);
            }

            (certificate.PhysicianProtected, certificate.NotesProtected, certificate.Disk, certificate.Path, certificate.OriginalName, certificate.MimeType) = (null, null, null, null, null, null);
            certificates.Remove(certificate);
        }

        foreach (var credential in await credentials.ListAsync(c => c.MemberId == member.Id, cancellationToken).ConfigureAwait(false))
        {
            (credential.PublicId, credential.LookupHash) = (null, null);
            credentials.Remove(credential);
        }

        var contact = await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);
        contact?.SetChannels(contact.Email, phone: null);
        foreach (var token in await tokens.ListAsync(t => t.ContactId == member.ContactId, cancellationToken).ConfigureAwait(false))
        {
            tokens.Remove(token);
        }

        return files;
    }

    private async Task AnonymiseAsync(AssociationMember member, DateTime now, CancellationToken cancellationToken)
    {
        if (await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false) is { } contact)
        {
            contact.SetLegalProfile(contact.LegalType, companyName: null, AnonymisedName, member.Id.ToString("N")[^8..]);
            contact.SetChannels(email: null, phone: null);
            contact.SetFiscalIdentifiers(vatNumber: null, fiscalCode: null, uidNumber: null, eoriNumber: null);
            contact.SetBanking(iban: null, qrIban: null);
        }

        foreach (var address in await addresses.ListAsync(a => a.ContactId == member.ContactId, cancellationToken).ConfigureAwait(false))
        {
            PersonalDataAnonymizer.Anonymise(address);
            addresses.Remove(address);
        }

        member.TaxCodeProtected = null;
        member.TaxCodeHash = null;
        member.BirthDateProtected = null;
        member.Status = "ceased";
        member.ErasedAt = now;
    }
}
