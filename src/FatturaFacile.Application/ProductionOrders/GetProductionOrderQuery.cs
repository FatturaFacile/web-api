// <copyright file="GetProductionOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Reads a production order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetProductionOrderQuery(Guid Id) : IQuery<ProductionOrderDto>;
