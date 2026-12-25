// <copyright file="GetOwnershipTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetOwnershipTreeQuery"/>.</summary>
/// <param name="views">The views.</param>
/// <param name="nodeViews">The nodeViews.</param>
public sealed class GetOwnershipTreeQueryHandler(PerimeterViews views, OwnershipNodeViews nodeViews)
    : IRequestHandler<GetOwnershipTreeQuery, OwnershipTreeDto>
{
    /// <inheritdoc/>
    public Task<OwnershipTreeDto> Handle(GetOwnershipTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OwnershipTreeDto> HandleCoreAsync(GetOwnershipTreeQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await nodeViews.RowsAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
        var tree = new OwnershipTree(rows);
        var presented = await nodeViews.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        return new OwnershipTreeDto { Roots = tree.Build(presented), Issues = tree.Issues() };
    }
}
