// <copyright file="GetPackingStationScaleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="GetPackingStationScaleQuery"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="scale">The scale reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPackingStationScaleQueryHandler(IRepository<PackingStation> stations, PackingScaleReader scale, IUnitOfWork unitOfWork)
    : IRequestHandler<GetPackingStationScaleQuery, ScaleReadingDto>
{
    /// <inheritdoc />
    public Task<ScaleReadingDto> Handle(GetPackingStationScaleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScaleReadingDto> HandleCoreAsync(GetPackingStationScaleQuery request, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(request.PackingStationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PackingStationNotFound();
        var reading = await scale.ReadAsync(station, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return reading;
    }
}
