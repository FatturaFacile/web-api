// <copyright file="ClosePeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Validates <see cref="ClosePeriodCommand"/>.
/// </summary>
public sealed class ClosePeriodCommandValidator : AbstractValidator<ClosePeriodCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ClosePeriodCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public ClosePeriodCommandValidator(IRepository<Warehouse> warehouses)
    {
        this.Required(c => c.Period.Value, "period");
        _ = RuleFor(c => c.Period.Value)
            .Must(p => p is null || InventoryPeriodRules.IsValid(p))
            .WithMessage($"The {InventoryRules.Label("period")} field format is invalid.")
            .OverridePropertyName("period");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
    }
}
