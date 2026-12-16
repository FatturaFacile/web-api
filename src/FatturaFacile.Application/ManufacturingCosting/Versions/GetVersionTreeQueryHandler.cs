// <copyright file="GetVersionTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ManufacturingCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Handles <see cref="GetVersionTreeQuery"/>.</summary>
/// <param name="store">The versions.</param>
/// <param name="nodes">The tree nodes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetVersionTreeQueryHandler(RollupVersionStore store, IRepository<StandardCostRollupNode> nodes, IMapper mapper)
    : IRequestHandler<GetVersionTreeQuery, IReadOnlyList<RollupNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RollupNodeDto>> Handle(GetVersionTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RollupNodeDto>> HandleCoreAsync(GetVersionTreeQuery request, CancellationToken cancellationToken)
    {
        var version = await store.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var root = string.IsNullOrEmpty(request.RootItemId) ? version.RootItemIds.FirstOrDefault() : Guid.Parse(request.RootItemId);
        var rows = await nodes.ListAsync(n => n.RollupVersionId == request.Id && n.RootItemId == root, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(n => n.Sequence).Select(mapper.Map<RollupNodeDto>)];
    }
}
