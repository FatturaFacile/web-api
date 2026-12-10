// <copyright file="CreateAbcRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Validates <see cref="CreateAbcRunCommand"/> (the legacy "AbcRunRequest").
/// </summary>
public sealed class CreateAbcRunCommandValidator : AbstractValidator<CreateAbcRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAbcRunCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public CreateAbcRunCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = When(c => c.PeriodDays.HasValue, () =>
        {
            this.Required(c => c.PeriodDays.Value, "period_days");
            this.BetweenInt(c => c.PeriodDays.Value, "period_days", 1, 3660);
        });
        _ = When(c => c.AShare.HasValue, () =>
        {
            this.Required(c => c.AShare.Value, "a_share");
            this.Between(c => c.AShare.Value, "a_share", 0m, 100m, exclusiveMin: true, exclusiveMax: true);
        });
        _ = When(c => c.BShare.HasValue, () =>
        {
            this.Required(c => c.BShare.Value, "b_share");
            this.Between(c => c.BShare.Value, "b_share", 0m, 100m, exclusiveMin: true);
            _ = RuleFor(c => c)
                .Must(c => c.BShare.Value is null || (c.AShare.Value is { } a && c.BShare.Value > a))
                .WithMessage("The b share field must be greater than a share.")
                .OverridePropertyName("b_share");
        });
        _ = When(c => c.WarehouseId.HasValue, () => this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses));
        _ = When(c => c.Apply.HasValue, () => this.Required(c => c.Apply.Value, "apply"));
    }
}
