// <copyright file="CheckSalesOrderAtpQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Checks the availability to promise of candidate order lines before the order is saved
/// ("POST /api/v1/sales-orders/atp-check"). Inventory tracking is not ported yet: every product counts as a product without
/// inventory tracking, always promisable today.
/// </summary>
/// <param name="Lines">The candidate lines (1 to 200).</param>
/// <param name="WarehouseId">The warehouse of the lines that name none, which must belong to the tenant.</param>
public sealed record CheckSalesOrderAtpQuery(IReadOnlyList<AtpCheckLineInput>? Lines, Guid? WarehouseId) : IQuery<IReadOnlyList<AtpCheckResultDto>>;
