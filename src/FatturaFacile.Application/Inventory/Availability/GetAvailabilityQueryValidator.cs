// <copyright file="GetAvailabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// Validates <see cref="GetAvailabilityQuery"/>: both identifiers are required.
/// </summary>
public sealed class GetAvailabilityQueryValidator : AbstractValidator<GetAvailabilityQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetAvailabilityQueryValidator"/> class.
    /// </summary>
    public GetAvailabilityQueryValidator()
    {
        this.Required(q => q.StockItemId, "stock_item_id");
        this.Required(q => q.WarehouseId, "warehouse_id");
    }
}
