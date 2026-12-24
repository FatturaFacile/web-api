// <copyright file="ExchangeRatesStoredDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The outcome of an import of rates.</summary>
/// <param name="Stored">The number of rates stored.</param>
public sealed record ExchangeRatesStoredDto(
    int Stored);
