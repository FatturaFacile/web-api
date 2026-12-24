// <copyright file="TaxCatalogEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A value of a catalogue with its label.</summary>
/// <param name="Value">The value.</param>
/// <param name="Label">The label.</param>
public sealed record TaxCatalogEntryDto(
    string Value,
    string Label);
