// <copyright file="LotGraphRootDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// The subject of a genealogy graph.
/// </summary>
/// <param name="Id">The lot.</param>
/// <param name="NodeId">The identifier of the root node of the graph ("lot:" and the lot).</param>
/// <param name="Type">The kind of subject (always "lot").</param>
/// <param name="Label">The label.</param>
/// <param name="Code">The lot number.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="ComplianceStatus">The effective compliance status.</param>
public sealed record LotGraphRootDto(Guid Id, string NodeId, string Type, string Label, string Code, string? Sku, string? ItemName, string ComplianceStatus);
