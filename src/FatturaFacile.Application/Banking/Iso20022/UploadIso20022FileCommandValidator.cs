// <copyright file="UploadIso20022FileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Validates <see cref="UploadIso20022FileCommand"/>: an ".xml" file of at most 10 MB, a boolean "auto_reconcile" and, when sent, a
/// "payment_batch_id" that is a UUID of an existing payment batch. The treasury payment batches are not ported, so no batch exists
/// and a batch id is always refused as invalid.
/// </summary>
public sealed class UploadIso20022FileCommandValidator : BankStatementUploadValidator<UploadIso20022FileCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UploadIso20022FileCommandValidator"/> class.
    /// </summary>
    public UploadIso20022FileCommandValidator()
        : base(".xml")
    {
        _ = When(c => c.PaymentBatchId is not null, () =>
            RuleFor(c => c.PaymentBatchId)
                .Cascade(CascadeMode.Stop)
                .Must(value => Guid.TryParse(value, out _))
                .WithMessage("The payment batch id field must be a valid UUID.")
                .Must(static _ => false)
                .WithMessage("The selected payment batch id is invalid.")
                .OverridePropertyName("payment_batch_id"));
    }
}
