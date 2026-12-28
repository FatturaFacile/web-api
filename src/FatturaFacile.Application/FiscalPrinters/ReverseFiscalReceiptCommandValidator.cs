// <copyright file="ReverseFiscalReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates a void or return.</summary>
public sealed class ReverseFiscalReceiptCommandValidator : AbstractValidator<ReverseFiscalReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReverseFiscalReceiptCommandValidator"/> class.</summary>
    public ReverseFiscalReceiptCommandValidator()
    {
        _ = RuleFor(c => c.Lines).Must(v => v is null || v.Count is > 0 and <= 200).OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).SetValidator(new ReceiptLineInputValidator()).OverridePropertyName("lines");
        _ = RuleFor(c => c.Reason).MaximumLength(255).OverridePropertyName("reason");
        _ = RuleFor(c => c.IdempotencyKey).NotEmpty().Length(8, 100).OverridePropertyName("idempotency_key");
    }
}
