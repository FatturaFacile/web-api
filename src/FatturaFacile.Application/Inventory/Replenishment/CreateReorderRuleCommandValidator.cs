// <copyright file="CreateReorderRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Validates <see cref="CreateReorderRuleCommand"/> (the legacy "ReorderRuleRequest" of a POST).
/// </summary>
public sealed class CreateReorderRuleCommandValidator : AbstractValidator<CreateReorderRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateReorderRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="contacts">The contacts.</param>
    public CreateReorderRuleCommandValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<Contact> contacts)
    {
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.MinStockLevel.Value, "min_stock_level");
        this.Between(c => c.MinStockLevel.Value, "min_stock_level", min: 0m, max: null);
        this.Required(c => c.ReorderPoint.Value, "reorder_point");
        this.Between(c => c.ReorderPoint.Value, "reorder_point", min: 0m, max: null);
        this.Required(c => c.MaxStockLevel.Value, "max_stock_level");
        this.Between(c => c.MaxStockLevel.Value, "max_stock_level", min: 0m, max: null);
        this.Required(c => c.EconomicOrderQuantity.Value, "economic_order_quantity");
        this.Between(c => c.EconomicOrderQuantity.Value, "economic_order_quantity", min: 0m, max: null, exclusiveMin: true);
        this.NotNullWhenSent(c => c.LeadTimeDays, "lead_time_days", "an integer");
        this.BetweenInt(c => c.LeadTimeDays.Value, "lead_time_days", 0, StockReorderRule.MaxLeadTimeDays);
        this.Exists(c => c.PreferredSupplierId.Value, "preferred_supplier_id", contacts);
        this.NotNullWhenSent(c => c.AutoTriggerRequisition, "auto_trigger_requisition", "true or false");
    }
}
