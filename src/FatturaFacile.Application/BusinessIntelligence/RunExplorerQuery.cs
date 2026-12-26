// <copyright file="RunExplorerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Runs a query of the explorer without saving it.</summary>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Spec">The specification.</param>
/// <param name="CalculatedMeasures">The keys of the calculated measures.</param>
/// <param name="Pivot">The pivot layout.</param>
public sealed record RunExplorerQuery(string? Dataset, JsonElement? Spec, IReadOnlyList<string>? CalculatedMeasures, JsonElement? Pivot)
    : IQuery<BiQueryOutcomeDto>;
