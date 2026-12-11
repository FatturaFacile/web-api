// <copyright file="LotGraphSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The counts of a genealogy graph.
/// </summary>
/// <param name="TotalNodes">The number of nodes.</param>
/// <param name="TotalEdges">The number of edges.</param>
/// <param name="UpstreamDepth">The number of levels upstream of the root.</param>
/// <param name="DownstreamDepth">The number of levels downstream of the root.</param>
/// <param name="RawMaterialLotsCount">The raw material lots.</param>
/// <param name="ProductionOrdersCount">The production orders.</param>
/// <param name="AffectedLotsCount">The lots of every kind.</param>
/// <param name="AffectedSerialsCount">The serial numbers.</param>
/// <param name="AffectedCustomersCount">The customers (delivery notes carry no batch number yet, so always zero).</param>
/// <param name="AffectedDdtsCount">The delivery notes (always zero).</param>
/// <param name="AffectedInvoicesCount">The invoices (always zero).</param>
/// <param name="BlockedOrQuarantinedCount">The nodes that are quarantined, blocked or expired.</param>
/// <param name="ElapsedMs">The milliseconds the graph took to build.</param>
public sealed record LotGraphSummaryDto(
    int TotalNodes,
    int TotalEdges,
    int UpstreamDepth,
    int DownstreamDepth,
    int RawMaterialLotsCount,
    int ProductionOrdersCount,
    int AffectedLotsCount,
    int AffectedSerialsCount,
    int AffectedCustomersCount,
    int AffectedDdtsCount,
    int AffectedInvoicesCount,
    int BlockedOrQuarantinedCount,
    double ElapsedMs);
