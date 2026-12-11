// <copyright file="UpdateStockItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Validates <see cref="UpdateStockItemCommand"/> (the legacy "UpdateStockItemRequest": the identity, tracking and cost fields are
/// "sometimes", so they may be left out but not emptied).
/// </summary>
public sealed class UpdateStockItemCommandValidator : AbstractValidator<UpdateStockItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateStockItemCommandValidator"/> class.
    /// </summary>
    /// <param name="categories">The stock item categories.</param>
    /// <param name="products">The catalogue products.</param>
    public UpdateStockItemCommandValidator(IRepository<StockItemCategory> categories, IRepository<CatalogProduct> products)
    {
        this.NotNullWhenPresent(c => c.CategoryId, "category_id");
        this.TextNotNullWhenPresent(c => c.Sku, "sku");
        this.TextNotNullWhenPresent(c => c.Name, "name");
        this.TextNotNullWhenPresent(c => c.Uom, "uom");
        this.TextNotNullWhenPresent(c => c.TrackingType, "tracking_type");
        this.NotNullWhenPresent(c => c.StandardCost, "standard_cost");
        this.NotNullWhenPresent(c => c.MovingAverageCost, "moving_average_cost");
        this.NotNullWhenPresent(c => c.IsActive, "is_active");
        this.AddFieldRules(categories, products);
    }
}
