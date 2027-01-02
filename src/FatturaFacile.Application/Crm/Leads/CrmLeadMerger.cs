// <copyright file="CrmLeadMerger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Merges leads: fills the gaps of the survivor, moves the behaviour and archives the other one.</summary>
/// <param name="leads">The leads.</param>
/// <param name="events">The behaviour.</param>
/// <param name="candidates">The duplicate candidates.</param>
/// <param name="consents">The consent register.</param>
public sealed class CrmLeadMerger(
    IRepository<CrmLead> leads,
    IRepository<CrmLeadActivityEvent> events,
    IRepository<CrmLeadDuplicateCandidate> candidates,
    CrmConsentService consents)
{
    private static readonly Dictionary<string, (Func<CrmLead, object?> Read, Action<CrmLead, CrmLead> Copy)> Fields = new(StringComparer.Ordinal)
    {
        ["first_name"] = (l => l.FirstName, (to, from) => to.FirstName = from.FirstName),
        ["last_name"] = (l => l.LastName, (to, from) => to.LastName = from.LastName),
        ["company_name"] = (l => l.CompanyName, (to, from) => to.CompanyName = from.CompanyName),
        ["title"] = (l => l.Title, (to, from) => to.Title = from.Title),
        ["email"] = (l => l.Email, (to, from) => to.Email = from.Email),
        ["phone"] = (l => l.Phone, (to, from) => to.Phone = from.Phone),
        ["website"] = (l => l.Website, (to, from) => to.Website = from.Website),
        ["country"] = (l => l.Country, (to, from) => to.Country = from.Country),
        ["vat_number"] = (l => l.VatNumber, (to, from) => to.VatNumber = from.VatNumber),
        ["industry"] = (l => l.Industry, (to, from) => to.Industry = from.Industry),
        ["employee_count"] = (l => l.CompanySize, (to, from) => to.CompanySize = from.CompanySize),
        ["annual_revenue_estimate"] = (l => l.EstimatedRevenue, (to, from) => to.EstimatedRevenue = from.EstimatedRevenue),
        ["state_region"] = (l => l.Region, (to, from) => to.Region = from.Region),
        ["product_line"] = (l => l.ProductLine, (to, from) => to.ProductLine = from.ProductLine),
        ["estimated_budget"] = (l => l.EstimatedBudget, (to, from) => to.EstimatedBudget = from.EstimatedBudget),
    };

    /// <summary>Gets the fields whose value can be chosen.</summary>
    public static IReadOnlyCollection<string> MergeableFields => Fields.Keys;

    /// <summary>Fills the empty fields of a lead with those of a submission.</summary>
    /// <param name="target">The lead kept.</param>
    /// <param name="incoming">The submission.</param>
    /// <returns>The names of the filled fields.</returns>
    public static IReadOnlyList<string> Fill(CrmLead target, CrmLead incoming)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(incoming);
        var filled = new List<string>();
        foreach (var (name, field) in Fields)
        {
            if (Blank(field.Read(target)) && !Blank(field.Read(incoming)))
            {
                field.Copy(target, incoming);
                filled.Add(name);
            }
        }

        var tags = (CrmText.ReadTags(target.Tags) ?? []).Union(CrmText.ReadTags(incoming.Tags) ?? [], StringComparer.Ordinal).ToList();
        target.Tags = tags.Count == 0 ? target.Tags : CrmText.Tags(tags);
        return filled;
    }

    /// <summary>Merges one lead into another; the caller saves.</summary>
    /// <param name="keep">The survivor.</param>
    /// <param name="drop">The lead merged into it.</param>
    /// <param name="fromDrop">The fields whose value is taken from the merged lead.</param>
    /// <param name="fromKeep">The fields whose value stays even when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ConflictException">The two leads cannot be merged.</exception>
    public Task MergeAsync(CrmLead keep, CrmLead drop, IReadOnlySet<string> fromDrop, IReadOnlySet<string> fromKeep, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keep);
        ArgumentNullException.ThrowIfNull(drop);
        ArgumentNullException.ThrowIfNull(fromDrop);
        ArgumentNullException.ThrowIfNull(fromKeep);
        return MergeAsyncCoreAsync(keep, drop, fromDrop, fromKeep, cancellationToken);
    }

    private static bool Blank(object? value) => value is null || (value is string text && string.IsNullOrWhiteSpace(text));

    private async Task MergeAsyncCoreAsync(CrmLead keep, CrmLead drop, IReadOnlySet<string> fromDrop, IReadOnlySet<string> fromKeep, CancellationToken cancellationToken)
    {
        if (keep.Id == drop.Id || drop.MergedIntoLeadId is not null || keep.MergedIntoLeadId is not null
            || string.Equals(drop.Status, CrmLeadStatuses.Converted, StringComparison.Ordinal))
        {
            throw new ConflictException("crm_lead_not_mergeable", "These leads cannot be merged.");
        }

        await consents.CarryOverAsync(fromContactId: null, drop.Id, toContactId: null, keep.Id, "contact_merge", cancellationToken).ConfigureAwait(false);

        foreach (var (name, field) in Fields)
        {
            if (!Blank(field.Read(drop)) && (fromDrop.Contains(name) || (Blank(field.Read(keep)) && !fromKeep.Contains(name))))
            {
                field.Copy(keep, drop);
            }
        }

        _ = Fill(keep, drop);
        keep.AssignedUserId ??= drop.AssignedUserId;
        keep.EmailOpens += drop.EmailOpens;
        keep.CatalogDownloads += drop.CatalogDownloads;
        keep.SiteVisits += drop.SiteVisits;
        CrmLeadNormalizer.Stamp(keep);
        var taken = (await events.ListAsync(e => e.LeadId == keep.Id, cancellationToken).ConfigureAwait(false))
            .Select(e => e.ExternalId)
            .Where(e => e is not null)
            .ToHashSet(StringComparer.Ordinal);
        var dropId = drop.Id;
        foreach (var moved in await events.ListAsync(e => e.LeadId == dropId, cancellationToken).ConfigureAwait(false))
        {
            if (moved.ExternalId is null || !taken.Contains(moved.ExternalId))
            {
                moved.LeadId = keep.Id;
                events.Update(moved);
            }
        }

        drop.MergedIntoLeadId = keep.Id;
        drop.Status = CrmLeadStatuses.Archived;
        var pending = await candidates.ListAsync(c => c.Status == "pending" && (c.LeadId == dropId || c.CandidateLeadId == dropId), cancellationToken).ConfigureAwait(false);
        foreach (var candidate in pending)
        {
            candidate.Status = "dismissed";
            candidates.Update(candidate);
        }

        leads.Update(keep);
        leads.Update(drop);
    }
}
