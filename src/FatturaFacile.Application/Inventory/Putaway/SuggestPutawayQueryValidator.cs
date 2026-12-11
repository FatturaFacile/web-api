// <copyright file="SuggestPutawayQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Validates <see cref="SuggestPutawayQuery"/> (the legacy "PutawayRequest" of the suggestion).
/// </summary>
public sealed class SuggestPutawayQueryValidator : AbstractValidator<SuggestPutawayQuery>
{
    /// <summary>
    /// The smallest number of suggestions a request can ask for.
    /// </summary>
    public const int MinimumLimit = 1;

    /// <summary>
    /// The largest number of suggestions a request can ask for.
    /// </summary>
    public const int MaximumLimit = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="SuggestPutawayQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The lots.</param>
    public SuggestPutawayQueryValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Prohibited(c => c.SourceBinId.Value, "source_bin_id");
        this.Prohibited(c => c.DestinationBinId.Value, "destination_bin_id");
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Exists(c => c.LotId.Value, "lot_id", lots);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", 0m, max: null, exclusiveMin: true);
        _ = RuleFor(c => c.Limit).Must(o => !o.HasValue || o.Value is not null).WithMessage("The limit field must be an integer.").OverridePropertyName("limit");
        this.BetweenInt(c => c.Limit.Value, "limit", MinimumLimit, MaximumLimit);
        this.OneOf(c => c.TemperatureControl.Value, "temperature_control", PutawayRule.TemperatureControls);
        this.OneOf(c => c.PackagingUnit.Value, "packaging_unit", PutawayRule.PackagingUnits);
        this.OneOf(c => c.AbcClass.Value, "abc_class", StockItem.AbcClasses);
    }
}
