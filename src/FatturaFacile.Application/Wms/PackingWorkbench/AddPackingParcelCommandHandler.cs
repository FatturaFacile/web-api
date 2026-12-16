// <copyright file="AddPackingParcelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="AddPackingParcelCommand"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="parcelService">The parcels.</param>
/// <param name="snapshots">The presenter of parcels.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddPackingParcelCommandHandler(PackingGuard guard, PackingParcelService parcelService, PackingSnapshotBuilder snapshots, IUnitOfWork unitOfWork)
    : IRequestHandler<AddPackingParcelCommand, ShipmentParcelDto>
{
    /// <inheritdoc />
    public Task<ShipmentParcelDto> Handle(AddPackingParcelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShipmentParcelDto> HandleCoreAsync(AddPackingParcelCommand command, CancellationToken cancellationToken)
    {
        var session = await guard.OpenSessionAsync(command.SessionId, cancellationToken).ConfigureAwait(false);
        var parcel = await parcelService.AddAsync(session, command.PackagingTypeCode.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await snapshots.ParcelAsync(parcel, cancellationToken).ConfigureAwait(false);
    }
}
