// <copyright file="ListCmmsAssetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="ListCmmsAssetsQuery"/>.</summary>
/// <param name="selection">The selection.</param>
/// <param name="book">The asset book.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListCmmsAssetsQueryHandler(CmmsAssetSelection selection, CmmsAssetBook book, IGridQuery gridQuery)
    : IRequestHandler<ListCmmsAssetsQuery, GridResult<CmmsAssetDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CmmsAssetDto>> Handle(ListCmmsAssetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CmmsAssetDto>> HandleCoreAsync(ListCmmsAssetsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(selection.Select(request.Filters), CmmsAssetSelection.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<ManagedAsset> rows = result.IsValues ? [] : [.. result.Page!.Items];
        var described = (await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => described[x.Id]);
    }
}
