// <copyright file="ProductionSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>What the manufacturing module executes when an order is settled: co-product receipts, finished goods valuation, variance posting and close.</summary>
/// <param name="OrderId">The order.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="ValuationMethod">The effective valuation method.</param>
/// <param name="ResidualWip">The work in progress left after the co-products.</param>
/// <param name="TotalVariance">The total variance.</param>
/// <param name="CoProducts">The co-products to receive.</param>
public sealed record ProductionSettlement(
    Guid OrderId,
    DateOnly PostingDate,
    string ValuationMethod,
    decimal ResidualWip,
    decimal TotalVariance,
    IReadOnlyList<CoProductReceipt> CoProducts);
