// <copyright file="SaveDriverValuesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Validates <see cref="SaveDriverValuesCommand"/>.</summary>
public sealed class SaveDriverValuesCommandValidator : AbstractValidator<SaveDriverValuesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveDriverValuesCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public SaveDriverValuesCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => DriverValueRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => DriverValueRules.CheckLookupsAsync(failures, command, lookups, cancellationToken));
    }
}
