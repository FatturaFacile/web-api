// <copyright file="CreateDockAppointmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Validates <see cref="CreateDockAppointmentCommand"/>, worded like the Laravel "DockAppointmentRequest".
/// </summary>
public sealed class CreateDockAppointmentCommandValidator : AbstractValidator<CreateDockAppointmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDockAppointmentCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateDockAppointmentCommandValidator(DockAppointmentLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => DockAppointmentRules.Check(failures, command, command.DockDoorId, creating: true));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await lookups.CheckDoorAsync(failures, command.DockDoorId, cancellationToken).ConfigureAwait(false);
            await lookups.CheckCrossDockAsync(failures, command.CrossDockOrderId, cancellationToken).ConfigureAwait(false);
        });
    }
}
