// <copyright file="CreateDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Validates <see cref="CreateDriverCommand"/>.</summary>
public sealed class CreateDriverCommandValidator : AbstractValidator<CreateDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDriverCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateDriverCommandValidator(DriverLookups lookups)
    {
        this.Check((command, failures) => DriverRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => DriverRules.CheckLookupsAsync(failures, command, exceptId: null, lookups, cancellationToken));
    }
}
