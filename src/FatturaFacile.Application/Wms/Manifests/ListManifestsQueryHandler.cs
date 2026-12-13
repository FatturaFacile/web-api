// <copyright file="ListManifestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Handles <see cref="ListManifestsQuery"/>.
/// </summary>
/// <param name="manifests">The manifests.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListManifestsQueryHandler(IRepository<WmsCarrierManifest> manifests, ManifestReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListManifestsQuery, GridResult<ManifestDto>>
{
    /// <inheritdoc />
    public Task<GridResult<ManifestDto>> Handle(ListManifestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ManifestDto>> HandleCoreAsync(ListManifestsQuery request, CancellationToken cancellationToken)
    {
        var source = manifests.Query();
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            source = source.Where(m => m.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.ShippingCarrierId, out var carrierId))
        {
            source = source.Where(m => m.ShippingCarrierId == carrierId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            source = source.Where(m => m.Status == status);
        }

        var ordered = source.OrderByDescending(m => m.ManifestDate).ThenByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ManifestGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ManifestDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<ManifestDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
