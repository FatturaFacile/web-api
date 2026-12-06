// <copyright file="GetProcurementOpenOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Analytics;

/// <summary>
/// Lists the orders that still wait for goods with the value left to receive ("GET /procurement/analytics/open-orders").
/// </summary>
public sealed record GetProcurementOpenOrdersQuery : IQuery<IReadOnlyList<OpenOrderDto>>;
