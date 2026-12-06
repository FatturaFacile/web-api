// <copyright file="ListNumberingSeriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Handles <see cref="ListNumberingSeriesQuery"/>.
/// </summary>
/// <param name="series">The numbering series repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNumberingSeriesQueryHandler(IRepository<DocumentSequence> series, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListNumberingSeriesQuery, GridResult<NumberingSeriesDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<NumberingSeriesDto>> Handle(ListNumberingSeriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<GridResult<NumberingSeriesDto>> HandleCoreAsync(ListNumberingSeriesQuery request, CancellationToken cancellationToken)
    {
        var query = series.Query();
        if (!string.IsNullOrWhiteSpace(request.DocumentType))
        {
            var type = request.DocumentType.Trim();
            query = query.Where(s => s.DocumentType == type);
        }

        if (NumberingSeriesRules.TryReadYear(request.FiscalYear, out var year))
        {
            query = query.Where(s => s.FiscalYear == year);
        }

        return gridQuery.ExecuteAsync(
            query.OrderByDescending(s => s.FiscalYear).ThenBy(s => s.DocumentType).ThenBy(s => s.Id),
            NumberingSeriesListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<NumberingSeriesDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
