// <copyright file="ListPalletBuildsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Lists pallet builds, newest first.
/// </summary>
/// <param name="builds">The pallet builds.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPalletBuildsQueryHandler(IRepository<PalletBuild> builds, PalletBuildReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPalletBuildsQuery, GridResult<PalletBuildDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PalletBuildDto>> Handle(ListPalletBuildsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PalletBuild> Narrow(IQueryable<PalletBuild> query, ListPalletBuildsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(b => b.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(b => b.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(b => b.DestinationKey.ToLower().Contains(term) || (b.Carrier != null && b.Carrier.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<PalletBuildDto>> HandleCoreAsync(ListPalletBuildsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(builds.Query(), request).OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id);
        var result = await gridQuery.ExecuteAsync(source, PalletBuildGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PalletBuildDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PalletBuildDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
