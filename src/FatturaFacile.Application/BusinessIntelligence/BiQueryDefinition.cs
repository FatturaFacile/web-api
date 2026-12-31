// <copyright file="BiQueryDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A query as sent or stored, not yet checked.</summary>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Spec">The specification of the semantic layer.</param>
/// <param name="CalculatedMeasures">The keys of the calculated measures.</param>
/// <param name="Pivot">The pivot layout.</param>
public sealed record BiQueryDefinition(
    string Dataset,
    JsonElement? Spec,
    IReadOnlyList<string>? CalculatedMeasures,
    JsonElement? Pivot);
