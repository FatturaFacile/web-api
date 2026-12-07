// <copyright file="PayTaxSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Validates <see cref="PayTaxSettlementCommand"/> (Laravel "PayTaxSettlementRequest"): the payment date is required.
/// </summary>
public sealed class PayTaxSettlementCommandValidator : AbstractValidator<PayTaxSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PayTaxSettlementCommandValidator"/> class.
    /// </summary>
    public PayTaxSettlementCommandValidator()
    {
        _ = RuleFor(c => c.PaymentDate)
            .NotNull()
            .WithMessage("The payment date field is required.")
            .OverridePropertyName("payment_date");
    }
}
