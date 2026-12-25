// <copyright file="ListConsolidationRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="ListConsolidationRunsQuery"/>, newest first unless the grid sorts.</summary>
/// <param name="access">The access rules.</param>
/// <param name="runs">The runs.</param>
/// <param name="executor">The query executor.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListConsolidationRunsQueryHandler(
    CorporateAccess access,
    IRepository<CorporateConsolidationRun> runs,
    IQueryExecutor executor,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListConsolidationRunsQuery, GridResult<ConsolidationRunDto>>
{
    private static readonly GridColumnMap<CorporateConsolidationRun> Columns = new GridColumnMap<CorporateConsolidationRun>()
        .Add("name", r => r.Name)
        .Add("period_start", r => r.PeriodStart)
        .Add("period_end", r => r.PeriodEnd)
        .Add("group_currency", r => r.GroupCurrency)
        .Add("created_at", r => r.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ConsolidationRunDto>> Handle(ListConsolidationRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ConsolidationRunDto>> HandleCoreAsync(ListConsolidationRunsQuery request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.ConsolidationView, companyId: null);
        var query = runs.Query();
        if (actor.ReachableCompanyIds() is not null)
        {
            // The companies of a run are a JSON column, so the visible runs are picked in memory.
            var candidates = await executor.ToListAsync(runs.Query().Select(r => new { r.Id, r.CompanyIds }), cancellationToken).ConfigureAwait(false);
            var visible = candidates
                .Where(r => r.CompanyIds.All(id => actor.Allows(CompanyPermissions.ConsolidationView, id)))
                .Select(r => r.Id)
                .ToList();
            query = query.Where(r => visible.Contains(r.Id));
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
            Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Page is { } page
            ? GridResult.FromPage(new GridPagedResult<ConsolidationRunDto>(mapper.Map<IReadOnlyList<ConsolidationRunDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage))
            : GridResult.FromValues<ConsolidationRunDto>(result.Values!);
    }
}
