// <copyright file="ApprovePayableBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the approval of a batch: the reason is optional but, when given, has 3 to 1000 characters.
/// </summary>
public sealed class ApprovePayableBatchCommandValidator : PayableReasonValidator<ApprovePayableBatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePayableBatchCommandValidator"/> class.
    /// </summary>
    public ApprovePayableBatchCommandValidator()
        : base(c => c.Reason.Value, required: false)
    {
    }
}
