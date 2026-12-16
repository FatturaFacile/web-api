// <copyright file="ClosePackingParcelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="ClosePackingParcelCommand"/>.</summary>
/// <param name="guard">The loader of parcels.</param>
/// <param name="parcelService">The parcels.</param>
/// <param name="snapshots">The presenter of parcels.</param>
public sealed class ClosePackingParcelCommandHandler(PackingGuard guard, PackingParcelService parcelService, PackingSnapshotBuilder snapshots)
    : IRequestHandler<ClosePackingParcelCommand, ShipmentParcelDto>
{
    /// <inheritdoc />
    public Task<ShipmentParcelDto> Handle(ClosePackingParcelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentParcelDto> HandleCoreAsync(ClosePackingParcelCommand command, CancellationToken cancellationToken)
    {
        var (parcel, session) = await guard.OpenParcelAsync(command.ParcelId, cancellationToken).ConfigureAwait(false);
        await parcelService.CloseAsync(parcel, session, command.LabelFormat.Value, cancellationToken).ConfigureAwait(false);
        return await snapshots.ParcelAsync(parcel, cancellationToken).ConfigureAwait(false);
    }
}
