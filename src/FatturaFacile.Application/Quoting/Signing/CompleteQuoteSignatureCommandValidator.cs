// <copyright file="CompleteQuoteSignatureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Validates <see cref="CompleteQuoteSignatureCommand"/>.
/// </summary>
public sealed class CompleteQuoteSignatureCommandValidator : AbstractValidator<CompleteQuoteSignatureCommand>
{
    private const int OtpDigits = 6;

    /// <summary>
    /// Initializes a new instance of the <see cref="CompleteQuoteSignatureCommandValidator"/> class.
    /// </summary>
    public CompleteQuoteSignatureCommandValidator()
    {
        _ = RuleFor(c => c.EnvelopeId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The envelope id field is required.")
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The envelope id field must be a valid UUID.")
            .OverridePropertyName("envelope_id");
        _ = RuleFor(c => c.Otp)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The otp field is required.")
            .Must(value => value!.Length == OtpDigits && value.All(char.IsAsciiDigit))
            .WithMessage("The otp field must be 6 digits.")
            .OverridePropertyName("otp");
    }
}
