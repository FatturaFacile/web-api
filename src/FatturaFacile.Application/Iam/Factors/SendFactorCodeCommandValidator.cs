// <copyright file="SendFactorCodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Validates <see cref="SendFactorCodeCommand"/>.
/// </summary>
public sealed class SendFactorCodeCommandValidator : AbstractValidator<SendFactorCodeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SendFactorCodeCommandValidator"/> class.
    /// </summary>
    public SendFactorCodeCommandValidator()
    {
        _ = RuleFor(r => r.Method).Must(FactorMethods.IsCodeChannel).WithMessage("The method must be email or sms.").OverridePropertyName("method");
    }
}
