// <copyright file="CostSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The cost sheet of an order.</summary>
/// <param name="Order">The order.</param>
/// <param name="Ledger">The ledger, when open.</param>
/// <param name="Buckets">The buckets.</param>
/// <param name="WipBalance">The balance.</param>
/// <param name="PlannedUnitCost">The planned unit cost.</param>
/// <param name="ActualUnitCost">The actual unit cost.</param>
/// <param name="Waterfall">The waterfall.</param>
/// <param name="Settlement">The settlement preview.</param>
/// <param name="IsSettled">Whether the order is settled.</param>
public sealed record CostSheet(
    CostSheetOrder Order,
    OrderCostLedgerDto? Ledger,
    IReadOnlyList<CostBucket> Buckets,
    decimal WipBalance,
    decimal PlannedUnitCost,
    decimal ActualUnitCost,
    IReadOnlyList<WaterfallStep> Waterfall,
    SettlementPlan? Settlement,
    bool IsSettled);
