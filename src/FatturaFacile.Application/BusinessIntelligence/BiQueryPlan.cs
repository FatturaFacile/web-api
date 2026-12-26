// <copyright file="BiQueryPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A query checked against the catalog, ready to run.</summary>
/// <param name="Source">The rows of the dataset.</param>
/// <param name="Dataset">The dataset as the caller sees it.</param>
/// <param name="Spec">The specification; its measures are the chosen base measures only.</param>
/// <param name="Calculated">The chosen calculated measures.</param>
/// <param name="Needed">The base measures to add up: the chosen ones and those the formulas name.</param>
/// <param name="Pivot">The pivot layout, if any.</param>
public sealed record BiQueryPlan(
    ISemanticSource Source,
    SemanticDataset Dataset,
    ReportSpec Spec,
    IReadOnlyList<BiCalculatedMeasure> Calculated,
    IReadOnlyList<string> Needed,
    BiPivotLayout? Pivot);
