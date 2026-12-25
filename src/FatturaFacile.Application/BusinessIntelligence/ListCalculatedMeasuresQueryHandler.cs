// <copyright file="ListCalculatedMeasuresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lists the calculated measures of the datasets the caller can read.</summary>
/// <param name="measures">The calculated measures.</param>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCalculatedMeasuresQueryHandler(
    IRepository<BiCalculatedMeasure> measures,
    SemanticCatalog catalog,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListCalculatedMeasuresQuery, GridResult<CalculatedMeasureDto>>
{
    private static readonly GridColumnMap<BiCalculatedMeasure> Columns = new GridColumnMap<BiCalculatedMeasure>()
        .Add("dataset", m => m.Dataset)
        .Add("key", m => m.Key)
        .Add("label", m => m.Label)
        .Add("unit", m => m.Unit);

    /// <inheritdoc />
    public Task<GridResult<CalculatedMeasureDto>> Handle(ListCalculatedMeasuresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CalculatedMeasureDto>> HandleCoreAsync(ListCalculatedMeasuresQuery request, CancellationToken cancellationToken)
    {
        var datasets = await catalog.ReadableAsync(cancellationToken).ConfigureAwait(false);
        var readable = datasets.Select(d => d.Key).ToArray();
        var source = measures.Query().Where(m => readable.Contains(m.Dataset));
        if (!string.IsNullOrWhiteSpace(request.Dataset))
        {
            var dataset = request.Dataset.Trim();
            source = source.Where(m => m.Dataset == dataset);
        }

        var ordered = source.OrderBy(m => m.Dataset).ThenBy(m => m.Key).ThenBy(m => m.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<CalculatedMeasureDto>);
    }
}
