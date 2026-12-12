// <copyright file="UpdateDockAppointmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="UpdateDockAppointmentCommand"/> (Laravel "DockAppointmentController::update"): only a scheduled appointment can
/// change, and the new slot is checked against the other appointments of the door.
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="scheduler">The booking rules.</param>
/// <param name="reader">The appointment presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateDockAppointmentCommandHandler(
    IRepository<DockAppointment> appointments,
    DockAppointmentScheduler scheduler,
    DockAppointmentReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDockAppointmentCommand, DockAppointmentDto>
{
    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(UpdateDockAppointmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(UpdateDockAppointmentCommand command, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetByIdAsync(command.AppointmentId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockAppointmentNotFound();
        if (!string.Equals(appointment.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal))
        {
            throw WmsErrors.DockNotEditable(appointment.Status);
        }

        var slot = new DockAppointmentSlot
        {
            CarrierName = command.CarrierName.Value ?? appointment.CarrierName,
            Reference = command.Reference.HasValue ? command.Reference.Value : appointment.Reference,
            Direction = command.Direction.Value ?? appointment.Direction,
            StartsAt = command.StartsAt.Value ?? appointment.StartsAt,
            EndsAt = command.EndsAt.Value ?? appointment.EndsAt,
            CrossDockOrderId = command.CrossDockOrderId.HasValue ? command.CrossDockOrderId.Value : appointment.CrossDockOrderId,
            Notes = command.Notes.HasValue ? command.Notes.Value : appointment.Notes,
        };
        _ = await scheduler.EnsureBookableAsync(appointment.DockDoorId, slot, appointment.Id, cancellationToken).ConfigureAwait(false);
        appointment.Reschedule(slot);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([appointment], cancellationToken).ConfigureAwait(false))[0];
    }
}
