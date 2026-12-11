// <copyright file="UpdateCycleCountPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Validates <see cref="UpdateCycleCountPlanCommand"/> (the legacy "CycleCountPlanRequest" of a PUT: every field is "sometimes").
/// </summary>
public sealed class UpdateCycleCountPlanCommandValidator : AbstractValidator<UpdateCycleCountPlanCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCycleCountPlanCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="zones">The warehouse zones.</param>
    public UpdateCycleCountPlanCommandValidator(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(zones);
        _ = RuleFor(c => c.WarehouseId).Must(o => !o.HasValue || o.Value is not null).WithMessage("The warehouse id field must be a string.").OverridePropertyName("warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Exists(c => c.WarehouseZoneId.Value, "warehouse_zone_id", zones);
        _ = RuleFor(c => c.Name).Must(o => !o.HasValue || o.Value is not null).WithMessage("The name field must be a string.").OverridePropertyName("name");
        this.MaxLength(c => c.Name.Value, "name", CycleCountPlan.NameMaxLength);
        this.OneOf(c => c.AbcClass.Value, "abc_class", CycleCountPlan.AbcClasses);
        _ = RuleFor(c => c.IntervalDays).Must(o => !o.HasValue || o.Value is not null).WithMessage("The interval days field must be an integer.").OverridePropertyName("interval_days");
        this.BetweenInt(c => c.IntervalDays.Value, "interval_days", 1, CycleCountPlan.MaxIntervalDays);
        _ = RuleFor(c => c.FreezesStock).Must(o => !o.HasValue || o.Value is not null).WithMessage("The freezes stock field must be true or false.").OverridePropertyName("freezes_stock");
        _ = RuleFor(c => c.IsActive).Must(o => !o.HasValue || o.Value is not null).WithMessage("The is active field must be true or false.").OverridePropertyName("is_active");
    }
}
