// <copyright file="CreateStockSerialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="CreateStockSerialCommand"/> (the legacy "StoreStockSerialRequest").
/// </summary>
public sealed class CreateStockSerialCommandValidator : AbstractValidator<CreateStockSerialCommand>
{
    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateStockSerialCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The lots.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="contacts">The contacts.</param>
    public CreateStockSerialCommandValidator(IRepository<StockItem> items, IRepository<StockLot> lots, IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<Contact> contacts)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.SerialNumber.Value, "serial_number");
        this.MaxLength(c => c.SerialNumber.Value, "serial_number", StockSerialRules.SerialNumberMaxLength);
        this.Between(c => c.PurchaseValue.Value, "purchase_value", min: 0m, max: null);
        _ = RuleFor(c => c.PurchaseCurrency.Value)
            .Must(v => v is null || v.Length == CurrencyLength)
            .WithMessage($"The {InventoryRules.Label("purchase_currency")} field must be {CurrencyLength} characters.")
            .OverridePropertyName("purchase_currency");
        this.AddFieldRules(lots, warehouses, bins, contacts);
    }
}
