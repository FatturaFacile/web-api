// <copyright file="AddCmmsWorkOrderPartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Validates <see cref="AddCmmsWorkOrderPartCommand"/>.</summary>
public sealed class AddCmmsWorkOrderPartCommandValidator : AbstractValidator<AddCmmsWorkOrderPartCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddCmmsWorkOrderPartCommandValidator"/> class.</summary>
    /// <param name="products">The products.</param>
    /// <param name="warehouses">The warehouses.</param>
    public AddCmmsWorkOrderPartCommandValidator(IRepository<CatalogProduct> products, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "product_id", command.ProductId, Presence.Required);
            AssetRules.RequiredDecimalPlaces(failures, "quantity", command.Quantity, 4, 0m, CmmsWorkOrderRules.MaxQuantity, minExclusive: true);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ProductId.Value is { } product && !await products.AnyAsync(x => x.Id == product, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
            }

            if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(x => x.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }
        });
    }
}
