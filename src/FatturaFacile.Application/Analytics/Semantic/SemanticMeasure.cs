// <copyright file="SemanticMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>An allow-listed measure of a dataset.</summary>
/// <param name="Key">The key; also the key of the value in a row.</param>
/// <param name="Label">The English label.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Aggregation">How values are combined.</param>
/// <param name="RequiresWrite">Whether only roles that can write the module see it.</param>
/// <param name="LabelKey">The last part of the translation key of the label; the key when omitted.</param>
public sealed record SemanticMeasure(
    string Key,
    string Label,
    string Unit,
    MeasureAggregation Aggregation = MeasureAggregation.Sum,
    bool RequiresWrite = false,
    string? LabelKey = null)
{
    /// <summary>Gets a value indicating whether the values of different groups can be added up.</summary>
    public bool IsAdditive => Aggregation is MeasureAggregation.Sum or MeasureAggregation.SumOrZero or MeasureAggregation.Count;
}
