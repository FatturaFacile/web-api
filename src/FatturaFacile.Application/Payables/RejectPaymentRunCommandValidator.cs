// <copyright file="RejectPaymentRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the rejection of a payment run: the reason is required (3 to 1000 characters).
/// </summary>
public sealed class RejectPaymentRunCommandValidator : PayableReasonValidator<RejectPaymentRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPaymentRunCommandValidator"/> class.
    /// </summary>
    public RejectPaymentRunCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
    }
}
