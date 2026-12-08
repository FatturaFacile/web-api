// <copyright file="FiscalVatRatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The VAT rates in force on a date.
/// </summary>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
/// <param name="Rates">The percentages keyed by rate code.</param>
public sealed record FiscalVatRatesDto(string Country, DateOnly On, IReadOnlyDictionary<string, string> Rates);
