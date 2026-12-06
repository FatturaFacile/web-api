// <copyright file="RemoveFactorCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Validates <see cref="RemoveFactorCommand"/>.
/// </summary>
public sealed class RemoveFactorCommandValidator : AbstractValidator<RemoveFactorCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RemoveFactorCommandValidator"/> class.
    /// </summary>
    public RemoveFactorCommandValidator()
    {
        _ = RuleFor(r => r.Method).Must(FactorMethods.IsCodeChannel).WithMessage("The method must be email or sms.").OverridePropertyName("method");
        _ = RuleFor(r => r.Code)
            .NotEmpty()
            .When(r => string.IsNullOrWhiteSpace(r.RecoveryCode) && string.IsNullOrWhiteSpace(r.EmailCode) && string.IsNullOrWhiteSpace(r.SmsCode))
            .WithMessage("The code field is required when no other answer is present.")
            .OverridePropertyName("code");
        _ = RuleFor(r => r.Code).MaximumLength(16).OverridePropertyName("code");
        _ = RuleFor(r => r.RecoveryCode).MaximumLength(32).OverridePropertyName("recovery_code");
        _ = RuleFor(r => r.EmailCode).MaximumLength(16).OverridePropertyName("email_code");
        _ = RuleFor(r => r.SmsCode).MaximumLength(16).OverridePropertyName("sms_code");
    }
}
