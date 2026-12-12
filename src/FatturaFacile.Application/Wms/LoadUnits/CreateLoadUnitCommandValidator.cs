// <copyright file="CreateLoadUnitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Validates <see cref="CreateLoadUnitCommand"/>, worded like the Laravel "LoadUnitRequest".
/// </summary>
public sealed class CreateLoadUnitCommandValidator : AbstractValidator<CreateLoadUnitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateLoadUnitCommandValidator"/> class.
    /// </summary>
    /// <param name="lookups">The checks that need the database.</param>
    public CreateLoadUnitCommandValidator(LoadUnitLookups lookups)
    {
        ArgumentNullException.ThrowIfNull(lookups);
        this.Check((command, failures) => LoadUnitRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => lookups.CheckAsync(failures, command, cancellationToken));
    }
}
