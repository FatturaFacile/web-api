// <copyright file="CampaignAudience.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads the members of a segment or of a recipient list and tells whom a campaign may write to.</summary>
/// <param name="segments">The segments.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="preferences">The preference rules.</param>
/// <param name="lists">The recipient lists.</param>
public sealed class CampaignAudience(IRepository<CrmSegment> segments, IRepository<Contact> contacts, ContactPreferences preferences, CampaignLists lists)
{
    /// <summary>Gets the address of a contact on a channel.</summary>
    /// <param name="contact">The contact.</param>
    /// <param name="channel">The channel.</param>
    /// <returns>The address, or null.</returns>
    public static string? AddressOf(Contact contact, string channel)
    {
        ArgumentNullException.ThrowIfNull(contact);
        var value = string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal) ? contact.Email : contact.Phone;
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    /// <summary>Tells whether the tenant has a segment.</summary>
    /// <param name="segmentId">The segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when it has.</returns>
    public Task<bool> HasSegmentAsync(Guid segmentId, CancellationToken cancellationToken) =>
        segments.AnyAsync(s => s.Id == segmentId && s.DeletedAt == null, cancellationToken);

    /// <summary>Gets the members of the segment or list of a campaign, with the address and block reason of each.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The segment is missing or not supported.</exception>
    public Task<IReadOnlyList<CampaignMember>> MembersAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return MembersCoreAsync(campaign, cancellationToken);
    }

    /// <summary>Reads again whether a member may still be written to.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="member">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Why nothing may be sent, or <see langword="null"/>.</returns>
    public Task<string?> BlockReasonAsync(CommunicationCampaign campaign, CampaignMember member, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        ArgumentNullException.ThrowIfNull(member);
        return BlockReasonCoreAsync(campaign, member, cancellationToken);
    }

    private static CampaignMember Member(Contact contact, string channel, IReadOnlyDictionary<Guid, string> reasons)
    {
        var address = AddressOf(contact, channel);
        return new CampaignMember(contact, address, address is null ? SuppressionReasons.NoAddress : reasons.GetValueOrDefault(contact.Id))
        {
            ContactIds = [contact.Id],
        };
    }

    private static string? Combine(IReadOnlyList<Guid> ids, IReadOnlyDictionary<Guid, string> reasons, string purpose)
    {
        // An address may belong to several contacts: a refusal of any of them wins, one consent is enough otherwise.
        if (ids.Count == 0)
        {
            return string.Equals(purpose, CampaignPurposes.Service, StringComparison.Ordinal) ? null : SuppressionReasons.NoConsent;
        }

        var found = ids.Select(id => reasons.GetValueOrDefault(id)).ToList();
        foreach (var refusal in new[] { SuppressionReasons.OptedOut, SuppressionReasons.ConsentWithdrawn })
        {
            if (found.Contains(refusal, StringComparer.Ordinal))
            {
                return refusal;
            }
        }

        return found.TrueForAll(r => r is not null) ? found[0] : null;
    }

    private static CampaignMember Recipient(
        string address,
        IReadOnlyDictionary<string, string> fields,
        List<Contact> contactsOfAddress,
        IReadOnlyDictionary<Guid, string> reasons,
        string purpose)
    {
        List<Guid> ids = [.. contactsOfAddress.Select(c => c.Id)];
        return new CampaignMember(contactsOfAddress.Count > 0 ? contactsOfAddress[0] : null, address, Combine(ids, reasons, purpose))
        {
            ContactIds = ids,
            Fields = fields,
        };
    }

    private async Task<string?> BlockReasonCoreAsync(CommunicationCampaign campaign, CampaignMember member, CancellationToken cancellationToken)
    {
        if (member.ContactIds.Count == 0)
        {
            return Combine([], new Dictionary<Guid, string>(), campaign.Purpose);
        }

        var reasons = await preferences.BlockReasonsAsync(member.ContactIds, campaign.Channel, campaign.Purpose, cancellationToken).ConfigureAwait(false);
        return Combine(member.ContactIds, reasons, campaign.Purpose);
    }

    private async Task<IReadOnlyList<CampaignMember>> ListMembersAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        var content = await lists.RequireAsync(campaign, cancellationToken).ConfigureAwait(false);
        var known = (await contacts.ListAsync(c => c.DeletedAt == null && c.Email != null, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.Id)
            .ToLookup(c => c.Email!.Trim(), StringComparer.OrdinalIgnoreCase);
        var recipients = content.Rows.Select(row => (Fields: content.Fields(row), Address: content.AddressOf(row))).ToList();
        List<Guid> matched = [.. recipients.SelectMany(r => known[r.Address]).Select(c => c.Id).Distinct()];
        var reasons = await preferences.BlockReasonsAsync(matched, campaign.Channel, campaign.Purpose, cancellationToken).ConfigureAwait(false);
        return [.. recipients.Select(r => Recipient(r.Address, r.Fields, [.. known[r.Address]], reasons, campaign.Purpose))];
    }

    private async Task<IReadOnlyList<CampaignMember>> MembersCoreAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        if (string.Equals(campaign.AudienceSource, CampaignAudienceSources.List, StringComparison.Ordinal))
        {
            return await ListMembersAsync(campaign, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(campaign.Purpose, CampaignPurposes.Service, StringComparison.Ordinal))
        {
            throw CommunicationErrors.ServiceNeedsList();
        }

        if (campaign.SegmentId is not { } segmentId)
        {
            throw CommunicationErrors.SegmentRequired();
        }

        var found = await segments.ListAsync(s => s.Id == segmentId && s.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var segment = found.Count > 0 ? found[0] : throw CommunicationErrors.SegmentNotFound();
        var filters = SegmentFilters.Parse(segment.Filters);

        IEnumerable<Contact> members = await contacts.ListAsync(c => c.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        if (string.Equals(segment.Entity, CrmSegmentEntities.Leads, StringComparison.Ordinal))
        {
            members = members.Where(c => string.Equals(c.Type, ContactTypes.Lead, StringComparison.Ordinal));
        }

        foreach (var filter in filters.Where(f => !string.Equals(f.Field, SegmentFilters.Consent, StringComparison.Ordinal)))
        {
            members = members.Where(c => SegmentFilters.Matches(c, filter));
        }

        var selected = members.OrderBy(c => c.Id).ToList();
        foreach (var filter in filters.Where(f => string.Equals(f.Field, SegmentFilters.Consent, StringComparison.Ordinal)))
        {
            var granted = await preferences.GrantedAsync(
                filter.Channel ?? CommunicationChannelCodes.Email, filter.Purpose ?? CampaignPurposes.Marketing, cancellationToken).ConfigureAwait(false);
            selected = [.. selected.Where(c => granted.Contains(c.Id))];
        }

        var reasons = await preferences.BlockReasonsAsync([.. selected.Select(c => c.Id)], campaign.Channel, campaign.Purpose, cancellationToken).ConfigureAwait(false);
        return [.. selected.Select(c => Member(c, campaign.Channel, reasons))];
    }
}
