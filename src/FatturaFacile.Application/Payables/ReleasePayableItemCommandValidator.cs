// <copyright file="ReleasePayableItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the release of an item: the rules of the Laravel "HoldOpenItemRequest".
/// </summary>
public sealed class ReleasePayableItemCommandValidator : PayableReasonValidator<ReleasePayableItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleasePayableItemCommandValidator"/> class.
    /// </summary>
    public ReleasePayableItemCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
    }
}
