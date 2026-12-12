// <copyright file="CreateDockDoorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Validates <see cref="CreateDockDoorCommand"/>, worded like the Laravel "DockDoorRequest".
/// </summary>
public sealed class CreateDockDoorCommandValidator : AbstractValidator<CreateDockDoorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateDockDoorCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateDockDoorCommandValidator(DockDoorLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => DockDoorRules.Check(failures, command.WarehouseId, command.Code, command.Name, command.Direction, command.Notes, creating: true));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckCreateAsync(failures, command.WarehouseId, command.Code, cancellationToken));
    }
}
