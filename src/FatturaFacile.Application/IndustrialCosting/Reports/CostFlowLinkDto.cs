// <copyright file="CostFlowLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>A flow between two nodes.</summary>
/// <param name="Source">The source node.</param>
/// <param name="Target">The target node.</param>
/// <param name="Value">The amount.</param>
public sealed record CostFlowLinkDto(string Source, string Target, decimal Value);
