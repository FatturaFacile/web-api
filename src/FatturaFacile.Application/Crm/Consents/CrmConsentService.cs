// <copyright file="CrmConsentService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Consents;

/// <summary>
/// The consent register of contacts and leads. The records are entries of the tamper-evident privacy ledger, so campaigns
/// of every module honour them; the CRM adds the source, the evidence and who recorded it.
/// </summary>
/// <param name="entries">The ledger.</param>
/// <param name="details">The CRM details of the entries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="hasher">The identifier hasher.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CrmConsentService(
    IRepository<ConsentLedgerEntry> entries,
    IRepository<CrmConsentRecord> details,
    IQueryExecutor executor,
    IConsentIdentifierHasher hasher,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string PolicyVersion = "crm";

    /// <summary>Reads the state in force out of a history.</summary>
    /// <param name="history">The history, newest first.</param>
    /// <returns>The latest record per channel and purpose.</returns>
    public static IReadOnlyList<CrmConsentStateDto> Effective(IReadOnlyList<CrmConsentDto> history)
    {
        ArgumentNullException.ThrowIfNull(history);
        var latest = history
            .DistinctBy(c => (c.Channel, c.Purpose))
            .Select(c => new CrmConsentStateDto(c.Channel, c.Purpose, c.Status, c.CapturedAt, c.Source));
        return [.. latest];
    }

    /// <summary>Appends a consent of one contact or lead.</summary>
    /// <param name="consent">The consent; the identifier and the creation time are ignored.</param>
    /// <param name="identifier">The address or identifier of the person.</param>
    /// <param name="ipAddress">The address the request came from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored consent.</returns>
    public Task<CrmConsentDto> RecordAsync(CrmConsentDto consent, string? identifier, string? ipAddress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(consent);
        return RecordCoreAsync(consent, identifier, ipAddress, cancellationToken);
    }

    private async Task<CrmConsentDto> RecordCoreAsync(CrmConsentDto consent, string? identifier, string? ipAddress, CancellationToken cancellationToken)
    {
        var latest = await executor.ToListAsync(entries.Query().OrderByDescending(e => e.Sequence).Take(1), cancellationToken).ConfigureAwait(false);
        var last = latest.FirstOrDefault();
        var subject = (consent.ContactId ?? consent.LeadId ?? Guid.Empty).ToString();
        var entry = new ConsentLedgerEntry(
            (last?.Sequence ?? 0) + 1,
            consent.ContactId is null ? DsarSubjectTypes.Lead : DsarSubjectTypes.CustomerContact,
            subject,
            hasher.Hash(references.TenantId, string.IsNullOrWhiteSpace(identifier) ? subject : identifier),
            CrmConsentValues.Code(consent.Channel, consent.Purpose),
            string.Equals(consent.Status, CrmConsentValues.Granted, StringComparison.Ordinal),
            PolicyVersion,
            consent.CapturedAt == default ? clock.UtcNow : consent.CapturedAt,
            ipAddress,
            userAgent: null,
            Proof(consent.Source),
            last?.EntryHash ?? ConsentLedgerEntry.GenesisHash);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        var detail = new CrmConsentRecord { LedgerEntryId = entry.Id, Source = consent.Source, Evidence = consent.Evidence, RecordedByUserId = references.ActorId };
        await details.AddAsync(detail, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(entry, detail, consent.ContactId, consent.LeadId, consent.Channel, consent.Purpose);
    }

    /// <summary>Gets every consent of a contact or lead, newest first.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="leadId">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The history.</returns>
    public async Task<IReadOnlyList<CrmConsentDto>> HistoryAsync(Guid? contactId, Guid? leadId, CancellationToken cancellationToken)
    {
        var subject = (contactId ?? leadId ?? Guid.Empty).ToString();
        var rows = await entries.ListAsync(e => e.SubjectEntityId == subject, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(e => e.Id).ToList();
        var known = (await details.ListAsync(d => ids.Contains(d.LedgerEntryId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(d => d.LedgerEntryId);
        var history = new List<CrmConsentDto>(rows.Count);
        foreach (var entry in rows.OrderByDescending(e => e.Sequence))
        {
            foreach (var channel in CrmConsentValues.Channels)
            {
                var purpose = CrmConsentValues.Purposes.FirstOrDefault(p => string.Equals(CrmConsentValues.Code(channel, p), entry.PurposeCode, StringComparison.Ordinal));
                if (purpose is not null)
                {
                    history.Add(Present(entry, known.GetValueOrDefault(entry.Id), contactId, contactId is null ? leadId : null, channel, purpose));
                }
            }
        }

        return history;
    }

    /// <summary>Gets the contacts and leads whose latest consent for a channel and purpose is an opt-in.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="purpose">The purpose.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers.</returns>
    public async Task<IReadOnlySet<Guid>> GrantedAsync(string channel, string purpose, CancellationToken cancellationToken)
    {
        var code = CrmConsentValues.Code(channel, purpose);
        var rows = await entries.ListAsync(e => e.PurposeCode == code && e.SubjectEntityId != null, cancellationToken).ConfigureAwait(false);
        var latest = new Dictionary<Guid, bool>();
        foreach (var entry in rows.OrderBy(e => e.Sequence))
        {
            if (Guid.TryParse(entry.SubjectEntityId, out var id))
            {
                latest[id] = entry.ConsentGranted;
            }
        }

        return latest.Where(p => p.Value).Select(p => p.Key).ToHashSet();
    }

    /// <summary>
    /// Carries the choices of a lead or of a merged contact over to the person that remains. The remaining record keeps its
    /// own state, except that a later withdrawal always wins: an opt-out is never lost.
    /// </summary>
    /// <param name="fromContactId">The contact given up.</param>
    /// <param name="fromLeadId">The lead given up.</param>
    /// <param name="toContactId">The contact that remains.</param>
    /// <param name="toLeadId">The lead that remains.</param>
    /// <param name="source">The source of the new records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task CarryOverAsync(Guid? fromContactId, Guid? fromLeadId, Guid? toContactId, Guid? toLeadId, string source, CancellationToken cancellationToken)
    {
        var given = Effective(await HistoryAsync(fromContactId, fromLeadId, cancellationToken).ConfigureAwait(false));
        if (given.Count == 0)
        {
            return;
        }

        var kept = Effective(await HistoryAsync(toContactId, toLeadId, cancellationToken).ConfigureAwait(false));
        var evidence = $"Carried over from {(fromContactId is null ? "lead" : "contact")} {fromContactId ?? fromLeadId}";
        foreach (var state in given)
        {
            var own = kept.FirstOrDefault(k => string.Equals(k.Channel, state.Channel, StringComparison.Ordinal) && string.Equals(k.Purpose, state.Purpose, StringComparison.Ordinal));
            var laterRefusal = own is not null && string.Equals(state.Status, CrmConsentValues.Withdrawn, StringComparison.Ordinal) && state.CapturedAt > own.CapturedAt;
            if (own is null || laterRefusal)
            {
                var copy = new CrmConsentDto(Guid.Empty, toContactId, toLeadId, state.Channel, state.Purpose, state.Status, source, state.CapturedAt, evidence, RecordedByUserId: null, CreatedAt: null);
                _ = await RecordAsync(copy, identifier: null, ipAddress: null, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static string Proof(string source) => source switch
    {
        "web_form" or "unsubscribe_link" or "lead_conversion" => ConsentProofChannels.WebForm,
        "in_person" => ConsentProofChannels.SignedPaper,
        _ => ConsentProofChannels.ApiWebhook,
    };

    private static CrmConsentDto Present(ConsentLedgerEntry entry, CrmConsentRecord? detail, Guid? contactId, Guid? leadId, string channel, string purpose) =>
        new(
            entry.Id,
            contactId,
            leadId,
            channel,
            purpose,
            entry.ConsentGranted ? CrmConsentValues.Granted : CrmConsentValues.Withdrawn,
            detail?.Source ?? (string.Equals(entry.ProofChannel, ConsentProofChannels.WebForm, StringComparison.Ordinal) ? "web_form" : "api"),
            entry.CapturedAt,
            detail?.Evidence,
            detail?.RecordedByUserId,
            entry.CreatedAt);
}
