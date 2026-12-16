// <copyright file="UpdateCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Validates <see cref="UpdateCenterCommand"/>.</summary>
public sealed class UpdateCenterCommandValidator : AbstractValidator<UpdateCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCenterCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateCenterCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => CenterRules.Check(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => CenterRules.CheckLookupsAsync(failures, command, command.Id, lookups, cancellationToken));
    }
}
