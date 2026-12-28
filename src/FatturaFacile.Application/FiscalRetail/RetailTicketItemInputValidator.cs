// <copyright file="RetailTicketItemInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="RetailTicketItemInput"/>.</summary>
public sealed class RetailTicketItemInputValidator : AbstractValidator<RetailTicketItemInput>
{
    /// <summary>Initializes a new instance of the <see cref="RetailTicketItemInputValidator"/> class.</summary>
    public RetailTicketItemInputValidator()
    {
        _ = RuleFor(i => i.Description).NotEmpty().When(i => i.ProductId is null).OverridePropertyName("description");
        _ = RuleFor(i => i.Description).MaximumLength(1000).OverridePropertyName("description");
        _ = RuleFor(i => i.Quantity).NotNull().GreaterThan(0m).LessThanOrEqualTo(999_999m).OverridePropertyName("quantity");
        _ = RuleFor(i => i.UnitPrice).NotNull().When(i => i.ProductId is null).OverridePropertyName("unit_price");
        _ = RuleFor(i => i.UnitPrice).InclusiveBetween(0m, 99_999_999m).OverridePropertyName("unit_price");
        _ = RuleFor(i => i.TaxRate).NotNull().When(i => i.ProductId is null).OverridePropertyName("tax_rate");
        _ = RuleFor(i => i.TaxRate).InclusiveBetween(0m, 100m).OverridePropertyName("tax_rate");
    }
}
