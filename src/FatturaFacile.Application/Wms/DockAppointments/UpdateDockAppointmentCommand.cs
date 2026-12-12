// <copyright file="UpdateDockAppointmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Changes a scheduled dock appointment ("PUT /api/v1/wms/dock-appointments/{id}"): only the fields that are sent change and the door
/// never does.
/// </summary>
/// <param name="AppointmentId">The appointment.</param>
public sealed record UpdateDockAppointmentCommand(Guid AppointmentId) : ICommand<DockAppointmentDto>, ITransactionalRequest, IDockAppointmentBody
{
    /// <inheritdoc/>
    public Optional<string?> CarrierName { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Reference { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Direction { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> StartsAt { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> EndsAt { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CrossDockOrderId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
