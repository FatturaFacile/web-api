// <copyright file="LotGraphDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The genealogy graph of a lot: the nodes and edges upstream (suppliers, production orders and component lots) and downstream
/// (stock, serial numbers, production orders and derived lots).
/// </summary>
/// <param name="Root">The subject.</param>
/// <param name="Direction">The direction that was walked ("backward", "forward" or "both").</param>
/// <param name="Nodes">The nodes.</param>
/// <param name="Edges">The edges.</param>
/// <param name="Summary">The counts.</param>
public sealed record LotGraphDto(LotGraphRootDto Root, string Direction, IReadOnlyList<LotGraphNodeDto> Nodes, IReadOnlyList<LotGraphEdgeDto> Edges, LotGraphSummaryDto Summary);
