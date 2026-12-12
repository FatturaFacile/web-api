// <copyright file="DeleteDockDoorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="DeleteDockDoorCommand"/> (Laravel "DockDoorController::destroy"): a door that still has scheduled or checked-in
/// appointments cannot be deleted. Doors of open cross-dock orders are kept too.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="appointments">The dock appointments.</param>
/// <param name="crossDocks">The cross-dock orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDockDoorCommandHandler(IRepository<DockDoor> doors, IRepository<DockAppointment> appointments, IRepository<CrossDockOrder> crossDocks, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDockDoorCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteDockDoorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteDockDoorCommand command, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(command.DockDoorId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockDoorNotFound();
        var doorId = door.Id;
        if (await appointments.AnyAsync(
                a => a.DockDoorId == doorId && (a.Status == WmsDockAppointmentStatuses.Scheduled || a.Status == WmsDockAppointmentStatuses.CheckedIn),
                cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.DockDoorInUse();
        }

        if (await crossDocks.AnyAsync(
                o => (o.Status == WmsCrossDockStatuses.Planned || o.Status == WmsCrossDockStatuses.Received) && (o.InboundDoorId == doorId || o.OutboundDoorId == doorId),
                cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.DockDoorInUse();
        }

        doors.Remove(door);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
