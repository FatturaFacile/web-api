// <copyright file="ListBillingPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Lists the billing plans with their items, newest first, optionally of one sales order or in one status (Laravel
/// "BillingPlanController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="SalesOrderId">Restricts the list to the plans of one order.</param>
/// <param name="Status">Restricts the list to one status.</param>
public sealed record ListBillingPlansQuery(GridRequest Grid, Guid? SalesOrderId = null, string? Status = null)
    : IQuery<GridResult<BillingPlanDto>>;
