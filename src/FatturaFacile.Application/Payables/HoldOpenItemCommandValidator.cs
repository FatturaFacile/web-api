// <copyright file="HoldOpenItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the hold of an open item: the rules of the Laravel "HoldOpenItemRequest".
/// </summary>
public sealed class HoldOpenItemCommandValidator : PayableReasonValidator<HoldOpenItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HoldOpenItemCommandValidator"/> class.
    /// </summary>
    public HoldOpenItemCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
    }
}
