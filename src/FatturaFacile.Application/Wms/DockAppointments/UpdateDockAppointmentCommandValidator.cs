// <copyright file="UpdateDockAppointmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Validates <see cref="UpdateDockAppointmentCommand"/>, worded like the Laravel "DockAppointmentRequest" of a PUT.
/// </summary>
public sealed class UpdateDockAppointmentCommandValidator : AbstractValidator<UpdateDockAppointmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateDockAppointmentCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateDockAppointmentCommandValidator(DockAppointmentLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => DockAppointmentRules.Check(failures, command, default, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCrossDockAsync(failures, command.CrossDockOrderId, cancellationToken));
    }
}
