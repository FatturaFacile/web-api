// <copyright file="PaymentSlipInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Validates the lengths and codes of a payment slip; the banking rules are reported when it is built.</summary>
public sealed class PaymentSlipInputValidator : AbstractValidator<PaymentSlipInput>
{
    private static readonly string[] Currencies = ["CHF", "EUR"];
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="PaymentSlipInputValidator"/> class.</summary>
    public PaymentSlipInputValidator()
    {
        _ = RuleFor(s => s.Currency).Must(c => c is not null && Currencies.Contains(c, StringComparer.Ordinal)).WithMessage("The currency must be CHF or EUR.").OverridePropertyName("currency");
        _ = RuleFor(s => s.Language).Must(l => l is null || Languages.Contains(l, StringComparer.Ordinal)).WithMessage("The language is unknown.").OverridePropertyName("language");
        _ = RuleFor(s => s.Iban).MaximumLength(42).OverridePropertyName("iban");
        _ = RuleFor(s => s.Message).MaximumLength(140).OverridePropertyName("message");
        _ = RuleFor(s => s.Reference).MaximumLength(40).OverridePropertyName("reference");
        _ = RuleFor(s => s.AutoReference)
            .Must(r => r is null || (r.Length <= 26 && r.All(char.IsAsciiDigit)))
            .WithMessage("The automatic reference must be at most 26 digits.")
            .OverridePropertyName("auto_reference");
        _ = RuleFor(s => s.Creditor!).SetValidator(new PaymentSlipPartyValidator()).When(s => s.Creditor is not null).OverridePropertyName("creditor");
        _ = RuleFor(s => s.Debtor!).SetValidator(new PaymentSlipPartyValidator()).When(s => s.Debtor is not null).OverridePropertyName("debtor");
    }
}
