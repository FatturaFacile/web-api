// <copyright file="SettlementActual.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The actual cost of an order and what leaves it for the secondary outputs.</summary>
/// <param name="Material">The material.</param>
/// <param name="Labor">The labor.</param>
/// <param name="Machine">The machine cost.</param>
/// <param name="Subcontracting">The subcontracting.</param>
/// <param name="Overhead">The overhead.</param>
/// <param name="GrossTotal">The total charged.</param>
/// <param name="ByProductCredit">The by-product credit.</param>
/// <param name="CoProductAllocated">The cost of the co-products.</param>
/// <param name="MainProduct">The cost of the main product.</param>
public sealed record SettlementActual(
    decimal Material,
    decimal Labor,
    decimal Machine,
    decimal Subcontracting,
    decimal Overhead,
    decimal GrossTotal,
    decimal ByProductCredit,
    decimal CoProductAllocated,
    decimal MainProduct);
