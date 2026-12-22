// <copyright file="ListGelatoLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Handles <see cref="ListGelatoLotsQuery"/>.
/// </summary>
/// <param name="lots">The lots repository.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class ListGelatoLotsQueryHandler(
    IRepository<GelatoPasteurizationChurnLot> lots,
    IMapper mapper)
    : IRequestHandler<ListGelatoLotsQuery, IReadOnlyList<GelatoLotDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GelatoLotDto>> Handle(ListGelatoLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<GelatoLotDto>> HandleCoreAsync(ListGelatoLotsQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<GelatoPasteurizationChurnLot> filtered = await lots.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(request.Kind))
        {
            var kind = request.Kind.Trim();
            filtered = filtered.Where(l => string.Equals(l.Kind, kind, StringComparison.Ordinal));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            filtered = filtered.Where(l => string.Equals(l.Status, status, StringComparison.Ordinal));
        }

        return
        [
            .. filtered
                .OrderByDescending(l => l.StartedAt)
                .ThenByDescending(l => l.Id)
                .Take(200)
                .Select(mapper.Map<GelatoLotDto>),
        ];
    }
}
