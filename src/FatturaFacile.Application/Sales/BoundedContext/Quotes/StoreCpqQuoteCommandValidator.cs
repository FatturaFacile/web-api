// <copyright file="StoreCpqQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Validates <see cref="StoreCpqQuoteCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class StoreCpqQuoteCommandValidator : AbstractValidator<StoreCpqQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StoreCpqQuoteCommandValidator"/> class.
    /// </summary>
    public StoreCpqQuoteCommandValidator()
    {
        this.OptionalText(c => c.QuoteNumber.Value, "quote_number", 40);
        this.RequiredText(c => c.Title.Value, "title", 180);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalText(c => c.PaymentTermsCode.Value, "payment_terms_code", 40);
        this.OptionalChoice(c => c.SignatureStandard.Value, "signature_standard", ElectronicSignatureStandards.Values);
        this.Apply(c => c.Lines.Value);
    }
}
