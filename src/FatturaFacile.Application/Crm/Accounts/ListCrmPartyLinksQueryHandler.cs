// <copyright file="ListCrmPartyLinksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="ListCrmPartyLinksQuery"/>.</summary>
/// <param name="links">The links.</param>
/// <param name="grid">The grid.</param>
public sealed class ListCrmPartyLinksQueryHandler(
    IRepository<CrmPartyLink> links,
    IGridQuery grid)
    : IRequestHandler<ListCrmPartyLinksQuery, GridResult<CrmPartyLinkDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmPartyLinkDto>> Handle(ListCrmPartyLinksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmPartyLinkDto>> HandleCoreAsync(ListCrmPartyLinksQuery request, CancellationToken cancellationToken)
    {
        var query = links.Query();
        if (!string.IsNullOrEmpty(request.Outcome))
        {
            query = query.Where(l => l.Outcome == request.Outcome);
        }

        var columns = new GridColumnMap<CrmPartyLink>().Add("outcome", l => l.Outcome).Add("updated_at", l => l.UpdatedAt);
        var page = await grid.ExecuteAsync(query.OrderByDescending(l => l.UpdatedAt).ThenBy(l => l.Id), columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(link => new CrmPartyLinkDto
        {
            Id = link.Id,
            AccountId = link.AccountId,
            Outcome = link.Outcome,
            MatchedOn = link.MatchedOn,
            ContactId = link.ContactId,
            CandidateContactIds = string.IsNullOrEmpty(link.CandidateContactIds) ? [] : JsonSerializer.Deserialize<List<Guid>>(link.CandidateContactIds) ?? [],
            Note = link.Note,
            UpdatedAt = link.UpdatedAt,
        });
    }
}
