// <copyright file="ContactPreferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>
/// The channel opt-outs of contacts combined with their consent in the privacy consent ledger. Sending needs a granted
/// consent and no opt-out. The ledger is read, never copied: the purpose code is "MARKETING_EMAIL", "MARKETING_SMS",
/// "NEWSLETTER_EMAIL" or "NEWSLETTER_SMS"; WhatsApp and Telegram follow the SMS consent. An operational notice (purpose
/// "service") is not advertising: it needs no consent but honours the opt-outs.
/// </summary>
/// <param name="preferences">The opt-outs.</param>
/// <param name="ledger">The consent ledger.</param>
public sealed class ContactPreferences(IRepository<ContactChannelPreference> preferences, IRepository<ConsentLedgerEntry> ledger)
{
    private const string Granted = "granted";

    private const string Withdrawn = "withdrawn";

    /// <summary>Gets the purpose code of the ledger for a purpose and channel.</summary>
    /// <param name="purpose">The campaign purpose.</param>
    /// <param name="channel">The channel.</param>
    /// <returns>The code.</returns>
    public static string PurposeCode(string purpose, string channel)
    {
        ArgumentNullException.ThrowIfNull(purpose);
        return purpose.ToUpperInvariant() + (string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal) ? "_EMAIL" : "_SMS");
    }

    /// <summary>Tells why contacts must not receive a message.</summary>
    /// <param name="contactIds">The contacts.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="purpose">The purpose.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason of each blocked contact; a contact that may be written to is absent.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> BlockReasonsAsync(
        IReadOnlyCollection<Guid> contactIds, string channel, string purpose, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contactIds);
        return BlockReasonsCoreAsync(contactIds, channel, purpose, cancellationToken);
    }

    /// <summary>Gets the contacts whose latest consent for a purpose and channel is a grant.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="purpose">The purpose.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts.</returns>
    public async Task<IReadOnlySet<Guid>> GrantedAsync(string channel, string purpose, CancellationToken cancellationToken)
    {
        var consents = await ConsentsAsync(PurposeCode(purpose, channel), cancellationToken).ConfigureAwait(false);
        return consents.Where(c => c.Value).Select(c => c.Key).ToHashSet();
    }

    /// <summary>Lists every channel of a contact.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per channel.</returns>
    public async Task<IReadOnlyList<ContactPreferenceDto>> OverviewAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var stored = await preferences.ListAsync(p => p.ContactId == contactId && p.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var rows = new List<ContactPreferenceDto>(CommunicationChannelCodes.All.Count);
        foreach (var channel in CommunicationChannelCodes.All)
        {
            var preference = stored.FirstOrDefault(p => string.Equals(p.Channel, channel, StringComparison.Ordinal));
            var consents = await ConsentsAsync(PurposeCode(CampaignPurposes.Marketing, channel), cancellationToken).ConfigureAwait(false);
            var consent = Status(consents, contactId);
            var optedOut = preference?.IsOptedOut ?? false;
            rows.Add(new ContactPreferenceDto
            {
                Channel = channel,
                IsOptedOut = optedOut,
                Reason = preference?.Reason,
                ChangedAt = preference?.ChangedAt,
                MarketingConsent = consent,
                CanReceiveMarketing = !optedOut && string.Equals(consent, Granted, StringComparison.Ordinal),
            });
        }

        return rows;
    }

    private static string? Status(IReadOnlyDictionary<Guid, bool> consents, Guid contactId) =>
        consents.TryGetValue(contactId, out var granted) ? Word(granted) : null;

    private static string Word(bool granted) => granted ? Granted : Withdrawn;

    private static bool IsPerson(string subjectType) =>
        string.Equals(subjectType, DsarSubjectTypes.CustomerContact, StringComparison.Ordinal)
        || string.Equals(subjectType, DsarSubjectTypes.SupplierContact, StringComparison.Ordinal)
        || string.Equals(subjectType, DsarSubjectTypes.Lead, StringComparison.Ordinal);

    private async Task<IReadOnlyDictionary<Guid, string>> BlockReasonsCoreAsync(
        IReadOnlyCollection<Guid> contactIds, string channel, string purpose, CancellationToken cancellationToken)
    {
        var optedOut = (await preferences.ListAsync(p => p.Channel == channel && p.IsOptedOut && p.DeletedAt == null, cancellationToken).ConfigureAwait(false))
            .Select(p => p.ContactId)
            .ToHashSet();
        if (string.Equals(purpose, CampaignPurposes.Service, StringComparison.Ordinal))
        {
            return contactIds.Where(optedOut.Contains).Distinct().ToDictionary(id => id, _ => SuppressionReasons.OptedOut);
        }

        var consents = await ConsentsAsync(PurposeCode(purpose, channel), cancellationToken).ConfigureAwait(false);
        var reasons = new Dictionary<Guid, string>();
        foreach (var id in contactIds)
        {
            if (optedOut.Contains(id))
            {
                reasons[id] = SuppressionReasons.OptedOut;
            }
            else if (!consents.TryGetValue(id, out var granted))
            {
                reasons[id] = SuppressionReasons.NoConsent;
            }
            else if (!granted)
            {
                reasons[id] = SuppressionReasons.ConsentWithdrawn;
            }
        }

        return reasons;
    }

    /// <summary>Gets the latest consent of each contact: the entry with the highest sequence decides.</summary>
    /// <param name="purposeCode">The purpose code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether each contact granted.</returns>
    private async Task<IReadOnlyDictionary<Guid, bool>> ConsentsAsync(string purposeCode, CancellationToken cancellationToken)
    {
        var entries = await ledger.ListAsync(e => e.PurposeCode == purposeCode && e.SubjectEntityId != null, cancellationToken).ConfigureAwait(false);
        var latest = new Dictionary<Guid, bool>();
        foreach (var entry in entries.OrderBy(e => e.Sequence))
        {
            if (IsPerson(entry.SubjectType) && Guid.TryParse(entry.SubjectEntityId, out var id))
            {
                latest[id] = entry.ConsentGranted;
            }
        }

        return latest;
    }
}
