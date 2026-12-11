// <copyright file="UpdateReorderRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Validates <see cref="UpdateReorderRuleCommand"/> (the legacy "ReorderRuleRequest" of a PUT: every field is "sometimes" and the item
/// is prohibited).
/// </summary>
public sealed class UpdateReorderRuleCommandValidator : AbstractValidator<UpdateReorderRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateReorderRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="contacts">The contacts.</param>
    public UpdateReorderRuleCommandValidator(IRepository<Warehouse> warehouses, IRepository<Contact> contacts)
    {
        this.NotNullWhenSent(c => c.WarehouseId, "warehouse_id", "a valid UUID");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Prohibited(c => c.StockItemId.Value, "stock_item_id");
        this.NotNullWhenSent(c => c.MinStockLevel, "min_stock_level", "a number");
        this.Between(c => c.MinStockLevel.Value, "min_stock_level", min: 0m, max: null);
        this.NotNullWhenSent(c => c.ReorderPoint, "reorder_point", "a number");
        this.Between(c => c.ReorderPoint.Value, "reorder_point", min: 0m, max: null);
        this.NotNullWhenSent(c => c.MaxStockLevel, "max_stock_level", "a number");
        this.Between(c => c.MaxStockLevel.Value, "max_stock_level", min: 0m, max: null);
        this.NotNullWhenSent(c => c.EconomicOrderQuantity, "economic_order_quantity", "a number");
        this.Between(c => c.EconomicOrderQuantity.Value, "economic_order_quantity", min: 0m, max: null, exclusiveMin: true);
        this.NotNullWhenSent(c => c.LeadTimeDays, "lead_time_days", "an integer");
        this.BetweenInt(c => c.LeadTimeDays.Value, "lead_time_days", 0, StockReorderRule.MaxLeadTimeDays);
        this.Exists(c => c.PreferredSupplierId.Value, "preferred_supplier_id", contacts);
        this.NotNullWhenSent(c => c.AutoTriggerRequisition, "auto_trigger_requisition", "true or false");
    }
}
