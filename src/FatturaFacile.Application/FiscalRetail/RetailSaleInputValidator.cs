// <copyright file="RetailSaleInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of a retail sale.</summary>
public sealed class RetailSaleInputValidator : AbstractValidator<RetailSaleInput>
{
    private const int MaxLines = 500;
    private const int MaxPayments = 10;

    /// <summary>Initializes a new instance of the <see cref="RetailSaleInputValidator"/> class.</summary>
    public RetailSaleInputValidator()
    {
        _ = RuleFor(s => s.PosSessionId).NotEmpty().OverridePropertyName("pos_session_id");
        _ = RuleFor(s => s.OfflineReceiptNumber).MaximumLength(50).OverridePropertyName("offline_receipt_number");
        _ = RuleFor(s => s.Items).NotEmpty().Must(i => i is null || i.Count <= MaxLines).OverridePropertyName("items");
        _ = RuleForEach(s => s.Items).SetValidator(new RetailTicketItemInputValidator()).OverridePropertyName("items");

        // A till sale always refers to a catalogue product.
        _ = RuleFor(s => s.Items).Must(i => i?.All(x => x.ProductId is not null) != false).OverridePropertyName("items");
        _ = RuleFor(s => s.Payments).Must(p => p is null || p.Count <= MaxPayments).OverridePropertyName("payments");
        _ = RuleForEach(s => s.Payments).SetValidator(new RetailTicketPaymentInputValidator()).OverridePropertyName("payments");
    }
}
