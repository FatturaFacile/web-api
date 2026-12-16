// <copyright file="ListMeterReadingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>Handles <see cref="ListMeterReadingsQuery"/>.</summary>
/// <param name="assets">The assets.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMeterReadingsQueryHandler(IRepository<ManagedAsset> assets, IRepository<AssetMeterReading> readings, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMeterReadingsQuery, GridResult<AssetMeterReadingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AssetMeterReadingDto>> Handle(ListMeterReadingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AssetMeterReadingDto>> HandleCoreAsync(ListMeterReadingsQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var source = readings.Query().Where(r => r.AssetId == request.AssetId);
        if (!string.IsNullOrWhiteSpace(request.MeterCode))
        {
            var meter = request.MeterCode;
            source = source.Where(r => r.MeterCode == meter);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(r => r.ReadAt), MeterReadingColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<AssetMeterReadingDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<AssetMeterReadingDto>([.. page.Items.Select(mapper.Map<AssetMeterReadingDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
