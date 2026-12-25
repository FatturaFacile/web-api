// <copyright file="ListLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListLotsQuery"/>.</summary>
/// <param name="views">The perimeters.</param>
/// <param name="lotViews">The lots.</param>
public sealed class ListLotsQueryHandler(PerimeterViews views, GroupLotViews lotViews) : IRequestHandler<ListLotsQuery, IReadOnlyList<LotDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LotDto>> Handle(ListLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LotDto>> HandleCoreAsync(ListLotsQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await lotViews.LoadAsync(perimeter.Id, cancellationToken).ConfigureAwait(false);
        return await lotViews.ViewAsync(perimeter.Id, rows, cancellationToken).ConfigureAwait(false);
    }
}
