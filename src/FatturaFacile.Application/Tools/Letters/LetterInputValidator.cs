// <copyright file="LetterInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Application.Tools.VcardQr;
using FluentValidation;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Validates the lengths and codes of a letter; missing data is reported when it is checked.</summary>
public sealed class LetterInputValidator : AbstractValidator<LetterInput>
{
    /// <summary>Initializes a new instance of the <see cref="LetterInputValidator"/> class.</summary>
    public LetterInputValidator()
    {
        _ = RuleFor(i => i.Language).Must(ToolDocumentLanguages.IsKnown).WithMessage("The language is unknown.").OverridePropertyName("language");
        _ = RuleFor(i => i.Window)
            .Must(w => w is null || LetterWindows.All.Contains(w, StringComparer.Ordinal))
            .WithMessage("The window must be left or right.")
            .OverridePropertyName("window");
        _ = RuleFor(i => i.SenderEmail).MaximumLength(120).OverridePropertyName("sender_email");
        _ = RuleFor(i => i.SenderPhone).MaximumLength(40).OverridePropertyName("sender_phone");
        _ = RuleFor(i => i.Place).MaximumLength(60).OverridePropertyName("place");
        _ = RuleFor(i => i.Subject).MaximumLength(200).OverridePropertyName("subject");
        _ = RuleFor(i => i.Salutation).MaximumLength(120).OverridePropertyName("salutation");
        _ = RuleFor(i => i.Body).MaximumLength(20_000).OverridePropertyName("body");
        _ = RuleFor(i => i.Closing).MaximumLength(120).OverridePropertyName("closing");
        _ = RuleFor(i => i.Signature).MaximumLength(120).OverridePropertyName("signature");
        _ = RuleFor(i => i.Logo)
            .Must(logo => string.IsNullOrEmpty(logo) || VcardLogo.TryParse(logo, out _))
            .WithMessage("The logo must be a JPEG image of at most 150 KB.")
            .OverridePropertyName("logo");
        _ = RuleFor(i => i.Sender!).SetValidator(new PaymentSlipPartyValidator()).When(i => i.Sender is not null).OverridePropertyName("sender");
        _ = RuleFor(i => i.Recipient!).SetValidator(new PaymentSlipPartyValidator()).When(i => i.Recipient is not null).OverridePropertyName("recipient");
    }
}
