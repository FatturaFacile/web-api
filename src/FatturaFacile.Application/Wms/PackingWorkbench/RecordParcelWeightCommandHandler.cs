// <copyright file="RecordParcelWeightCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="RecordParcelWeightCommand"/>.</summary>
/// <param name="guard">The loader of parcels.</param>
/// <param name="parcelService">The parcels.</param>
/// <param name="snapshots">The presenter of parcels.</param>
public sealed class RecordParcelWeightCommandHandler(PackingGuard guard, PackingParcelService parcelService, PackingSnapshotBuilder snapshots)
    : IRequestHandler<RecordParcelWeightCommand, ShipmentParcelDto>
{
    /// <inheritdoc />
    public Task<ShipmentParcelDto> Handle(RecordParcelWeightCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentParcelDto> HandleCoreAsync(RecordParcelWeightCommand command, CancellationToken cancellationToken)
    {
        var (parcel, session) = await guard.OpenParcelAsync(command.ParcelId, cancellationToken).ConfigureAwait(false);
        await parcelService.WeighAsync(parcel, session, command.WeightKg.Value, command.Source.Value!, cancellationToken).ConfigureAwait(false);
        return await snapshots.ParcelAsync(parcel, cancellationToken).ConfigureAwait(false);
    }
}
