// <copyright file="BillingInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Application.Tools.VcardQr;
using FluentValidation;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Validates the lengths and codes of an invoice or quote; missing data is reported when it is calculated.</summary>
public sealed class BillingInputValidator : AbstractValidator<BillingInput>
{
    private static readonly string[] Currencies = ["CHF", "EUR"];

    /// <summary>Initializes a new instance of the <see cref="BillingInputValidator"/> class.</summary>
    public BillingInputValidator()
    {
        _ = RuleFor(i => i.Currency).Must(c => c is not null && Currencies.Contains(c, StringComparer.Ordinal)).WithMessage("The currency must be CHF or EUR.").OverridePropertyName("currency");
        _ = RuleFor(i => i.Language).Must(ToolDocumentLanguages.IsKnown).WithMessage("The language is unknown.").OverridePropertyName("language");
        _ = RuleFor(i => i.SenderEmail).MaximumLength(120).OverridePropertyName("sender_email");
        _ = RuleFor(i => i.SenderPhone).MaximumLength(40).OverridePropertyName("sender_phone");
        _ = RuleFor(i => i.VatNumber).MaximumLength(40).OverridePropertyName("vat_number");
        _ = RuleFor(i => i.Iban).MaximumLength(42).OverridePropertyName("iban");
        _ = RuleFor(i => i.Number).MaximumLength(BillingLimits.NumberLength).OverridePropertyName("number");
        _ = RuleFor(i => i.TermDays).InclusiveBetween(0, BillingLimits.TermDays).OverridePropertyName("term_days");
        _ = RuleFor(i => i.Notes).MaximumLength(BillingLimits.NotesLength).OverridePropertyName("notes");
        _ = RuleFor(i => i.Reference).MaximumLength(40).OverridePropertyName("reference");
        _ = RuleFor(i => i.Logo)
            .Must(logo => string.IsNullOrEmpty(logo) || VcardLogo.TryParse(logo, out _))
            .WithMessage("The logo must be a JPEG image of at most 150 KB.")
            .OverridePropertyName("logo");
        _ = RuleFor(i => i.Lines!.Count).LessThanOrEqualTo(BillingLimits.Lines).When(i => i.Lines is not null).OverridePropertyName("lines");
        _ = RuleForEach(i => i.Lines).NotNull().SetValidator(new BillingLineValidator()).OverridePropertyName("lines");
        _ = RuleFor(i => i.Sender!).SetValidator(new PaymentSlipPartyValidator()).When(i => i.Sender is not null).OverridePropertyName("sender");
        _ = RuleFor(i => i.Customer!).SetValidator(new PaymentSlipPartyValidator()).When(i => i.Customer is not null).OverridePropertyName("customer");
    }
}
