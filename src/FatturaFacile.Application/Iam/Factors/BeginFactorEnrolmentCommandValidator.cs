// <copyright file="BeginFactorEnrolmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Validates <see cref="BeginFactorEnrolmentCommand"/>.
/// </summary>
public sealed class BeginFactorEnrolmentCommandValidator : AbstractValidator<BeginFactorEnrolmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BeginFactorEnrolmentCommandValidator"/> class.
    /// </summary>
    public BeginFactorEnrolmentCommandValidator()
    {
        _ = RuleFor(r => r.Method).Must(FactorMethods.IsCodeChannel).WithMessage("The method must be email or sms.").OverridePropertyName("method");
        _ = RuleFor(r => r.CurrentPassword).NotEmpty().MaximumLength(255).OverridePropertyName("current_password");
        _ = RuleFor(r => r.Phone)
            .NotEmpty()
            .Must(IsInternationalNumber)
            .WithMessage("The phone must be in international format, for example +41791234567.")
            .When(r => string.Equals(r.Method, FactorMethods.Sms, StringComparison.Ordinal))
            .OverridePropertyName("phone");
    }

    private static bool IsInternationalNumber(string? value) =>
        value is { Length: >= 8 and <= 16 } && value[0] == '+' && value[1] != '0' && value.Skip(1).All(char.IsAsciiDigit);
}
