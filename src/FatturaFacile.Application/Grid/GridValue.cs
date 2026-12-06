// <copyright file="GridValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// A distinct value of a grid column with the number of rows holding it.
/// </summary>
/// <param name="Value">The value as text, or <see langword="null"/> for the empty cells.</param>
/// <param name="Count">The number of rows.</param>
public sealed record GridValue(
    [property: JsonPropertyName("value")] string? Value,
    [property: JsonPropertyName("count")] int Count);
