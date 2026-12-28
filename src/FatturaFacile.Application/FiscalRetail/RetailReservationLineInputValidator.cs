// <copyright file="RetailReservationLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="RetailReservationLineInput"/>.</summary>
public sealed class RetailReservationLineInputValidator : AbstractValidator<RetailReservationLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="RetailReservationLineInputValidator"/> class.</summary>
    public RetailReservationLineInputValidator()
    {
        _ = RuleFor(l => l.ProductId).NotNull().OverridePropertyName("product_id");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(99_999_999m).PrecisionScale(12, 4, ignoreTrailingZeros: true).OverridePropertyName("quantity");
    }
}
