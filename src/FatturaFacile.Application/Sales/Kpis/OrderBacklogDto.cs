// <copyright file="OrderBacklogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// The order backlog: the open orders (confirmed up to in fulfillment, on hold included).
/// </summary>
/// <param name="OpenOrders">The number of open orders.</param>
/// <param name="OpenLines">The number of lines with a quantity still to deliver.</param>
/// <param name="OpenNetValue">The net value still to deliver, at the net price of each line (two decimals).</param>
public sealed record OrderBacklogDto(int OpenOrders, int OpenLines, decimal OpenNetValue);
