// <copyright file="GeneratePayrollCertificatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="GeneratePayrollCertificatesCommand"/>.</summary>
public sealed class GeneratePayrollCertificatesCommandValidator : AbstractValidator<GeneratePayrollCertificatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GeneratePayrollCertificatesCommandValidator"/> class.</summary>
    public GeneratePayrollCertificatesCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => PayrollPeriodRules.CheckYear(command.Year.Value, context));
    }
}
