// <copyright file="ListFindingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>Handles <see cref="ListFindingsQuery"/>.</summary>
/// <param name="findings">The findings.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFindingsQueryHandler(IRepository<FxComplianceFinding> findings, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListFindingsQuery, GridResult<FindingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<FindingDto>> Handle(ListFindingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<FxComplianceFinding> Filter(IQueryable<FxComplianceFinding> query, FindingFilters filters)
    {
        if (!string.IsNullOrWhiteSpace(filters.SubjectType))
        {
            var type = filters.SubjectType;
            query = query.Where(f => f.SubjectType == type);
        }

        if (Guid.TryParse(filters.SubjectId, out var subject))
        {
            query = query.Where(f => f.SubjectId == subject);
        }

        if (string.IsNullOrWhiteSpace(filters.Status))
        {
            return query;
        }

        var status = filters.Status;
        return query.Where(f => f.Status == status);
    }

    private async Task<GridResult<FindingDto>> HandleCoreAsync(ListFindingsQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(findings.Query(), request.Filters).OrderByDescending(f => f.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, FindingGridColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<FindingDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<FindingDto>([.. page.Items.Select(mapper.Map<FindingDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
