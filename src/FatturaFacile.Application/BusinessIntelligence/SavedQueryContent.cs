// <copyright file="SavedQueryContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.BusinessIntelligence;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Reads and writes the query held by a saved query.</summary>
public static class SavedQueryContent
{
    /// <summary>Gets the stored query.</summary>
    /// <param name="query">The saved query.</param>
    /// <returns>The query to check and run.</returns>
    public static BiQueryDefinition Read(BiSavedQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new BiQueryDefinition(
            query.Dataset,
            Element(query.SpecJson),
            query.CalculatedMeasuresJson is { } keys ? JsonSerializer.Deserialize<List<string>>(keys) : [],
            query.PivotJson is { } pivot ? Element(pivot) : null);
    }

    /// <summary>Stores a checked query.</summary>
    /// <param name="query">The saved query.</param>
    /// <param name="plan">The checked query.</param>
    public static void Write(BiSavedQuery query, BiQueryPlan plan)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(plan);
        query.Dataset = plan.Dataset.Key;
        query.SpecJson = plan.Spec.ToJson();
        query.CalculatedMeasuresJson = JsonSerializer.Serialize(plan.Calculated.Select(m => m.Key));
        query.PivotJson = plan.Pivot is null ? null : JsonSerializer.Serialize(plan.Pivot);
    }

    private static JsonElement Element(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
