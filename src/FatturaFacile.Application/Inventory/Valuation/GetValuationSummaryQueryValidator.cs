// <copyright file="GetValuationSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="GetValuationSummaryQuery"/> (the legacy inline rules of "StockValuationController::summary").
/// </summary>
public sealed class GetValuationSummaryQueryValidator : AbstractValidator<GetValuationSummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetValuationSummaryQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public GetValuationSummaryQueryValidator(IRepository<Warehouse> warehouses)
    {
        this.Exists(q => q.WarehouseId.Value, "warehouse_id", warehouses);
        this.OneOf(q => q.ValuationMethod.Value, "valuation_method", ValuationMethods.AcceptedInputs);
    }
}
