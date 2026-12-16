// <copyright file="CartonizePackingSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="CartonizePackingSessionCommand"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="cartonizer">The cartonization.</param>
/// <param name="snapshots">The presenter of parcels.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CartonizePackingSessionCommandHandler(PackingGuard guard, PackingCartonizer cartonizer, PackingSnapshotBuilder snapshots, IUnitOfWork unitOfWork)
    : IRequestHandler<CartonizePackingSessionCommand, CartonizeResultDto>
{
    /// <inheritdoc />
    public Task<CartonizeResultDto> Handle(CartonizePackingSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CartonizeResultDto> HandleCoreAsync(CartonizePackingSessionCommand command, CancellationToken cancellationToken)
    {
        var session = await guard.OpenSessionAsync(command.SessionId, cancellationToken).ConfigureAwait(false);
        var apply = command.Apply.Value ?? false;
        var (plan, created) = await cartonizer.RunAsync(session, apply, command.ReplaceOpen.Value ?? false, command.CartonCodes.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var parcels = new List<ShipmentParcelDto>(created.Count);
        foreach (var parcel in created)
        {
            parcels.Add(await snapshots.ParcelAsync(parcel, cancellationToken).ConfigureAwait(false));
        }

        return new CartonizeResultDto(apply, plan, parcels);
    }
}
