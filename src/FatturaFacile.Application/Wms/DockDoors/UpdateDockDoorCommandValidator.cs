// <copyright file="UpdateDockDoorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Validates <see cref="UpdateDockDoorCommand"/>, worded like the Laravel "DockDoorRequest" of a PUT.
/// </summary>
public sealed class UpdateDockDoorCommandValidator : AbstractValidator<UpdateDockDoorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateDockDoorCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public UpdateDockDoorCommandValidator(DockDoorLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => DockDoorRules.Check(failures, default, command.Code, command.Name, command.Direction, command.Notes, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckUpdateAsync(failures, command.DockDoorId, command.Code, cancellationToken));
    }
}
