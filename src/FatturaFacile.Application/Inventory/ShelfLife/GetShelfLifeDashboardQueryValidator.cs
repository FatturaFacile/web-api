// <copyright file="GetShelfLifeDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="GetShelfLifeDashboardQuery"/>: the class and the status are known, the search is short, and the warehouse and the
/// item exist.
/// </summary>
public sealed class GetShelfLifeDashboardQueryValidator : AbstractValidator<GetShelfLifeDashboardQuery>
{
    /// <summary>
    /// The maximum length of the search text.
    /// </summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetShelfLifeDashboardQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="items">The items.</param>
    public GetShelfLifeDashboardQueryValidator(IRepository<Warehouse> warehouses, IRepository<StockItem> items)
    {
        this.OneOf(q => q.Filter.TrafficLight, "traffic_light", ShelfLifeTrafficLight.All);
        this.Exists(q => q.Filter.WarehouseId, "warehouse_id", warehouses);
        this.Exists(q => q.Filter.StockItemId, "stock_item_id", items);
        this.OneOf(q => q.Filter.Status, "status", StockLot.ComplianceStatuses);
        this.MaxLength(q => q.Filter.Search, "search", SearchMaxLength);
    }
}
