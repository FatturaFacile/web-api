// <copyright file="GetSalesOrderAvailabilityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="GetSalesOrderAvailabilityQuery"/> (see <see cref="SalesOrderWarehouseRules"/>).
/// </summary>
public sealed class GetSalesOrderAvailabilityQueryValidator : AbstractValidator<GetSalesOrderAvailabilityQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSalesOrderAvailabilityQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouse repository.</param>
    public GetSalesOrderAvailabilityQueryValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(q => q.WarehouseId.Value).MustBeTenantWarehouse(warehouses);
    }
}
