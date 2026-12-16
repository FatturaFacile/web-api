// <copyright file="CreateCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Validates <see cref="CreateCenterCommand"/>.</summary>
public sealed class CreateCenterCommandValidator : AbstractValidator<CreateCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCenterCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateCenterCommandValidator(CenterLookups lookups)
    {
        this.Check((command, failures) => CenterRules.Check(failures, command, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => CenterRules.CheckLookupsAsync(failures, command, selfId: null, lookups, cancellationToken));
    }
}
