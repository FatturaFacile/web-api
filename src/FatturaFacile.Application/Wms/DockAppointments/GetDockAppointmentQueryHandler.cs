// <copyright file="GetDockAppointmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="GetDockAppointmentQuery"/> (Laravel "DockAppointmentController::show").
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="reader">The appointment presenter.</param>
public sealed class GetDockAppointmentQueryHandler(IRepository<DockAppointment> appointments, DockAppointmentReader reader)
    : IRequestHandler<GetDockAppointmentQuery, DockAppointmentDto>
{
    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(GetDockAppointmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(GetDockAppointmentQuery request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetByIdAsync(request.AppointmentId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockAppointmentNotFound();
        return (await reader.PresentAsync([appointment], cancellationToken).ConfigureAwait(false))[0];
    }
}
