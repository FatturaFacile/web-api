// <copyright file="GetPlantAssetTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="GetPlantAssetTreeQuery"/>.</summary>
/// <param name="selection">The selection.</param>
/// <param name="book">The book.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetPlantAssetTreeQueryHandler(PlantAssetSelection selection, PlantAssetBook book, IQueryExecutor executor)
    : IRequestHandler<GetPlantAssetTreeQuery, IReadOnlyList<PlantAssetDto>>
{
    private const int Limit = 2000;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PlantAssetDto>> Handle(GetPlantAssetTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PlantAssetDto Nest(PlantAssetDto node, ILookup<Guid, PlantAssetDto> children, HashSet<Guid> visited)
    {
        var own = children[node.AssetId].Where(x => visited.Add(x.AssetId)).Select(x => Nest(x, children, visited)).ToList();
        return own.Count == 0 ? node : node with { Children = own };
    }

    private async Task<IReadOnlyList<PlantAssetDto>> HandleCoreAsync(GetPlantAssetTreeQuery request, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(selection.Select(request.Filters).Take(Limit), cancellationToken).ConfigureAwait(false);
        var described = await book.DescribeAsync(rows, cancellationToken).ConfigureAwait(false);
        var ids = described.Select(x => x.AssetId).ToHashSet();
        var children = described.Where(x => x.ParentAssetId is { } parent && ids.Contains(parent)).ToLookup(x => x.ParentAssetId!.Value);
        var visited = new HashSet<Guid>();
        return [.. described.Where(x => x.ParentAssetId is not { } parent || !ids.Contains(parent)).Select(x => Nest(x, children, visited))];
    }
}
