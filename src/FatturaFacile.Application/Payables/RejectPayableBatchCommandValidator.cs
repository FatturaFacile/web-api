// <copyright file="RejectPayableBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the rejection of a batch: the reason is required and has 3 to 1000 characters.
/// </summary>
public sealed class RejectPayableBatchCommandValidator : PayableReasonValidator<RejectPayableBatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPayableBatchCommandValidator"/> class.
    /// </summary>
    public RejectPayableBatchCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
    }
}
