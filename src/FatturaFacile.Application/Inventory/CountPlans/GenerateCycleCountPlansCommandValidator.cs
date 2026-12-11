// <copyright file="GenerateCycleCountPlansCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Validates <see cref="GenerateCycleCountPlansCommand"/> (the legacy "GenerateAbcPlansRequest").
/// </summary>
public sealed class GenerateCycleCountPlansCommandValidator : AbstractValidator<GenerateCycleCountPlansCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateCycleCountPlansCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="zones">The warehouse zones.</param>
    public GenerateCycleCountPlansCommandValidator(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(zones);
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Exists(c => c.WarehouseZoneId.Value, "warehouse_zone_id", zones);
        _ = RuleFor(c => c.FreezesStock).Must(o => !o.HasValue || o.Value is not null).WithMessage("The freezes stock field must be true or false.").OverridePropertyName("freezes_stock");
    }
}
