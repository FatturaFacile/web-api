// <copyright file="SimulateServiceLevelsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The simulate service levels query validator.</summary>
public sealed class SimulateServiceLevelsQueryValidator : AbstractValidator<SimulateServiceLevelsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateServiceLevelsQueryValidator"/> class.</summary>
    public SimulateServiceLevelsQueryValidator()
    {
        _ = RuleFor(q => q.ServiceLevels).NotEmpty();
        _ = RuleFor(q => q.ServiceLevels).Must(ServiceLevelRules.Valid).WithMessage("Service levels are given per quadrant, between 50 and 99.99.");
    }
}
