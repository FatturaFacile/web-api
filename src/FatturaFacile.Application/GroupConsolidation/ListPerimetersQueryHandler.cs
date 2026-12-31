// <copyright file="ListPerimetersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListPerimetersQuery"/>.</summary>
/// <param name="perimeters">The perimeters.</param>
/// <param name="gridQuery">The gridQuery.</param>
/// <param name="views">The views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPerimetersQueryHandler(IRepository<GroupPerimeter> perimeters, IGridQuery gridQuery, PerimeterViews views, IMapper mapper)
    : IRequestHandler<ListPerimetersQuery, GridResult<PerimeterDto>>
{
    private static readonly GridColumnMap<GroupPerimeter> Columns = new GridColumnMap<GroupPerimeter>()
        .Add("code", p => p.Code)
        .Add("name", p => p.Name)
        .Add("fiscal_year", p => p.FiscalYear)
        .Add("status", p => p.Status);

    /// <inheritdoc/>
    public Task<GridResult<PerimeterDto>> Handle(ListPerimetersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PerimeterDto>> HandleCoreAsync(ListPerimetersQuery request, CancellationToken cancellationToken)
    {
        var query = perimeters.Query();
        if (request.FiscalYear is { } year)
        {
            query = query.Where(p => p.FiscalYear == year);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            query = query.Where(p => p.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(p => p.FiscalYear).ThenBy(p => p.Code),
            Columns,
            request.Grid,
            q => q,
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return GridResult.FromValues<PerimeterDto>(result.Values!);
        }

        var items = await views.WithCountsAsync(mapper.Map<IReadOnlyList<PerimeterDto>>(page.Items), cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PerimeterDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
