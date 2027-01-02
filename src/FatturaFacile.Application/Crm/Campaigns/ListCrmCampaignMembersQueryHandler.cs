// <copyright file="ListCrmCampaignMembersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="ListCrmCampaignMembersQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts, to sort and filter by name.</param>
/// <param name="leads">The leads, to sort and filter by name.</param>
/// <param name="grid">The grid.</param>
/// <param name="audience">The audience.</param>
public sealed class ListCrmCampaignMembersQueryHandler(
    IRepository<CrmCampaign> campaigns,
    IRepository<CrmCampaignMember> members,
    IRepository<Contact> contacts,
    IRepository<CrmLead> leads,
    IGridQuery grid,
    CrmCampaignAudience audience)
    : IRequestHandler<ListCrmCampaignMembersQuery, GridResult<CrmCampaignMemberDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmCampaignMemberDto>> Handle(ListCrmCampaignMembersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmCampaignMemberDto>> HandleCoreAsync(ListCrmCampaignMembersQuery request, CancellationToken cancellationToken)
    {
        var id = request.CampaignId;
        if (!await campaigns.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmCampaign), id);
        }

        var query = members.Query().Where(m => m.CampaignId == id);
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(m => m.Status == request.Status);
        }

        var contactRows = contacts.Query();
        var leadRows = leads.Query();
        var columns = new GridColumnMap<CrmCampaignMember>()
            .Add(
                "name",
                m => contactRows.Where(c => c.Id == m.ContactId).Select(c => c.CompanyName ?? c.LastName).FirstOrDefault()
                    ?? leadRows.Where(l => l.Id == m.LeadId).Select(l => l.CompanyName ?? l.LastName).FirstOrDefault())
            .Add(
                "email",
                m => contactRows.Where(c => c.Id == m.ContactId).Select(c => c.Email).FirstOrDefault()
                    ?? leadRows.Where(l => l.Id == m.LeadId).Select(l => l.Email).FirstOrDefault())
            .Add("status", m => m.Status)
            .Add("created_at", m => m.CreatedAt);
        var page = await grid.ExecuteAsync(query.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id), columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var items = await audience.PresentAsync(page.Page is { } current ? [.. current.Items] : [], cancellationToken).ConfigureAwait(false);
        var byId = items.ToDictionary(m => m.Id);
        return page.Map(m => byId[m.Id]);
    }
}
