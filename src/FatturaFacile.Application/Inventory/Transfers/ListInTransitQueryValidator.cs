// <copyright file="ListInTransitQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Validates <see cref="ListInTransitQuery"/>: the destination warehouse, when sent, must exist.
/// </summary>
public sealed class ListInTransitQueryValidator : AbstractValidator<ListInTransitQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListInTransitQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public ListInTransitQueryValidator(IRepository<Warehouse> warehouses)
    {
        this.Exists(q => q.DestinationWarehouseId.Value, "destination_warehouse_id", warehouses);
    }
}
