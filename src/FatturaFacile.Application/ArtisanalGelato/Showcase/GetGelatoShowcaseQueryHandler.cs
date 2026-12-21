// <copyright file="GetGelatoShowcaseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Handles <see cref="GetGelatoShowcaseQuery"/>.
/// </summary>
/// <param name="flavors">The showcase active flavors repository.</param>
public sealed class GetGelatoShowcaseQueryHandler(IRepository<GelatoShowcaseActiveFlavor> flavors)
    : IRequestHandler<GetGelatoShowcaseQuery, GelatoShowcaseDto>
{
    /// <inheritdoc/>
    public Task<GelatoShowcaseDto> Handle(GetGelatoShowcaseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoShowcaseDto> HandleCoreAsync(GetGelatoShowcaseQuery request, CancellationToken cancellationToken)
    {
        var active = await flavors.ListAsync(
            f => f.LocationKey == request.LocationKey && f.IsActive,
            cancellationToken).ConfigureAwait(false);

        return new GelatoShowcaseDto
        {
            LocationKey = request.LocationKey,
            Slots =
            [
                .. active
                    .OrderBy(f => f.SlotNumber)
                    .Select(f => new GelatoShowcaseSlotDto
                    {
                        SlotNumber = f.SlotNumber,
                        RecipeId = f.RecipeId,
                    }),
            ],
        };
    }
}
