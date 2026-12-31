// <copyright file="PreviewFiscalReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates a preview.</summary>
public sealed class PreviewFiscalReceiptCommandValidator : AbstractValidator<PreviewFiscalReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewFiscalReceiptCommandValidator"/> class.</summary>
    public PreviewFiscalReceiptCommandValidator()
    {
        Include(new FiscalReceiptInputValidator());
    }
}
