// <copyright file="FrontierClassification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of the classification: the regime the data point to, the one in force and the anomalies as codes.</summary>
public sealed record FrontierClassification
{
    /// <summary>Gets the regime the data point to.</summary>
    public string SuggestedRegime { get; init; } = string.Empty;

    /// <summary>Gets the regime in force (the stored one, else the suggested one).</summary>
    public string EffectiveRegime { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the regime in force is the suggested one.</summary>
    public bool RegimeMatches => string.Equals(SuggestedRegime, EffectiveRegime, StringComparison.Ordinal);

    /// <summary>Gets the anomalies as codes the UI translates.</summary>
    public IReadOnlyList<string> Issues { get; init; } = [];
}
