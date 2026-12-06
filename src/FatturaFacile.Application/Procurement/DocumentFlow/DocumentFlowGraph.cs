// <copyright file="DocumentFlowGraph.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The nodes and the edges of a flow.
/// </summary>
/// <param name="Nodes">The documents.</param>
/// <param name="Edges">The links.</param>
/// <param name="Orders">The orders of the flow, whose quantities are read next.</param>
public sealed record DocumentFlowGraph(IReadOnlyList<DocumentFlowNodeDto> Nodes, IReadOnlyList<DocumentFlowEdgeDto> Edges, IReadOnlyList<PurchaseOrder> Orders);
