// <copyright file="ExportNetSalaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Validates <see cref="ExportNetSalaryQuery"/>.</summary>
public sealed class ExportNetSalaryQueryValidator : NetSalaryInputValidator<ExportNetSalaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportNetSalaryQueryValidator"/> class.</summary>
    public ExportNetSalaryQueryValidator()
        : base(q => q.Input)
    {
    }
}
