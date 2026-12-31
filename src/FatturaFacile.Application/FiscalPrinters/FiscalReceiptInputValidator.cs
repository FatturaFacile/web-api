// <copyright file="FiscalReceiptInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The rules of a sale request.</summary>
public sealed class FiscalReceiptInputValidator : AbstractValidator<FiscalReceiptInput>
{
    /// <summary>Initializes a new instance of the <see cref="FiscalReceiptInputValidator"/> class.</summary>
    public FiscalReceiptInputValidator()
    {
        _ = RuleFor(c => c.FiscalDeviceId).NotEmpty().OverridePropertyName("fiscal_device_id");
        _ = RuleFor(c => c.Lines).Must((c, v) => c.PosOrderId is not null || v is { Count: > 0 and <= 200 }).OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).SetValidator(new ReceiptLineInputValidator()).OverridePropertyName("lines");
        _ = RuleFor(c => c.CashAmount).InclusiveBetween(0m, 99_999_999m).OverridePropertyName("cash_amount");
        _ = RuleFor(c => c.ElectronicAmount).InclusiveBetween(0m, 99_999_999m).OverridePropertyName("electronic_amount");
        _ = RuleFor(c => c.LotteryCode).MaximumLength(20).OverridePropertyName("lottery_code");
        _ = RuleFor(c => c.CustomerTaxId).MaximumLength(20).OverridePropertyName("customer_tax_id");
    }
}
