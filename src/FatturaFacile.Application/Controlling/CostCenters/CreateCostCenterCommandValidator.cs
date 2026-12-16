// <copyright file="CreateCostCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Validates <see cref="CreateCostCenterCommand"/>.</summary>
public sealed class CreateCostCenterCommandValidator : AbstractValidator<CreateCostCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCostCenterCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public CreateCostCenterCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) => CostCenterRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => CostCenterRules.CheckLookupsAsync(failures, command, selfId: null, lookups, cancellationToken));
    }
}
