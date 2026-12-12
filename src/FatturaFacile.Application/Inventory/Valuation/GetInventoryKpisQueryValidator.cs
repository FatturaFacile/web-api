// <copyright file="GetInventoryKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="GetInventoryKpisQuery"/> (the legacy "WmsQueryRequest" rules of "inventory.kpis").
/// </summary>
public sealed class GetInventoryKpisQueryValidator : AbstractValidator<GetInventoryKpisQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetInventoryKpisQueryValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    /// <param name="warehouses">The warehouses.</param>
    public GetInventoryKpisQueryValidator(IDateTimeProvider clock, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Required(q => q.From.Value, "from");
        this.Required(q => q.To.Value, "to");
        this.Required(q => q.DeadStockDays.Value, "dead_stock_days");
        _ = RuleFor(q => q.To.Value)
            .Must((query, to) => to is null || query.From.Value is null || to.Value.Date >= query.From.Value.Value.Date)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To.Value)
            .Must(to => to is null || to.Value.Date <= clock.UtcNow.Date)
            .WithMessage("The to field must be a date before or equal to today.")
            .OverridePropertyName("to");
        this.BetweenInt(q => q.DeadStockDays.Value, "dead_stock_days", 1, 3650);
        this.Exists(q => q.WarehouseId.Value, "warehouse_id", warehouses);
    }
}
