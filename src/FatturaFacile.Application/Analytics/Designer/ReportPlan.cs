// <copyright file="ReportPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>A checked definition.</summary>
/// <param name="Source">The source of the rows.</param>
/// <param name="Dataset">The dataset as the caller may see it.</param>
/// <param name="Spec">The specification.</param>
/// <param name="Pivot">The pivot; <see langword="null"/> for a flat report.</param>
/// <param name="Calculated">The calculated measures.</param>
/// <param name="HasLayout">Whether the definition has rows or columns of its own.</param>
public sealed record ReportPlan(
    ISemanticSource Source,
    SemanticDataset Dataset,
    ReportSpec Spec,
    PivotDefinition? Pivot,
    IReadOnlyList<CalculatedField> Calculated,
    bool HasLayout);
