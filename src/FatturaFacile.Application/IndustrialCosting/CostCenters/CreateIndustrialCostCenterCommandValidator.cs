// <copyright file="CreateIndustrialCostCenterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.IndustrialCosting.CostCenters;

/// <summary>Validates <see cref="CreateIndustrialCostCenterCommand"/>.</summary>
public sealed class CreateIndustrialCostCenterCommandValidator : AbstractValidator<CreateIndustrialCostCenterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateIndustrialCostCenterCommandValidator"/> class.</summary>
    public CreateIndustrialCostCenterCommandValidator()
    {
        this.Check((command, failures) => CostCenterRules.Check(failures, command, creating: true));
    }
}
