// <copyright file="GanttBaselineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Baselines;

namespace FatturaFacile.Application.ProjectManagement.Schedule;

/// <summary>The baseline the chart is compared with.</summary>
/// <param name="Baseline">The baseline.</param>
/// <param name="Summary">The totals.</param>
public sealed record GanttBaselineDto(BaselineHeaderDto Baseline, VarianceSummaryDto Summary);
