// <copyright file="CancelPackingSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="CancelPackingSessionCommand"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcel records.</param>
/// <param name="parcelService">The parcels.</param>
/// <param name="snapshots">The presenter of sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelPackingSessionCommandHandler(
    PackingGuard guard,
    IRepository<PackingSession> sessions,
    IRepository<ShipmentParcel> parcels,
    PackingParcelService parcelService,
    PackingSnapshotBuilder snapshots,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
    : IRequestHandler<CancelPackingSessionCommand, PackingSessionDto>
{
    /// <inheritdoc />
    public Task<PackingSessionDto> Handle(CancelPackingSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingSessionDto> HandleCoreAsync(CancelPackingSessionCommand command, CancellationToken cancellationToken)
    {
        var session = await guard.OpenSessionAsync(command.SessionId, cancellationToken).ConfigureAwait(false);
        var sessionId = session.Id;
        foreach (var parcel in await parcels.ListAsync(p => p.PackingSessionId == sessionId, cancellationToken).ConfigureAwait(false))
        {
            await parcelService.RemoveWithContentAsync(parcel, cancellationToken).ConfigureAwait(false);
        }

        session.Cancel(clock.UtcNow);
        sessions.Update(session);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await snapshots.DetailAsync(session, resolvedVia: null, cancellationToken).ConfigureAwait(false);
    }
}
