// <copyright file="GetAssetTagQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Handles <see cref="GetAssetTagQuery"/> (Laravel "AssetOperationsController::tag").</summary>
/// <param name="assets">The assets.</param>
/// <param name="tags">The tag builder.</param>
public sealed class GetAssetTagQueryHandler(IRepository<ManagedAsset> assets, AssetTagBuilder tags)
    : IRequestHandler<GetAssetTagQuery, AssetTagDto>
{
    /// <inheritdoc/>
    public Task<AssetTagDto> Handle(GetAssetTagQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetTagDto> HandleCoreAsync(GetAssetTagQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        return (await tags.BuildAsync([asset], cancellationToken).ConfigureAwait(false))[0];
    }
}
