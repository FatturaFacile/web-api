// <copyright file="SignCpqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Validates <see cref="SignCpqQuoteCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class SignCpqQuoteCommandValidator : AbstractValidator<SignCpqQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SignCpqQuoteCommandValidator"/> class.
    /// </summary>
    public SignCpqQuoteCommandValidator()
    {
        this.OptionalChoice(c => c.SignatureStandard.Value, "signature_standard", ElectronicSignatureStandards.Values);
        this.RequiredText(c => c.SignerName.Value, "signer_name", 120);
        this.RequiredEmail(c => c.SignerEmail.Value, "signer_email", 180);
        this.OptionalText(c => c.CertificateSerial.Value, "certificate_serial", 80);
    }
}
