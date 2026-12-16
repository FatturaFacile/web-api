// <copyright file="DeletePackingStationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="DeletePackingStationCommand"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="sessions">The packing sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePackingStationCommandHandler(IRepository<PackingStation> stations, IRepository<PackingSession> sessions, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePackingStationCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeletePackingStationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePackingStationCommand command, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(command.PackingStationId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PackingStationNotFound();
        var stationId = station.Id;
        if (await sessions.AnyAsync(s => s.PackingStationId == stationId && (s.Status == WmsPackingSessionStatuses.Open || s.Status == WmsPackingSessionStatuses.Weighing), cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.PackingStationInUse();
        }

        stations.Remove(station);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
