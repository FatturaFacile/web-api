// <copyright file="PayWithholdingSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Validates <see cref="PayWithholdingSettlementCommand"/> (Laravel "PayTaxSettlementRequest"): the payment date is required.
/// </summary>
public sealed class PayWithholdingSettlementCommandValidator : AbstractValidator<PayWithholdingSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayWithholdingSettlementCommandValidator"/> class.
    /// </summary>
    public PayWithholdingSettlementCommandValidator()
    {
        _ = RuleFor(c => c.PaymentDate)
            .NotNull()
            .WithMessage("The payment date field is required.")
            .OverridePropertyName("payment_date");
    }
}
