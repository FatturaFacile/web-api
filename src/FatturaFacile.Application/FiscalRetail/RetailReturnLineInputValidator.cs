// <copyright file="RetailReturnLineInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of a returned line.</summary>
public sealed class RetailReturnLineInputValidator : AbstractValidator<RetailReturnLineInput>
{
    /// <summary>Initializes a new instance of the <see cref="RetailReturnLineInputValidator"/> class.</summary>
    public RetailReturnLineInputValidator()
    {
        _ = RuleFor(l => l.PosSaleItemId).NotEmpty().OverridePropertyName("pos_sale_item_id");
        _ = RuleFor(l => l.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(9_999_999m).OverridePropertyName("quantity");
    }
}
