// <copyright file="ReleaseOpenItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the release of an open item: the rules of the Laravel "HoldOpenItemRequest".
/// </summary>
public sealed class ReleaseOpenItemCommandValidator : PayableReasonValidator<ReleaseOpenItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseOpenItemCommandValidator"/> class.
    /// </summary>
    public ReleaseOpenItemCommandValidator()
        : base(c => c.Reason.Value, required: true)
    {
    }
}
