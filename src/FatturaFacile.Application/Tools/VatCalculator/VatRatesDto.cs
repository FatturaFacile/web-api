// <copyright file="VatRatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The VAT rates in force on a day.</summary>
/// <param name="OnDate">The day.</param>
/// <param name="Countries">The countries.</param>
public sealed record VatRatesDto(DateOnly OnDate, IReadOnlyList<VatCountryDto> Countries);
