// <copyright file="SalesOrderWarehouseRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// The warehouse rule of the availability and reservation requests (Laravel "SalesOrderWarehouseRequest"): a warehouse that is
/// named must belong to the tenant (see <see cref="Inventory.Warehouses.WarehouseRuleExtensions"/>).
/// </summary>
public static class SalesOrderWarehouseRules
{
    /// <summary>
    /// The error key of the warehouse.
    /// </summary>
    public const string Field = Inventory.Warehouses.WarehouseRuleExtensions.Field;

    /// <summary>
    /// The message of a warehouse that does not exist.
    /// </summary>
    public const string InvalidMessage = Inventory.Warehouses.WarehouseRuleExtensions.InvalidMessage;
}
