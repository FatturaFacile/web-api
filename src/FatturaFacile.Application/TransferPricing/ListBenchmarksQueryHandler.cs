// <copyright file="ListBenchmarksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="ListBenchmarksQuery"/>.</summary>
/// <param name="corridors">The benchmark studies.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBenchmarksQueryHandler(IRepository<BenchmarkCorridor> corridors, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBenchmarksQuery, GridResult<BenchmarkDto>>
{
    private static readonly GridColumnMap<BenchmarkCorridor> Columns = new GridColumnMap<BenchmarkCorridor>()
        .Add("fiscal_year", c => c.FiscalYear)
        .Add("service_category", c => c.ServiceCategory)
        .Add("profit_level_indicator", c => c.ProfitLevelIndicator)
        .Add("jurisdiction_axis", c => c.JurisdictionAxis)
        .Add("study_reference", c => c.StudyReference);

    /// <inheritdoc/>
    public Task<GridResult<BenchmarkDto>> Handle(ListBenchmarksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = corridors.Query();
        if (request.FiscalYear is { } year)
        {
            query = query.Where(c => c.FiscalYear == year);
        }

        if (request.ServiceCategory is { } category)
        {
            query = query.Where(c => c.ServiceCategory == category);
        }

        if (request.ProfitLevelIndicator is { } indicator)
        {
            query = query.Where(c => c.ProfitLevelIndicator == indicator);
        }

        if (request.JurisdictionAxis is { } axis)
        {
            query = query.Where(c => c.JurisdictionAxis == axis);
        }

        return gridQuery.ExecuteAsync(
            query.OrderByDescending(c => c.FiscalYear).ThenBy(c => c.ServiceCategory).ThenBy(c => c.ProfitLevelIndicator).ThenBy(c => c.Id),
            Columns,
            request.Grid,
            q => q.ProjectTo<BenchmarkDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
