// <copyright file="GetAssetTagsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Handles <see cref="GetAssetTagsQuery"/> (Laravel "AssetOperationsController::tags").</summary>
/// <param name="assets">The assets.</param>
/// <param name="tags">The tag builder.</param>
public sealed class GetAssetTagsQueryHandler(IRepository<ManagedAsset> assets, AssetTagBuilder tags)
    : IRequestHandler<GetAssetTagsQuery, IReadOnlyList<AssetTagDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetTagDto>> Handle(GetAssetTagsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AssetTagDto>> HandleCoreAsync(GetAssetTagsQuery request, CancellationToken cancellationToken)
    {
        var ids = ClmValidation.ParseUuids(request.AssetIds.Value);
        var found = await assets.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return await tags.BuildAsync([.. found.OrderBy(a => a.AssetNumber, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
    }
}
