// <copyright file="CampaignAudience.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>Reads the members of a segment and tells whom a campaign may write to.</summary>
/// <param name="segments">The segments.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="preferences">The preference rules.</param>
public sealed class CampaignAudience(IRepository<CrmSegment> segments, IRepository<Contact> contacts, ContactPreferences preferences)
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

    /// <summary>Gets the members of the segment of a campaign, with the address and block reason of each.</summary>
    /// <param name="campaign">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The segment is missing or not supported.</exception>
    public Task<IReadOnlyList<CampaignMember>> MembersAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return MembersCoreAsync(campaign, cancellationToken);
    }

    private static CampaignMember Member(Contact contact, string channel, IReadOnlyDictionary<Guid, string> reasons)
    {
        var address = AddressOf(contact, channel);
        return new CampaignMember(contact, address, address is null ? SuppressionReasons.NoAddress : reasons.GetValueOrDefault(contact.Id));
    }

    private async Task<IReadOnlyList<CampaignMember>> MembersCoreAsync(CommunicationCampaign campaign, CancellationToken cancellationToken)
    {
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
