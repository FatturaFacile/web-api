// <copyright file="ListOrderLedgersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Lists the order cost ledgers, latest change first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Search">A part of the order number.</param>
public sealed record ListOrderLedgersQuery(GridRequest Grid, string? Status, string? Search) : IQuery<GridResult<OrderCostLedgerDto>>;
