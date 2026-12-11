// <copyright file="CreatePutawayRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Validates <see cref="CreatePutawayRuleCommand"/> (the legacy "PutawayRuleRequest" of a POST).
/// </summary>
public sealed class CreatePutawayRuleCommandValidator : AbstractValidator<CreatePutawayRuleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePutawayRuleCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="categories">The stock item categories.</param>
    /// <param name="zones">The warehouse zones.</param>
    /// <param name="bins">The bins.</param>
    public CreatePutawayRuleCommandValidator(
        IRepository<Warehouse> warehouses,
        IRepository<StockItem> items,
        IRepository<StockItemCategory> categories,
        IRepository<WarehouseZone> zones,
        IRepository<WarehouseBin> bins)
    {
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Exists(c => c.CategoryId.Value, "category_id", categories);
        this.Exists(c => c.TargetZoneId.Value, "target_zone_id", zones);
        this.Exists(c => c.TargetBinId.Value, "target_bin_id", bins);
        this.OneOf(c => c.BinType.Value, "bin_type", PutawayRule.BinTypes);
        this.Required(c => c.Strategy.Value, "strategy");
        this.OneOf(c => c.Strategy.Value, "strategy", PutawayRule.Strategies);
        this.OneOf(c => c.AbcClass.Value, "abc_class", StockItem.AbcClasses);
        this.OneOf(c => c.TemperatureControl.Value, "temperature_control", PutawayRule.TemperatureControls);
        this.OneOf(c => c.PackagingUnit.Value, "packaging_unit", PutawayRule.PackagingUnits);
        _ = RuleFor(c => c.Priority).Must(o => !o.HasValue || o.Value is not null).WithMessage("The priority field must be an integer.").OverridePropertyName("priority");
        this.BetweenInt(c => c.Priority.Value, "priority", 0, PutawayRule.MaxPriority);
        _ = RuleFor(c => c.IsActive).Must(o => !o.HasValue || o.Value is not null).WithMessage("The is active field must be true or false.").OverridePropertyName("is_active");
        _ = RuleFor(c => c)
            .Must(c => c.TargetBinId.Value is not null || c.TargetZoneId.Value is not null || !string.IsNullOrEmpty(c.BinType.Value))
            .WithMessage("A putaway rule needs a target bin, a target zone or a bin type.")
            .OverridePropertyName("target_bin_id");
    }
}
