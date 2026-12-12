// <copyright file="CreateDockAppointmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Books a carrier slot on a dock door ("POST /api/v1/wms/dock-appointments").
/// </summary>
public sealed record CreateDockAppointmentCommand : ICommand<DockAppointmentDto>, ITransactionalRequest, IDockAppointmentBody
{
    /// <summary>Gets the door.</summary>
    public Optional<Guid?> DockDoorId { get; init; }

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
