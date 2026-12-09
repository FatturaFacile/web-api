// <copyright file="GenerateInsightsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Generates the predictive recommendations and runs the anomaly scan of the last 30 days now (Laravel
/// "AiInsightController@generate").
/// </summary>
public sealed record GenerateInsightsCommand : ICommand<InsightCounts>
{
    /// <summary>Gets the limit of the shared job request, from 1 to 500; it has no effect on the insights.</summary>
    public Optional<int?> Limit { get; init; }

    /// <summary>Gets a value indicating whether the anomaly scan runs too; the default is true.</summary>
    public Optional<bool?> WithAnomalyScan { get; init; }
}
