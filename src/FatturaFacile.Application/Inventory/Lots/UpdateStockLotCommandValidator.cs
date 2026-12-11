// <copyright file="UpdateStockLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Items;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="UpdateStockLotCommand"/>: the item and the lot number are "sometimes" fields, so they may be left out but
/// not emptied.
/// </summary>
public sealed class UpdateStockLotCommandValidator : AbstractValidator<UpdateStockLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateStockLotCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="products">The catalogue products.</param>
    /// <param name="contacts">The contacts.</param>
    public UpdateStockLotCommandValidator(IRepository<StockItem> items, IRepository<CatalogProduct> products, IRepository<Contact> contacts)
    {
        this.NotNullWhenPresent(c => c.StockItemId, "stock_item_id");
        this.TextNotNullWhenPresent(c => c.LotNumber, "lot_number");
        this.AddFieldRules(items, products, contacts);
    }
}
