// <copyright file="GetPackingStationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="GetPackingStationQuery"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetPackingStationQueryHandler(IRepository<PackingStation> stations, PackingStationReader reader)
    : IRequestHandler<GetPackingStationQuery, PackingStationDto>
{
    /// <inheritdoc />
    public Task<PackingStationDto> Handle(GetPackingStationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingStationDto> HandleCoreAsync(GetPackingStationQuery request, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(request.PackingStationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PackingStationNotFound();
        return (await reader.PresentAsync([station], cancellationToken).ConfigureAwait(false))[0];
    }
}
