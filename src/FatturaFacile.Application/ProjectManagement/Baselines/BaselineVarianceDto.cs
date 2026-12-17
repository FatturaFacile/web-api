// <copyright file="BaselineVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>The variance of the current WBS against a baseline.</summary>
/// <param name="Baseline">The baseline.</param>
/// <param name="Nodes">The nodes.</param>
/// <param name="Summary">The totals.</param>
public sealed record BaselineVarianceDto(BaselineHeaderDto Baseline, IReadOnlyList<VarianceNodeDto> Nodes, VarianceSummaryDto Summary);
