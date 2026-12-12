// <copyright file="AllocateFefoCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="AllocateFefoCommand"/> (the legacy "AllocateFefoRequest").
/// </summary>
public sealed class AllocateFefoCommandValidator : AbstractValidator<AllocateFefoCommand>
{
    private static readonly string[] Modes = [AllocateFefoCommand.Simulate, AllocateFefoCommand.Execute];

    private readonly IRepository<StockItem> _items;

    /// <summary>
    /// Initializes a new instance of the <see cref="AllocateFefoCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="orders">The sales orders.</param>
    /// <param name="lists">The pick lists.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="contacts">The contacts.</param>
    public AllocateFefoCommandValidator(
        IRepository<Warehouse> warehouses,
        IRepository<SalesOrder> orders,
        IRepository<StockPickList> lists,
        IRepository<StockItem> items,
        IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(items);
        _items = items;
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.OneOf(c => c.Mode.Value, "mode", Modes);
        this.Exists(c => c.SalesOrderId.Value, "sales_order_id", orders);
        this.Exists(c => c.PickListId.Value, "pick_list_id", lists);
        this.Exists(c => c.CustomerId.Value, "customer_id", contacts);
        this.OneOf(c => c.SalesChannel.Value, "sales_channel", CustomerShelfLifeRule.SalesChannels);
        _ = RuleFor(c => c.SalesOrderId.Value)
            .NotNull()
            .When(c => c.PickListId.Value is null && c.Items.Value is null)
            .WithMessage("The sales order id field is required when none of pick list id / items are present.")
            .OverridePropertyName("sales_order_id");
        _ = RuleFor(c => c.PickListId.Value)
            .NotNull()
            .When(c => c.SalesOrderId.Value is null && c.Items.Value is null)
            .WithMessage("The pick list id field is required when none of sales order id / items are present.")
            .OverridePropertyName("pick_list_id");
        _ = RuleFor(c => c).CustomAsync(ValidateItemsAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private async Task ValidateItemsAsync(AllocateFefoCommand command, ValidationContext<AllocateFefoCommand> context, CancellationToken cancellationToken)
    {
        if (command.Items.Value is not { } rows)
        {
            if (command.SalesOrderId.Value is null && command.PickListId.Value is null)
            {
                context.AddFailure("items", "The items field is required when none of sales order id / pick list id are present.");
            }

            return;
        }

        if (rows.Count == 0)
        {
            context.AddFailure("items", "The items field must have at least 1 items.");
            return;
        }

        var ids = rows.Where(r => r.StockItemId.Value is not null).Select(r => r.StockItemId.Value!.Value).Distinct().ToArray();
        var known = (await _items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            if (rows[index].StockItemId.Value is not { } id)
            {
                context.AddFailure(prefix + "stock_item_id", Missing(prefix + "stock_item_id"));
            }
            else if (!known.Contains(id))
            {
                context.AddFailure(prefix + "stock_item_id", $"The selected {InventoryRules.Label(prefix + "stock_item_id")} is invalid.");
            }

            if (rows[index].Quantity.Value is not { } quantity)
            {
                context.AddFailure(prefix + "quantity", Missing(prefix + "quantity"));
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(prefix + "quantity", $"The {InventoryRules.Label(prefix + "quantity")} field must be greater than 0.");
            }
        }
    }
}
