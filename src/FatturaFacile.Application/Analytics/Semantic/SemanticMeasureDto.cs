// <copyright file="SemanticMeasureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A measure of a dataset.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Unit">The unit.</param>
public sealed record SemanticMeasureDto(string Key, string Label, string Unit);
