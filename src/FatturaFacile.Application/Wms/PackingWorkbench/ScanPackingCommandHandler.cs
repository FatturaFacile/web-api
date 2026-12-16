// <copyright file="ScanPackingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="ScanPackingCommand"/>.</summary>
/// <param name="stations">The packing stations.</param>
/// <param name="opener">The session opener.</param>
/// <param name="snapshots">The presenter of sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ScanPackingCommandHandler(IRepository<PackingStation> stations, PackingSessionOpener opener, PackingSnapshotBuilder snapshots, IUnitOfWork unitOfWork)
    : IRequestHandler<ScanPackingCommand, PackingSessionDto>
{
    /// <inheritdoc />
    public Task<PackingSessionDto> Handle(ScanPackingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingSessionDto> HandleCoreAsync(ScanPackingCommand command, CancellationToken cancellationToken)
    {
        var station = await stations.GetByIdAsync(command.StationId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingStationNotFound();
        var (session, via, created) = await opener.OpenAsync(station, command.Barcode.Value!, cancellationToken).ConfigureAwait(false);
        if (created)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await snapshots.DetailAsync(session, via, cancellationToken).ConfigureAwait(false);
    }
}
