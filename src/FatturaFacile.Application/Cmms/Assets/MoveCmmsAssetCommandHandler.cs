// <copyright file="MoveCmmsAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="MoveCmmsAssetCommand"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="hierarchyRules">The hierarchy rules.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MoveCmmsAssetCommandHandler(CmmsAssetBook book, CmmsHierarchyRules hierarchyRules, IRepository<ManagedAsset> assets, IUnitOfWork unitOfWork)
    : IRequestHandler<MoveCmmsAssetCommand, CmmsAssetDto>
{
    /// <inheritdoc/>
    public Task<CmmsAssetDto> Handle(MoveCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsAssetDto> HandleCoreAsync(MoveCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var parentId = request.ParentId.Value;
        if (parentId is { } target)
        {
            var hierarchy = await book.HierarchyAsync(cancellationToken).ConfigureAwait(false);
            if (hierarchy.Chain(target).Contains(asset.Id))
            {
                throw CmmsErrors.MoveIntoDescendant();
            }

            var (profile, _) = await book.ProfileAsync(asset.Id, cancellationToken).ConfigureAwait(false);
            await hierarchyRules.EnsureBelowAsync(CmmsVocabulary.ToLevel(profile.NodeType), target, cancellationToken).ConfigureAwait(false);
        }

        asset.ParentAssetId = parentId;
        assets.Update(asset);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }
}
