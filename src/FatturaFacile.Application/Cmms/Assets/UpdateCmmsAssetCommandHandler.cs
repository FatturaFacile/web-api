// <copyright file="UpdateCmmsAssetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="UpdateCmmsAssetCommand"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="writer">The asset writer.</param>
/// <param name="hierarchyRules">The hierarchy rules.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCmmsAssetCommandHandler(CmmsAssetBook book, CmmsAssetWriter writer, CmmsHierarchyRules hierarchyRules, IRepository<ManagedAsset> assets, IRepository<QmcPlantAssetProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCmmsAssetCommand, CmmsAssetDto>
{
    /// <inheritdoc/>
    public Task<CmmsAssetDto> Handle(UpdateCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsAssetDto> HandleCoreAsync(UpdateCmmsAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.AssetLevel.Value is { } level)
        {
            await EnsureLevelAsync(asset, level, cancellationToken).ConfigureAwait(false);
        }

        await writer.ApplyAsync(asset, isNew: false, request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureLevelAsync(ManagedAsset asset, string level, CancellationToken cancellationToken)
    {
        var (current, _) = await book.ProfileAsync(asset.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(level, CmmsVocabulary.ToLevel(current.NodeType), StringComparison.Ordinal))
        {
            return;
        }

        if (asset.ParentAssetId is { } parentId)
        {
            await hierarchyRules.EnsureBelowAsync(level, parentId, cancellationToken).ConfigureAwait(false);
        }

        var id = asset.Id;
        var children = (await assets.ListAsync(x => x.ParentAssetId == id, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToList();
        var profiled = (await profiles.ListAsync(x => children.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        if (children.Exists(x => CmmsVocabulary.Rank(CmmsVocabulary.ToLevel(profiled.GetValueOrDefault(x)?.NodeType)) <= CmmsVocabulary.Rank(level)))
        {
            throw CmmsErrors.LevelInvalid();
        }
    }
}
