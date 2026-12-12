// <copyright file="CreateDockAppointmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="CreateDockAppointmentCommand"/> (Laravel "DockAppointmentController::store").
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="scheduler">The booking rules.</param>
/// <param name="reader">The appointment presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateDockAppointmentCommandHandler(
    IRepository<DockAppointment> appointments,
    DockAppointmentScheduler scheduler,
    DockAppointmentReader reader,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDockAppointmentCommand, DockAppointmentDto>
{
    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(CreateDockAppointmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(CreateDockAppointmentCommand command, CancellationToken cancellationToken)
    {
        var slot = new DockAppointmentSlot
        {
            CarrierName = command.CarrierName.Value!,
            Reference = command.Reference.Value,
            Direction = command.Direction.Value!,
            StartsAt = command.StartsAt.Value!.Value,
            EndsAt = command.EndsAt.Value!.Value,
            CrossDockOrderId = command.CrossDockOrderId.Value,
            Notes = command.Notes.Value,
        };
        var door = await scheduler.EnsureBookableAsync(command.DockDoorId.Value!.Value, slot, ignored: null, cancellationToken).ConfigureAwait(false);
        var appointment = new DockAppointment(door.Id, door.WarehouseId, slot);
        appointment.AssignTenant(tenants.TenantId);
        await appointments.AddAsync(appointment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([appointment], cancellationToken).ConfigureAwait(false))[0];
    }
}
