// <copyright file="EmitFiscalReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates a sale; the client key is required so that a retry cannot print twice.</summary>
public sealed class EmitFiscalReceiptCommandValidator : AbstractValidator<EmitFiscalReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="EmitFiscalReceiptCommandValidator"/> class.</summary>
    public EmitFiscalReceiptCommandValidator()
    {
        Include(new FiscalReceiptInputValidator());
        _ = RuleFor(c => c.IdempotencyKey).NotEmpty().Length(8, 100).OverridePropertyName("idempotency_key");
    }
}
