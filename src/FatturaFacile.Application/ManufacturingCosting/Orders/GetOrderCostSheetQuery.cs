// <copyright file="GetOrderCostSheetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Reads the cost sheet of an order.</summary>
/// <param name="OrderId">The order.</param>
public sealed record GetOrderCostSheetQuery(Guid OrderId) : IQuery<CostSheet>;
