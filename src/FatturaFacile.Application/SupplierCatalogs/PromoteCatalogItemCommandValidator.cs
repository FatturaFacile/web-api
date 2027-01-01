// <copyright file="PromoteCatalogItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="PromoteCatalogItemCommand"/>.</summary>
public sealed class PromoteCatalogItemCommandValidator : AbstractValidator<PromoteCatalogItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PromoteCatalogItemCommandValidator"/> class.
    /// </summary>
    public PromoteCatalogItemCommandValidator()
    {
        _ = RuleFor(c => c.Input.MarkupPercent).InclusiveBetween(0m, 1000m).OverridePropertyName("markup_percent");
        _ = RuleFor(c => c.Input.SalePrice).GreaterThanOrEqualTo(0m).OverridePropertyName("sale_price");
    }
}
