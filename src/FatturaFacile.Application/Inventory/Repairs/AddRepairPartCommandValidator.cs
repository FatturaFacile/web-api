// <copyright file="AddRepairPartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Validates <see cref="AddRepairPartCommand"/>.
/// </summary>
public sealed class AddRepairPartCommandValidator : AbstractValidator<AddRepairPartCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddRepairPartCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="lots">The stock lots.</param>
    public AddRepairPartCommandValidator(IRepository<StockItem> items, IRepository<WarehouseBin> bins, IRepository<StockLot> lots)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: 0m, max: null, exclusiveMin: true);
        this.Required(c => c.SourceBinId.Value, "source_bin_id");
        this.Exists(c => c.SourceBinId.Value, "source_bin_id", bins);
        this.Exists(c => c.LotId.Value, "lot_id", lots);
    }
}
