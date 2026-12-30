// <copyright file="CalculateEmployerCostQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Validates <see cref="CalculateEmployerCostQuery"/>.</summary>
public sealed class CalculateEmployerCostQueryValidator : EmployerCostInputValidator<CalculateEmployerCostQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateEmployerCostQueryValidator"/> class.</summary>
    public CalculateEmployerCostQueryValidator()
        : base(q => q.Input)
    {
    }
}
