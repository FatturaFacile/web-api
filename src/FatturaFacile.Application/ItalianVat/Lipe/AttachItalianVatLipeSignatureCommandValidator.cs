// <copyright file="AttachItalianVatLipeSignatureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Rules of the signature body.
/// </summary>
public sealed class AttachItalianVatLipeSignatureCommandValidator : AbstractValidator<AttachItalianVatLipeSignatureCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AttachItalianVatLipeSignatureCommandValidator"/> class.
    /// </summary>
    public AttachItalianVatLipeSignatureCommandValidator()
    {
        _ = RuleFor(c => c.Signature).NotEmpty().WithMessage("The signature field is required.").OverridePropertyName("signature");
        _ = RuleFor(c => c.Certificate).NotEmpty().WithMessage("The certificate field is required.").OverridePropertyName("certificate");
    }
}
