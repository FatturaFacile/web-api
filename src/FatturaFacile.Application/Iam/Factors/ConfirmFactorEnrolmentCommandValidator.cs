// <copyright file="ConfirmFactorEnrolmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Validates <see cref="ConfirmFactorEnrolmentCommand"/>.
/// </summary>
public sealed class ConfirmFactorEnrolmentCommandValidator : AbstractValidator<ConfirmFactorEnrolmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmFactorEnrolmentCommandValidator"/> class.
    /// </summary>
    public ConfirmFactorEnrolmentCommandValidator()
    {
        _ = RuleFor(r => r.Method).Must(FactorMethods.IsCodeChannel).WithMessage("The method must be email or sms.").OverridePropertyName("method");
        _ = RuleFor(r => r.Code).NotEmpty().MaximumLength(16).OverridePropertyName("code");
    }
}
