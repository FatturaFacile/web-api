// <copyright file="ListSpcSamplesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="ListSpcSamplesQuery"/>.</summary>
/// <param name="characteristics">The characteristic book.</param>
/// <param name="book">The sample book.</param>
/// <param name="samples">The samples.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListSpcSamplesQueryHandler(SpcCharacteristicBook characteristics, SpcSampleBook book, IRepository<QualitySpcSample> samples, IGridQuery gridQuery) : IRequestHandler<ListSpcSamplesQuery, GridResult<SpcSampleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<SpcSampleDto>> Handle(ListSpcSamplesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SpcSampleDto>> HandleCoreAsync(ListSpcSamplesQuery request, CancellationToken cancellationToken)
    {
        var characteristic = await characteristics.RequireAsync(request.CharacteristicId, cancellationToken).ConfigureAwait(false);
        var query = samples.Query().Where(x => x.CharacteristicId == characteristic.Id).OrderByDescending(x => x.SampledAt);
        var result = await gridQuery.ExecuteAsync(query, SpcSampleListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(book.Describe);
    }
}
