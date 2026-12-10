// <copyright file="CreateCycleCountPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Validates <see cref="CreateCycleCountPlanCommand"/>.
/// </summary>
public sealed class CreateCycleCountPlanCommandValidator : AbstractValidator<CreateCycleCountPlanCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCycleCountPlanCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="zones">The warehouse zones.</param>
    public CreateCycleCountPlanCommandValidator(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
    {
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Exists(c => c.WarehouseZoneId.Value, "warehouse_zone_id", zones);
        this.Required(c => c.Name.Value, "name");
        this.MaxLength(c => c.Name.Value, "name", CycleCountPlan.NameMaxLength);
        this.OneOf(c => c.AbcClass.Value, "abc_class", CycleCountPlan.AbcClasses);
        this.Required(c => c.IntervalDays.Value, "interval_days");
        this.BetweenInt(c => c.IntervalDays.Value, "interval_days", 1, CycleCountPlan.MaxIntervalDays);
    }
}
