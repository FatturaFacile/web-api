// <copyright file="ConsumeWorkOrderPartCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="ConsumeWorkOrderPartCommand"/> (Laravel "ConsumePartRequest").</summary>
public sealed class ConsumeWorkOrderPartCommandValidator : AbstractValidator<ConsumeWorkOrderPartCommand>
{
    private const decimal MaxQuantity = 99_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="ConsumeWorkOrderPartCommandValidator"/> class.</summary>
    /// <param name="products">The products.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="tenants">The tenant of the request.</param>
    public ConsumeWorkOrderPartCommandValidator(IRepository<CatalogProduct> products, IRepository<Warehouse> warehouses, ITenantProvider tenants)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(tenants);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "product_id", command.ProductId, Presence.Required);
            AssetRules.RequiredDecimalPlaces(failures, "quantity", command.Quantity, 4, 0m, MaxQuantity, minExclusive: true);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var tenantId = tenants.TenantId;
            if (command.ProductId.Value is { } product && !await products.AnyAsync(p => p.Id == product && p.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
            }

            if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }
        });
    }
}
