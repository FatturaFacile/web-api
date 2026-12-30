// <copyright file="EquityColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A component of the equity.</summary>
/// <param name="Key">The key.</param>
/// <param name="LabelKey">The translation key.</param>
public sealed record EquityColumnDto(string Key, string LabelKey);
