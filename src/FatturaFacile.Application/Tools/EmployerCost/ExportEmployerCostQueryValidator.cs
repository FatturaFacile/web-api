// <copyright file="ExportEmployerCostQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Validates <see cref="ExportEmployerCostQuery"/>.</summary>
public sealed class ExportEmployerCostQueryValidator : EmployerCostInputValidator<ExportEmployerCostQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportEmployerCostQueryValidator"/> class.</summary>
    public ExportEmployerCostQueryValidator()
        : base(q => q.Input)
    {
    }
}
