// <copyright file="ListSpcCharacteristicsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="ListSpcCharacteristicsQuery"/>.</summary>
/// <param name="book">The characteristic book.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListSpcCharacteristicsQueryHandler(SpcCharacteristicBook book, IRepository<QualitySpcCharacteristic> characteristics, IGridQuery gridQuery) : IRequestHandler<ListSpcCharacteristicsQuery, GridResult<SpcCharacteristicDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SpcCharacteristicDto>> Handle(ListSpcCharacteristicsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SpcCharacteristicDto>> HandleCoreAsync(ListSpcCharacteristicsQuery request, CancellationToken cancellationToken)
    {
        var query = characteristics.Query();
        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(x => x.Code), SpcCharacteristicListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Describe);
    }
}
