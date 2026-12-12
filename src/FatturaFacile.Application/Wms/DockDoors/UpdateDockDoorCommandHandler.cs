// <copyright file="UpdateDockDoorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="UpdateDockDoorCommand"/> (Laravel "DockDoorController::update"): a door cannot change to a direction that live
/// appointments of the other direction cannot use.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="appointments">The dock appointments.</param>
/// <param name="reader">The door presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateDockDoorCommandHandler(IRepository<DockDoor> doors, IRepository<DockAppointment> appointments, DockDoorReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDockDoorCommand, DockDoorDto>
{
    /// <inheritdoc/>
    public Task<DockDoorDto> Handle(UpdateDockDoorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockDoorDto> HandleCoreAsync(UpdateDockDoorCommand command, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(command.DockDoorId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockDoorNotFound();
        var direction = command.Direction.Value ?? door.Direction;
        if (!string.Equals(direction, door.Direction, StringComparison.Ordinal) && !string.Equals(direction, WmsDockDirections.Both, StringComparison.Ordinal))
        {
            var doorId = door.Id;
            if (await appointments.AnyAsync(
                    a => a.DockDoorId == doorId
                        && (a.Status == WmsDockAppointmentStatuses.Scheduled || a.Status == WmsDockAppointmentStatuses.CheckedIn)
                        && a.Direction != direction,
                    cancellationToken).ConfigureAwait(false))
            {
                throw WmsErrors.DockDirectionInUse();
            }
        }

        door.Change(
            command.Code.Value ?? door.Code,
            command.Name.HasValue ? command.Name.Value : door.Name,
            direction,
            command.IsActive.Value ?? door.IsActive,
            command.Notes.HasValue ? command.Notes.Value : door.Notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([door], cancellationToken).ConfigureAwait(false))[0];
    }
}
