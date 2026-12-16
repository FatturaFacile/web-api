// <copyright file="CostFlowNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>A node of the cost flow graph.</summary>
/// <param name="Id">The node.</param>
/// <param name="Kind">The kind: primary, center, pool, product or margin.</param>
/// <param name="Label">The label.</param>
public sealed record CostFlowNodeDto(string Id, string Kind, string Label);
