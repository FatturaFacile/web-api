// <copyright file="PushScaleReadingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="PushScaleReadingCommand"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="scale">The scale reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PushScaleReadingCommandHandler(IRepository<PackingStation> stations, PackingScaleReader scale, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<PushScaleReadingCommand, ScaleReadingDto>
{
    /// <inheritdoc />
    public Task<ScaleReadingDto> Handle(PushScaleReadingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScaleReadingDto> HandleCoreAsync(PushScaleReadingCommand command, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(command.PackingStationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PackingStationNotFound();
        if (!string.Equals(station.ScaleMode, WmsScaleModes.SerialBridge, StringComparison.Ordinal))
        {
            throw WmsErrors.ScaleNotBridge();
        }

        station.RecordScale(command.WeightKg.Value!.Value, clock.UtcNow);
        stations.Update(station);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await scale.ReadAsync(station, cancellationToken).ConfigureAwait(false);
    }
}
