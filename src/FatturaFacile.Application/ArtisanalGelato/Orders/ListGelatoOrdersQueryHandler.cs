// <copyright file="ListGelatoOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Handles <see cref="ListGelatoOrdersQuery"/>.
/// </summary>
/// <param name="orders">The orders repository.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class ListGelatoOrdersQueryHandler(
    IRepository<GelatoOrder> orders,
    IMapper mapper)
    : IRequestHandler<ListGelatoOrdersQuery, IReadOnlyList<GelatoOrderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GelatoOrderDto>> Handle(ListGelatoOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GelatoOrderDto>> HandleCoreAsync(ListGelatoOrdersQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<GelatoOrder> filtered = await orders.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            filtered = filtered.Where(o => string.Equals(o.Status, status, StringComparison.Ordinal));
        }

        return
        [
            .. filtered
                .OrderBy(o => o.PickupAt ?? DateTime.MaxValue)
                .ThenBy(o => o.Id)
                .Take(300)
                .Select(mapper.Map<GelatoOrderDto>),
        ];
    }
}
