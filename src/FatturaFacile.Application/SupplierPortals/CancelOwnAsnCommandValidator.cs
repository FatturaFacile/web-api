// <copyright file="CancelOwnAsnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="CancelOwnAsnCommand"/>.
/// </summary>
public sealed class CancelOwnAsnCommandValidator : AbstractValidator<CancelOwnAsnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelOwnAsnCommandValidator"/> class.</summary>
    public CancelOwnAsnCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(1000);
    }
}
