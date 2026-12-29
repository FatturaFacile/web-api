// <copyright file="CalculateNetSalaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Validates <see cref="CalculateNetSalaryQuery"/>.</summary>
public sealed class CalculateNetSalaryQueryValidator : NetSalaryInputValidator<CalculateNetSalaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateNetSalaryQueryValidator"/> class.</summary>
    public CalculateNetSalaryQueryValidator()
        : base(q => q.Input)
    {
    }
}
