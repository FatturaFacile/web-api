// <copyright file="UpdateIndustrialCostCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Validates <see cref="UpdateIndustrialCostCenterCommand"/>.</summary>
public sealed class UpdateIndustrialCostCenterCommandValidator : AbstractValidator<UpdateIndustrialCostCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateIndustrialCostCenterCommandValidator"/> class.</summary>
    public UpdateIndustrialCostCenterCommandValidator()
    {
        this.Check((command, failures) => CostCenterRules.Check(failures, command, creating: false));
    }
}
