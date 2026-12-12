// <copyright file="GetValuationAtDateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="GetValuationAtDateQuery"/> (the legacy "WmsQueryRequest" rules of "inventory.valuation.at-date").
/// </summary>
public sealed class GetValuationAtDateQueryValidator : AbstractValidator<GetValuationAtDateQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetValuationAtDateQueryValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    /// <param name="warehouses">The warehouses.</param>
    public GetValuationAtDateQueryValidator(IDateTimeProvider clock, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Required(q => q.Date.Value, "date");
        _ = RuleFor(q => q.Date.Value)
            .Must(date => date is null || date.Value.Date <= clock.UtcNow.Date)
            .WithMessage("The date field must be a date before or equal to today.")
            .OverridePropertyName("date");
        this.Exists(q => q.WarehouseId.Value, "warehouse_id", warehouses);
        this.OneOf(q => q.ValuationMethod.Value, "valuation_method", ValuationMethods.ReportInputs);
    }
}
