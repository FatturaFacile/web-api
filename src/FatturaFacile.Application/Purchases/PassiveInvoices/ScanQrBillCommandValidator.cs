// <copyright file="ScanQrBillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Validates <see cref="ScanQrBillCommand"/> with the inline rules of Laravel "PurchasesController::scanQrBill".
/// </summary>
public sealed class ScanQrBillCommandValidator : AbstractValidator<ScanQrBillCommand>
{
    private const decimal MinimumRate = 0.000001m;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScanQrBillCommandValidator"/> class.
    /// </summary>
    public ScanQrBillCommandValidator()
    {
        _ = RuleFor(c => c.QrPayload)
            .NotEmpty()
            .WithMessage("The qr payload field is required.")
            .OverridePropertyName("qr_payload");
        _ = RuleFor(c => c.TotalTax)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("The total tax field must be at least 0.")
            .When(c => c.TotalTax is not null)
            .OverridePropertyName("total_tax");
        _ = RuleFor(c => c.ExchangeRate)
            .GreaterThanOrEqualTo(MinimumRate)
            .WithMessage("The exchange rate field must be at least 0.000001.")
            .When(c => c.ExchangeRate is not null)
            .OverridePropertyName("exchange_rate");
    }
}
