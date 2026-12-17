// <copyright file="GetCmmsAssetTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>Handles <see cref="GetCmmsAssetTreeQuery"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="selection">The selection.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="orders">The work orders.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetCmmsAssetTreeQueryHandler(CmmsAssetBook book, CmmsAssetSelection selection, IRepository<QmcPlantAssetProfile> profiles, IRepository<MaintenanceWorkOrder> orders, IQueryExecutor executor)
    : IRequestHandler<GetCmmsAssetTreeQuery, IReadOnlyList<CmmsAssetTreeNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CmmsAssetTreeNodeDto>> Handle(GetCmmsAssetTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CmmsAssetTreeNodeDto>> HandleCoreAsync(GetCmmsAssetTreeQuery request, CancellationToken cancellationToken)
    {
        if (request.RootId is { } requested)
        {
            _ = await book.RequireAsync(requested, cancellationToken).ConfigureAwait(false);
        }

        var rows = await executor.ToListAsync(selection.Select(new CmmsAssetFilters()), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(x => x.Id).ToHashSet();
        var profileByAsset = (await profiles.ListAsync(x => ids.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var statuses = MaintenanceStatuses.Open;
        var open = (await orders.ListAsync(x => statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.AssetId)
            .ToDictionary(x => x.Key, x => x.Count());
        var byParent = rows.ToLookup(x => x.ParentAssetId is { } parent && ids.Contains(parent) ? parent : Guid.Empty);
        var visited = new HashSet<Guid>();

        CmmsAssetTreeNodeDto Node(ManagedAsset asset, int depth)
        {
            var profile = profileByAsset.GetValueOrDefault(asset.Id);
            _ = visited.Add(asset.Id);
            return new CmmsAssetTreeNodeDto
            {
                Id = asset.Id,
                ParentId = asset.ParentAssetId,
                Code = asset.AssetNumber,
                Name = asset.Name,
                AssetLevel = CmmsVocabulary.ToLevel(profile?.NodeType),
                OperationalStatus = CmmsVocabulary.ToStatus(profile?.OperationalStatus),
                Criticality = profile?.Criticality ?? QmcPlantVocabulary.DefaultCriticality,
                Depth = depth,
                OpenWorkOrders = open.GetValueOrDefault(asset.Id),
                Children = [.. byParent[asset.Id].Where(x => !visited.Contains(x.Id)).Select(x => Node(x, depth + 1))],
            };
        }

        if (request.RootId is not { } rootId)
        {
            return [.. byParent[Guid.Empty].Select(x => Node(x, 1))];
        }

        var depth = (await book.HierarchyAsync(cancellationToken).ConfigureAwait(false)).Chain(rootId).Count;
        return [.. rows.Where(x => x.Id == rootId).Select(x => Node(x, depth))];
    }
}
