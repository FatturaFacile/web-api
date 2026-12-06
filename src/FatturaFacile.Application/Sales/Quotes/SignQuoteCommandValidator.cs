// <copyright file="SignQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validates <see cref="SignQuoteCommand"/> with the rules of Laravel "SignQuoteRequest".
/// </summary>
public sealed class SignQuoteCommandValidator : AbstractValidator<SignQuoteCommand>
{
    /// <summary>
    /// The maximum length of the signer name.
    /// </summary>
    public const int SignedByMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="SignQuoteCommandValidator"/> class.
    /// </summary>
    public SignQuoteCommandValidator()
    {
        _ = RuleFor(c => c.SignedBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signed by field is required.")
            .MaximumLength(SignedByMaxLength)
            .WithMessage("The signed by field must not be greater than 100 characters.")
            .OverridePropertyName("signed_by");
        _ = RuleFor(c => c.SignatureBase64)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signature base64 field is required.")
            .Must(PngSignature.IsValid)
            .WithMessage($"The signature must be a PNG image no larger than {PngSignature.MaxKilobytes} KB.")
            .OverridePropertyName("signature_base64");
    }
}
