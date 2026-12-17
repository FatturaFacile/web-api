// <copyright file="ListPlantAssetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="ListPlantAssetsQuery"/>.</summary>
/// <param name="selection">The selection.</param>
/// <param name="book">The book.</param>
/// <param name="gridQuery">The grid.</param>
public sealed class ListPlantAssetsQueryHandler(PlantAssetSelection selection, PlantAssetBook book, IGridQuery gridQuery)
    : IRequestHandler<ListPlantAssetsQuery, GridResult<PlantAssetDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PlantAssetDto>> Handle(ListPlantAssetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PlantAssetDto>> HandleCoreAsync(ListPlantAssetsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(selection.Select(request.Filters), PlantAssetSelection.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<ManagedAsset> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        return result.Map(x => described[x.Id]);
    }
}
