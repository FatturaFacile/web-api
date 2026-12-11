// <copyright file="InitiateQuoteSignatureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Validates <see cref="InitiateQuoteSignatureCommand"/>.
/// </summary>
public sealed class InitiateQuoteSignatureCommandValidator : AbstractValidator<InitiateQuoteSignatureCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InitiateQuoteSignatureCommandValidator"/> class.
    /// </summary>
    public InitiateQuoteSignatureCommandValidator()
    {
        _ = RuleFor(c => c.SignerName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The signer name field is required.")
            .MaximumLength(190)
            .WithMessage("The signer name field must not be greater than 190 characters.")
            .OverridePropertyName("signer_name");
        _ = RuleFor(c => c.SignerRole)
            .MaximumLength(120)
            .WithMessage("The signer role field must not be greater than 120 characters.")
            .OverridePropertyName("signer_role");
        _ = RuleFor(c => c.SignerEmail)
            .Cascade(CascadeMode.Stop)
            .EmailAddress()
            .WithMessage("The signer email field must be a valid email address.")
            .MaximumLength(190)
            .WithMessage("The signer email field must not be greater than 190 characters.")
            .When(c => !string.IsNullOrEmpty(c.SignerEmail))
            .OverridePropertyName("signer_email");
        _ = RuleFor(c => c.SignerPhone)
            .MaximumLength(40)
            .WithMessage("The signer phone field must not be greater than 40 characters.")
            .OverridePropertyName("signer_phone");
        _ = RuleFor(c => c.OtpChannel)
            .Must(channel => string.Equals(channel, NativeOtpSignatureProvider.Email, StringComparison.Ordinal) || string.Equals(channel, NativeOtpSignatureProvider.Sms, StringComparison.Ordinal))
            .When(c => !string.IsNullOrEmpty(c.OtpChannel))
            .WithMessage("The selected otp channel is invalid.")
            .OverridePropertyName("otp_channel");
        _ = RuleFor(c => c.Consent)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The consent field is required.")
            .Must(consent => consent == true)
            .WithMessage("The consent field must be accepted.")
            .OverridePropertyName("consent");
    }
}
