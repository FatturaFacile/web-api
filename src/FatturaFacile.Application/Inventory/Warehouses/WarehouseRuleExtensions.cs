// <copyright file="WarehouseRuleExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The Laravel rule "tenantOwns('warehouses')" of the requests that name a warehouse: a value must be a warehouse of the
/// active tenant (the repository only sees the rows of the tenant), and no value passes.
/// </summary>
public static class WarehouseRuleExtensions
{
    /// <summary>
    /// The error key of a warehouse.
    /// </summary>
    public const string Field = "warehouse_id";

    /// <summary>
    /// The message of a warehouse that does not exist.
    /// </summary>
    public const string InvalidMessage = "The selected warehouse id is invalid.";

    /// <summary>
    /// Requires an optional warehouse identifier, when sent, to be a warehouse of the tenant.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="ruleBuilder">The rule builder of the identifier.</param>
    /// <param name="warehouses">The warehouse repository.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, Guid?> MustBeTenantWarehouse<T>(this IRuleBuilder<T, Guid?> ruleBuilder, IRepository<Warehouse> warehouses)
    {
        ArgumentNullException.ThrowIfNull(ruleBuilder);
        ArgumentNullException.ThrowIfNull(warehouses);
        return ruleBuilder
            .MustAsync(async (id, cancellationToken) => id is not { } value || await warehouses.AnyAsync(w => w.Id == value, cancellationToken).ConfigureAwait(false))
            .WithMessage(InvalidMessage)
            .OverridePropertyName(Field);
    }
}
