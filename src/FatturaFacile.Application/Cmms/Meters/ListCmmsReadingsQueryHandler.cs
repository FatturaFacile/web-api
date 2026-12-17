// <copyright file="ListCmmsReadingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Handles <see cref="ListCmmsReadingsQuery"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCmmsReadingsQueryHandler(CmmsAssetBook book, IRepository<AssetMeterReading> readings, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCmmsReadingsQuery, GridResult<CmmsReadingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CmmsReadingDto>> Handle(ListCmmsReadingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CmmsReadingDto>> HandleCoreAsync(ListCmmsReadingsQuery request, CancellationToken cancellationToken)
    {
        _ = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var source = readings.Query().Where(x => x.AssetId == request.AssetId).OrderByDescending(x => x.ReadAt);
        var result = await gridQuery.ExecuteAsync(source, MeterReadingColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<CmmsReadingDto>);
    }
}
