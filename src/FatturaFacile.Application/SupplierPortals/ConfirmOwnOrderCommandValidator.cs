// <copyright file="ConfirmOwnOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ConfirmOwnOrderCommand"/>.</summary>
public sealed class ConfirmOwnOrderCommandValidator : AbstractValidator<ConfirmOwnOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmOwnOrderCommandValidator"/> class.</summary>
    public ConfirmOwnOrderCommandValidator()
    {
        _ = RuleFor(c => c.Input.ConfirmationNumber).MaximumLength(80);
        _ = RuleFor(c => c.Input.Notes).MaximumLength(2000);
    }
}
