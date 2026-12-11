// <copyright file="ExecutePutawayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Validates <see cref="ExecutePutawayCommand"/> (the legacy "PutawayRequest" of the putaway).
/// </summary>
public sealed class ExecutePutawayCommandValidator : AbstractValidator<ExecutePutawayCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExecutePutawayCommandValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The lots.</param>
    public ExecutePutawayCommandValidator(IRepository<WarehouseBin> bins, IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        this.Prohibited(c => c.WarehouseId.Value, "warehouse_id");
        this.Prohibited(c => c.TemperatureControl.Value, "temperature_control");
        this.Prohibited(c => c.PackagingUnit.Value, "packaging_unit");
        this.Prohibited(c => c.AbcClass.Value, "abc_class");
        this.Required(c => c.SourceBinId.Value, "source_bin_id");
        this.Exists(c => c.SourceBinId.Value, "source_bin_id", bins);
        this.Exists(c => c.DestinationBinId.Value, "destination_bin_id", bins);
        _ = RuleFor(c => c.DestinationBinId.Value)
            .Must((command, destination) => destination is null || destination != command.SourceBinId.Value)
            .WithMessage($"The {InventoryRules.Label("destination_bin_id")} field and {InventoryRules.Label("source_bin_id")} must be different.")
            .OverridePropertyName("destination_bin_id");
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Exists(c => c.LotId.Value, "lot_id", lots);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", 0m, max: null, exclusiveMin: true);
        _ = RuleFor(c => c.Limit).Must(o => !o.HasValue || o.Value is not null).WithMessage("The limit field must be an integer.").OverridePropertyName("limit");
        this.BetweenInt(c => c.Limit.Value, "limit", SuggestPutawayQueryValidator.MinimumLimit, SuggestPutawayQueryValidator.MaximumLimit);
    }
}
