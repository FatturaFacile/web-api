// <copyright file="VatCountryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The VAT rates of a country.</summary>
/// <param name="Country">The country code.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CashRounding">Whether the total may be rounded to 0.05.</param>
/// <param name="Rates">The rates in percent, highest first.</param>
public sealed record VatCountryDto(string Country, string Currency, bool CashRounding, IReadOnlyList<decimal> Rates);
