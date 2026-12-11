// <copyright file="CreateStockLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="CreateStockLotCommand"/>: the item and the lot number are required.
/// </summary>
public sealed class CreateStockLotCommandValidator : AbstractValidator<CreateStockLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateStockLotCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="products">The catalogue products.</param>
    /// <param name="contacts">The contacts.</param>
    public CreateStockLotCommandValidator(IRepository<StockItem> items, IRepository<CatalogProduct> products, IRepository<Contact> contacts)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Required(c => c.LotNumber.Value, "lot_number");
        this.AddFieldRules(items, products, contacts);
    }
}
