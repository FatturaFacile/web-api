// <copyright file="ValidateOaiInvoiceXmlCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="ValidateOaiInvoiceXmlCommand"/>.</summary>
public sealed class ValidateOaiInvoiceXmlCommandValidator : AbstractValidator<ValidateOaiInvoiceXmlCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateOaiInvoiceXmlCommandValidator"/> class.</summary>
    public ValidateOaiInvoiceXmlCommandValidator()
    {
        _ = RuleFor(c => c.Xml).NotEmpty().MaximumLength(5_000_000);
    }
}
