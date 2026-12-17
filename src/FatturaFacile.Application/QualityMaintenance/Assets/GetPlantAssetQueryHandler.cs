// <copyright file="GetPlantAssetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="GetPlantAssetQuery"/>.</summary>
/// <param name="book">The book.</param>
public sealed class GetPlantAssetQueryHandler(PlantAssetBook book)
    : IRequestHandler<GetPlantAssetQuery, PlantAssetDto>
{
    /// <inheritdoc/>
    public Task<PlantAssetDto> Handle(GetPlantAssetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlantAssetDto> HandleCoreAsync(GetPlantAssetQuery request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }
}
