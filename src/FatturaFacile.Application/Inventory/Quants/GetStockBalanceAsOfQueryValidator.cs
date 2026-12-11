// <copyright file="GetStockBalanceAsOfQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Validates <see cref="GetStockBalanceAsOfQuery"/>: the warehouse and the moment are required and the moment is not in the future.
/// </summary>
public sealed class GetStockBalanceAsOfQueryValidator : AbstractValidator<GetStockBalanceAsOfQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetStockBalanceAsOfQueryValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public GetStockBalanceAsOfQueryValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Required(q => q.WarehouseId.Value, "warehouse_id");
        this.Required(q => q.At.Value, "at");
        _ = RuleFor(q => q.At.Value)
            .Must(at => at is null || at.Value <= clock.UtcNow)
            .WithMessage("The at field must be a date before or equal to now.")
            .OverridePropertyName("at");
    }
}
