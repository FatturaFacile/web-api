// <copyright file="GenerateFiscalDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Validates <see cref="GenerateFiscalDocumentCommand"/>.
/// </summary>
public sealed class GenerateFiscalDocumentCommandValidator : AbstractValidator<GenerateFiscalDocumentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateFiscalDocumentCommandValidator"/> class.
    /// </summary>
    public GenerateFiscalDocumentCommandValidator()
    {
        _ = RuleFor(c => c.Country)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The country field is required.")
            .Equal("IT", StringComparer.Ordinal)
            .WithMessage("The selected country is invalid.")
            .OverridePropertyName("country");
        _ = RuleFor(c => c.InvoiceId)
            .NotNull()
            .WithMessage("The invoice id field is required.")
            .OverridePropertyName("invoice_id");
    }
}
