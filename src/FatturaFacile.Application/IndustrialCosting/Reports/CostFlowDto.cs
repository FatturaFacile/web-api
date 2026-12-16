// <copyright file="CostFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>The cost flow (Sankey) graph of a run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="Nodes">The nodes.</param>
/// <param name="Links">The links, without cycles.</param>
public sealed record CostFlowDto(Guid RunId, IReadOnlyList<CostFlowNodeDto> Nodes, IReadOnlyList<CostFlowLinkDto> Links);
