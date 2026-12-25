// <copyright file="EquityRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A movement of the equity.</summary>
/// <param name="Key">The key.</param>
/// <param name="LabelKey">The translation key.</param>
/// <param name="Cells">The amounts by component.</param>
/// <param name="Total">The sum.</param>
public sealed record EquityRowDto(string Key, string LabelKey, IReadOnlyDictionary<string, string> Cells, string Total);
