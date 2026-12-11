// <copyright file="CreateStockItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Validates <see cref="CreateStockItemCommand"/> (the legacy "StoreStockItemRequest").
/// </summary>
public sealed class CreateStockItemCommandValidator : AbstractValidator<CreateStockItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateStockItemCommandValidator"/> class.
    /// </summary>
    /// <param name="categories">The stock item categories.</param>
    /// <param name="products">The catalogue products.</param>
    public CreateStockItemCommandValidator(IRepository<StockItemCategory> categories, IRepository<CatalogProduct> products)
    {
        this.Required(c => c.CategoryId.Value, "category_id");
        this.Required(c => c.Sku.Value, "sku");
        this.Required(c => c.Name.Value, "name");
        this.Required(c => c.Uom.Value, "uom");
        this.Required(c => c.TrackingType.Value, "tracking_type");
        this.AddFieldRules(categories, products);
    }
}
