// <copyright file="PriceBreakInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The price break input validator.</summary>
public sealed class PriceBreakInputValidator : AbstractValidator<PriceBreakInput>
{
    /// <summary>Initializes a new instance of the <see cref="PriceBreakInputValidator"/> class.</summary>
    public PriceBreakInputValidator()
    {
        _ = RuleFor(b => b.ItemSku).MaximumLength(80);
        _ = RuleFor(b => b.MinQuantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(99_999_999m);
        _ = RuleFor(b => b.UnitPrice).NotNull().GreaterThanOrEqualTo(0m).LessThanOrEqualTo(99_999_999m);
    }
}
