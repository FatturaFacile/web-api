// <copyright file="UpdateCostCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Validates <see cref="UpdateCostCenterCommand"/>.</summary>
public sealed class UpdateCostCenterCommandValidator : AbstractValidator<UpdateCostCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCostCenterCommandValidator"/> class.</summary>
    /// <param name="lookups">The database checks.</param>
    public UpdateCostCenterCommandValidator(ControllingLookups lookups)
    {
        this.Check((command, failures) => CostCenterRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => CostCenterRules.CheckLookupsAsync(failures, command, command.Id, lookups, cancellationToken));
    }
}
