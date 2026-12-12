// <copyright file="DeleteDockAppointmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="DeleteDockAppointmentCommand"/> (Laravel "DockAppointmentController::destroy").
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDockAppointmentCommandHandler(IRepository<DockAppointment> appointments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDockAppointmentCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteDockAppointmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteDockAppointmentCommand command, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetByIdAsync(command.AppointmentId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockAppointmentNotFound();
        if (string.Equals(appointment.Status, WmsDockAppointmentStatuses.CheckedIn, StringComparison.Ordinal) || string.Equals(appointment.Status, WmsDockAppointmentStatuses.Completed, StringComparison.Ordinal))
        {
            throw WmsErrors.DockNotDeletable(appointment.Status);
        }

        appointments.Remove(appointment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
