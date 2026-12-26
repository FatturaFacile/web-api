// <copyright file="BiDatasetMeasureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A calculated measure as listed inside its dataset.</summary>
/// <param name="Key">The measure key.</param>
/// <param name="Label">The name.</param>
/// <param name="Unit">The unit.</param>
/// <param name="Formula">The formula.</param>
public sealed record BiDatasetMeasureDto(string Key, string Label, string Unit, string Formula);
