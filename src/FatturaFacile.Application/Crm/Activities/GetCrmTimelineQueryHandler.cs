// <copyright file="GetCrmTimelineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="GetCrmTimelineQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="leads">The leads.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCrmTimelineQueryHandler(
    IRepository<CrmActivity> activities,
    IRepository<CrmAccount> accounts,
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmLead> leads,
    IMapper mapper)
    : IRequestHandler<GetCrmTimelineQuery, IReadOnlyList<CrmActivityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmActivityDto>> Handle(GetCrmTimelineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task CollectAsync(HashSet<(string Type, Guid Id)> related, string type, Guid id, CancellationToken cancellationToken)
    {
        if (string.Equals(type, CrmRelatedTypes.Contact, StringComparison.Ordinal))
        {
            var own = await accounts.ListAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false);
            var ids = own.Select(a => a.Id).ToList();
            related.UnionWith(ids.Select(a => (CrmRelatedTypes.Account, a)));
            var deals = await opportunities.ListAsync(o => o.ContactId == id || ids.Contains(o.AccountId), cancellationToken).ConfigureAwait(false);
            related.UnionWith(deals.Select(o => (CrmRelatedTypes.Opportunity, o.Id)));
            var origin = await leads.ListAsync(l => l.ConvertedContactId == id, cancellationToken).ConfigureAwait(false);
            related.UnionWith(origin.Select(l => (CrmRelatedTypes.Lead, l.Id)));
        }
        else if (string.Equals(type, CrmRelatedTypes.Account, StringComparison.Ordinal))
        {
            if ((await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.ContactId is { } contactId)
            {
                _ = related.Add((CrmRelatedTypes.Contact, contactId));
            }

            var deals = await opportunities.ListAsync(o => o.AccountId == id, cancellationToken).ConfigureAwait(false);
            related.UnionWith(deals.Select(o => (CrmRelatedTypes.Opportunity, o.Id)));
            var origin = await leads.ListAsync(l => l.ConvertedAccountId == id, cancellationToken).ConfigureAwait(false);
            related.UnionWith(origin.Select(l => (CrmRelatedTypes.Lead, l.Id)));
        }
        else if (string.Equals(type, CrmRelatedTypes.Lead, StringComparison.Ordinal)
            && (await leads.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.ConvertedOpportunityId is { } opportunityId)
        {
            _ = related.Add((CrmRelatedTypes.Opportunity, opportunityId));
        }
    }

    private async Task<IReadOnlyList<CrmActivityDto>> HandleCoreAsync(GetCrmTimelineQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(request.RelatedType))
        {
            throw new FieldRuleViolationException("crm_invalid_value", "related_type", "The related type is required.");
        }

        if (request.RelatedId is not { } id)
        {
            throw new FieldRuleViolationException("crm_invalid_value", "related_id", "The related record is required.");
        }

        var type = request.RelatedType;
        if (!request.IncludeRelated || !CrmRelatedTypes.All.Contains(type, StringComparer.Ordinal))
        {
            var own = await activities.ListAsync(a => a.RelatedType == type && a.RelatedId == id, cancellationToken).ConfigureAwait(false);
            return [.. own.OrderByDescending(a => a.DueDate).ThenByDescending(a => a.CreatedAt).Select(mapper.Map<CrmActivityDto>)];
        }

        var related = new HashSet<(string Type, Guid Id)> { (type, id) };
        await CollectAsync(related, type, id, cancellationToken).ConfigureAwait(false);
        var ids = related.Select(r => (Guid?)r.Id).ToList();
        var all = await activities.ListAsync(a => ids.Contains(a.RelatedId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. all.Where(a => related.Contains((a.RelatedType!, a.RelatedId!.Value)))
                .OrderByDescending(a => a.CompletedAt ?? a.DueDate ?? a.CreatedAt)
                .Take(500)
                .Select(mapper.Map<CrmActivityDto>),
        ];
    }
}
