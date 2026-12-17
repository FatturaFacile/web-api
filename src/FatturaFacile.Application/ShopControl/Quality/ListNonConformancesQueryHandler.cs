// <copyright file="ListNonConformancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Handles <see cref="ListNonConformancesQuery"/>.</summary>
/// <param name="nonConformances">The non-conformances.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNonConformancesQueryHandler(IRepository<ManufacturingNonConformance> nonConformances, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListNonConformancesQuery, GridResult<ProductionNonConformanceDto>>
{
    private static readonly GridColumnMap<ManufacturingNonConformance> Columns = new GridColumnMap<ManufacturingNonConformance>()
        .Add("id", x => x.Id)
        .Add("nc_number", x => x.NcNumber)
        .Add("status", x => x.Status)
        .Add("severity", x => x.Severity)
        .Add("defect_type", x => x.DefectType)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ProductionNonConformanceDto>> Handle(ListNonConformancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProductionNonConformanceDto>> HandleCoreAsync(ListNonConformancesQuery request, CancellationToken cancellationToken)
    {
        var selection = nonConformances.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            selection = selection.Where(n => n.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Severity))
        {
            selection = selection.Where(n => n.Severity == request.Severity);
        }

        var ordered = selection.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ProductionNonConformanceDto>);
    }
}
