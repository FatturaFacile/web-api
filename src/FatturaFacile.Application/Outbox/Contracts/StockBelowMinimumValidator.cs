// <copyright file="StockBelowMinimumValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Validates <see cref="StockBelowMinimum"/>.</summary>
public sealed class StockBelowMinimumValidator : AbstractValidator<StockBelowMinimum>
{
    /// <summary>Initializes a new instance of the <see cref="StockBelowMinimumValidator"/> class.</summary>
    public StockBelowMinimumValidator()
    {
        _ = RuleFor(e => e.ProductId).NotEmpty();
        _ = RuleFor(e => e.WarehouseId).NotEmpty();
        _ = RuleFor(e => e.MinimumQuantity).GreaterThanOrEqualTo(0);
        _ = RuleFor(e => e.QuantityOnHand).LessThan(e => e.MinimumQuantity);
    }
}
