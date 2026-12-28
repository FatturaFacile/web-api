// <copyright file="PivotInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>What a matrix is built from.</summary>
/// <param name="Source">The source of the rows.</param>
/// <param name="Dataset">The restricted, translated dataset.</param>
/// <param name="Spec">The specification: its groupings are the rows then the columns.</param>
/// <param name="Pivot">The pivot.</param>
/// <param name="Calculated">The calculated values.</param>
/// <param name="Today">Today.</param>
public sealed record PivotInput(
    ISemanticSource Source,
    SemanticDataset Dataset,
    ReportSpec Spec,
    PivotDefinition Pivot,
    IReadOnlyList<CalculatedField> Calculated,
    DateOnly Today);
