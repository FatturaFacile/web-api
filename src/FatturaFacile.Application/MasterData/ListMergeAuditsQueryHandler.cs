// <copyright file="ListMergeAuditsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Handles <see cref="ListMergeAuditsQuery"/>.</summary>
/// <param name="audits">The merge records.</param>
/// <param name="partners">The partners.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListMergeAuditsQueryHandler(IRepository<PartnerMergeAudit> audits, PartnerDirectory partners, IGridQuery gridQuery)
    : IRequestHandler<ListMergeAuditsQuery, GridPagedResult<MergeAuditDto>>
{
    private static readonly GridColumnMap<PartnerMergeAudit> Columns = new GridColumnMap<PartnerMergeAudit>()
        .Add("created_at", a => a.CreatedAt);

    /// <inheritdoc/>
    public Task<GridPagedResult<MergeAuditDto>> Handle(ListMergeAuditsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<MergeAuditDto>> HandleCoreAsync(ListMergeAuditsQuery request, CancellationToken cancellationToken)
    {
        var query = audits.Query();
        if (request.SurvivorPartnerId is { } survivor)
        {
            query = query.Where(a => a.SurvivorPartnerId == survivor);
        }

        if (request.AbsorbedPartnerId is { } absorbed)
        {
            query = query.Where(a => a.AbsorbedPartnerId == absorbed);
        }

        var ordered = query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id);
        var grid = request.Grid with { ValuesColumn = null };
        var result = await gridQuery.ExecuteAsync(ordered, Columns, grid, q => q, cancellationToken).ConfigureAwait(false);
        var page = result.Page!;
        var items = await partners.AuditsAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<MergeAuditDto>(items, page.Total, page.CurrentPage, page.PerPage);
    }
}
