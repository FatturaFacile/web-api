// <copyright file="CalculatedField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>A measure calculated from the other measures of a cell.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Formula">The formula.</param>
/// <param name="Format">The format.</param>
public sealed record CalculatedField(
    [property: JsonPropertyName("key")] string Key,
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("formula")] string Formula,
    [property: JsonPropertyName("format")] string Format);
