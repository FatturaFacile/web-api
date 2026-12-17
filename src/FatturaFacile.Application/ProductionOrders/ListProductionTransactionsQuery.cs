// <copyright file="ListProductionTransactionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The material movements and confirmations of an order.</summary>
/// <param name="Id">The order.</param>
public sealed record ListProductionTransactionsQuery(Guid Id) : IQuery<ProductionTransactionsDto>;
