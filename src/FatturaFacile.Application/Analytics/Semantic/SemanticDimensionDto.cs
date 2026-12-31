// <copyright file="SemanticDimensionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A dimension of a dataset.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Type">The type.</param>
/// <param name="Operators">The filter operators.</param>
/// <param name="Granularities">The granularities of a date.</param>
public sealed record SemanticDimensionDto(
    string Key,
    string Label,
    string Type,
    IReadOnlyList<string> Operators,
    IReadOnlyList<string> Granularities);
