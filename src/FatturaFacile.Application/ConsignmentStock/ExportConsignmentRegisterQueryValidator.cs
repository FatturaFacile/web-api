// <copyright file="ExportConsignmentRegisterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Validates <see cref="ExportConsignmentRegisterQuery"/>.
/// </summary>
public sealed class ExportConsignmentRegisterQueryValidator : AbstractValidator<ExportConsignmentRegisterQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportConsignmentRegisterQueryValidator"/> class.
    /// </summary>
    public ExportConsignmentRegisterQueryValidator()
    {
        _ = RuleFor(q => q.Format).Must(v => string.IsNullOrEmpty(v) || string.Equals(v, "csv", StringComparison.Ordinal) || string.Equals(v, "pdf", StringComparison.Ordinal)).OverridePropertyName("format").WithMessage("The selected format is invalid.");
    }
}
