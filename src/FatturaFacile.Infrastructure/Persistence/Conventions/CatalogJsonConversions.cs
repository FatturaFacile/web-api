// <copyright file="CatalogJsonConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// JSON column conversions of the catalog entities.
/// </summary>
public static class CatalogJsonConversions
{
    private static readonly JsonSerializerOptions MeasureOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Gets the converter of the tariff measures of a customs code to a JSON array with snake_case keys.
    /// </summary>
    public static ValueConverter<List<TaricMeasure>, string> TaricMeasuresConverter { get; } = new(
        value => JsonSerializer.Serialize(value, MeasureOptions),
        json => DeserializeMeasures(json));

    /// <summary>
    /// Gets the comparer of the tariff measures.
    /// </summary>
    public static ValueComparer<List<TaricMeasure>> TaricMeasuresComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!),
        value => value.Aggregate(17, (hash, measure) => HashCode.Combine(hash, measure)),
        value => value.ToList());

    private static List<TaricMeasure> DeserializeMeasures(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<TaricMeasure>>(json, MeasureOptions) ?? [];
}
