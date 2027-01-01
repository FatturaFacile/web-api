// <copyright file="CrmCampaignAudience.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>The audience of the CRM campaigns: adds members once and describes them.</summary>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="leads">The leads.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmCampaignAudience(
    IRepository<CrmCampaignMember> members,
    IRepository<Contact> contacts,
    IRepository<CrmLead> leads,
    IDateTimeProvider clock)
{
    /// <summary>Adds the contacts or leads that are not members yet.</summary>
    /// <param name="campaignId">The campaign.</param>
    /// <param name="contactIds">The contacts.</param>
    /// <param name="leadIds">The leads.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number added and the memberships of the requested subjects.</returns>
    public Task<(int Added, IReadOnlyList<CrmCampaignMember> Members)> AddAsync(
        Guid campaignId,
        IReadOnlyCollection<Guid> contactIds,
        IReadOnlyCollection<Guid> leadIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contactIds);
        ArgumentNullException.ThrowIfNull(leadIds);
        return AddCoreAsync(campaignId, contactIds, leadIds, cancellationToken);
    }

    /// <summary>Describes members with the name and address of their contact or lead.</summary>
    /// <param name="rows">The members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers, in the same order.</returns>
    public Task<IReadOnlyList<CrmCampaignMemberDto>> PresentAsync(IReadOnlyList<CrmCampaignMember> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private static CrmCampaignMemberDto Present(CrmCampaignMember member, Dictionary<Guid, Contact> people, Dictionary<Guid, CrmLead> prospects)
    {
        string? name = null;
        string? email = null;
        if (member.ContactId is { } contactId && people.TryGetValue(contactId, out var contact))
        {
            name = contact.DisplayName;
            email = contact.Email;
        }
        else if (member.LeadId is { } leadId && prospects.TryGetValue(leadId, out var lead))
        {
            name = string.IsNullOrWhiteSpace(lead.CompanyName) ? $"{lead.FirstName} {lead.LastName}".Trim() : lead.CompanyName;
            email = lead.Email;
        }

        return new CrmCampaignMemberDto(
            member.Id,
            member.CampaignId,
            member.ContactId,
            member.LeadId,
            string.IsNullOrEmpty(name) ? null : name,
            email,
            member.Status,
            member.SuppressionReason,
            member.SentAt,
            member.FirstAssociatedAt);
    }

    private async Task<(int Added, IReadOnlyList<CrmCampaignMember> Members)> AddCoreAsync(
        Guid campaignId,
        IReadOnlyCollection<Guid> contactIds,
        IReadOnlyCollection<Guid> leadIds,
        CancellationToken cancellationToken)
    {
        var existing = await members.ListAsync(m => m.CampaignId == campaignId, cancellationToken).ConfigureAwait(false);
        var byContact = existing.Where(m => m.ContactId is not null).ToDictionary(m => m.ContactId!.Value);
        var byLead = existing.Where(m => m.LeadId is not null).ToDictionary(m => m.LeadId!.Value);
        var added = 0;
        var result = new List<CrmCampaignMember>(contactIds.Count + leadIds.Count);
        var requested = contactIds.Distinct().Select(id => (Contact: (Guid?)id, Lead: (Guid?)null))
            .Concat(leadIds.Distinct().Select(id => (Contact: (Guid?)null, Lead: (Guid?)id)));
        foreach (var (contactId, leadId) in requested)
        {
            if ((contactId is { } c && byContact.TryGetValue(c, out var found)) || (leadId is { } l && byLead.TryGetValue(l, out found)))
            {
                result.Add(found);
                continue;
            }

            var member = new CrmCampaignMember { CampaignId = campaignId, ContactId = contactId, LeadId = leadId, FirstAssociatedAt = clock.UtcNow };
            await members.AddAsync(member, cancellationToken).ConfigureAwait(false);
            result.Add(member);
            added++;
        }

        return (added, result);
    }

    private async Task<IReadOnlyList<CrmCampaignMemberDto>> PresentCoreAsync(IReadOnlyList<CrmCampaignMember> rows, CancellationToken cancellationToken)
    {
        var contactIds = rows.Where(m => m.ContactId is not null).Select(m => m.ContactId!.Value).ToList();
        var leadIds = rows.Where(m => m.LeadId is not null).Select(m => m.LeadId!.Value).ToList();
        var people = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var prospects = (await leads.ListAsync(l => leadIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        return [.. rows.Select(m => Present(m, people, prospects))];
    }
}
