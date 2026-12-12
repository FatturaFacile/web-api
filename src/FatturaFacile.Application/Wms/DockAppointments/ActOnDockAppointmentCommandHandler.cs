// <copyright file="ActOnDockAppointmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="ActOnDockAppointmentCommand"/> (Laravel "DockAppointmentActionController"): check-in and cancellation need a
/// scheduled appointment, completion a checked-in one, and a no-show a scheduled one whose slot has started.
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="reader">The appointment presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActOnDockAppointmentCommandHandler(IRepository<DockAppointment> appointments, DockAppointmentReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ActOnDockAppointmentCommand, DockAppointmentDto>
{
    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(ActOnDockAppointmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Required(DockAppointmentAction action) =>
        action == DockAppointmentAction.Complete ? WmsDockAppointmentStatuses.CheckedIn : WmsDockAppointmentStatuses.Scheduled;

    private async Task<DockAppointmentDto> HandleCoreAsync(ActOnDockAppointmentCommand command, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetByIdAsync(command.AppointmentId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockAppointmentNotFound();
        var now = clock.UtcNow;
        if (command.Action == DockAppointmentAction.NoShow && appointment.StartsAt > now)
        {
            throw WmsErrors.DockNoShowTooEarly();
        }

        if (!string.Equals(appointment.Status, Required(command.Action), StringComparison.Ordinal))
        {
            throw WmsErrors.DockInvalidTransition(appointment.Status);
        }

        switch (command.Action)
        {
            case DockAppointmentAction.CheckIn:
                appointment.CheckIn(now);
                break;
            case DockAppointmentAction.Complete:
                appointment.Complete(now);
                break;
            case DockAppointmentAction.Cancel:
                appointment.Cancel();
                break;
            case DockAppointmentAction.NoShow:
                appointment.MarkNoShow();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), command.Action, "Unknown dock appointment action.");
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([appointment], cancellationToken).ConfigureAwait(false))[0];
    }
}
