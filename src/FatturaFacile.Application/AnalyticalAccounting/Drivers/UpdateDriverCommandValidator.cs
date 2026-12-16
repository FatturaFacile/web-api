// <copyright file="UpdateDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Validates <see cref="UpdateDriverCommand"/>.</summary>
public sealed class UpdateDriverCommandValidator : AbstractValidator<UpdateDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDriverCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateDriverCommandValidator(DriverLookups lookups)
    {
        this.Check((command, failures) => DriverRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => DriverRules.CheckLookupsAsync(failures, command, command.Id, lookups, cancellationToken));
    }
}
