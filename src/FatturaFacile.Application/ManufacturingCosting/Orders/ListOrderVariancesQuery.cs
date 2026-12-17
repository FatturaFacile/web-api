// <copyright file="ListOrderVariancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Lists the stored variances of an order, the order row first.</summary>
/// <param name="OrderId">The order.</param>
public sealed record ListOrderVariancesQuery(Guid OrderId) : IQuery<IReadOnlyList<VarianceBreakdownDto>>;
