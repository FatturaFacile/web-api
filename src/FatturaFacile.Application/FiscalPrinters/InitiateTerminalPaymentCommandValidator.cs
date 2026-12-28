// <copyright file="InitiateTerminalPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates <see cref="InitiateTerminalPaymentCommand"/>.</summary>
public sealed class InitiateTerminalPaymentCommandValidator : AbstractValidator<InitiateTerminalPaymentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InitiateTerminalPaymentCommandValidator"/> class.</summary>
    public InitiateTerminalPaymentCommandValidator()
    {
        _ = RuleFor(c => c.FiscalDeviceId).NotEmpty().OverridePropertyName("fiscal_device_id");
        _ = RuleFor(c => c.Amount).NotNull().GreaterThan(0m).LessThanOrEqualTo(99_999_999m).PrecisionScale(10, 2, ignoreTrailingZeros: true).OverridePropertyName("amount");
        _ = RuleFor(c => c.Currency).Matches("^[A-Za-z]{3}$").When(c => c.Currency is not null).OverridePropertyName("currency");
    }
}
