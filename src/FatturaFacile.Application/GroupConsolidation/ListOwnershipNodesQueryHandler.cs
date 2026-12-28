// <copyright file="ListOwnershipNodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListOwnershipNodesQuery"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="nodeViews">The nodeViews.</param>
public sealed class ListOwnershipNodesQueryHandler(PerimeterViews views, OwnershipNodeViews nodeViews)
    : IRequestHandler<ListOwnershipNodesQuery, IReadOnlyList<NodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NodeDto>> Handle(ListOwnershipNodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<NodeDto>> HandleCoreAsync(ListOwnershipNodesQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        return await nodeViews.ListAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
    }
}
