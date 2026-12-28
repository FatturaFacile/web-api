// <copyright file="GetAreaOccupancyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="GetAreaOccupancyQuery"/>.</summary>
/// <param name="areas">The areas.</param>
/// <param name="presences">The presences.</param>
public sealed class GetAreaOccupancyQueryHandler(
    IRepository<AssociationAccessArea> areas,
    IRepository<AssociationAreaPresence> presences)
    : IRequestHandler<GetAreaOccupancyQuery, AreaOccupancyDto>
{
    /// <inheritdoc/>
    public Task<AreaOccupancyDto> Handle(GetAreaOccupancyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AreaOccupancyDto> HandleCoreAsync(GetAreaOccupancyQuery request, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(request.AreaId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Access area not found.");
        var inside = await presences.ListAsync(p => p.AreaId == area.Id && p.LeftAt == null, cancellationToken).ConfigureAwait(false);
        return new AreaOccupancyDto(inside.Count, area.Capacity);
    }
}
