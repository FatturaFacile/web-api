// <copyright file="TaxProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The agricultural tax profile of a country.
/// </summary>
/// <param name="Country">The country.</param>
/// <param name="Regime">The VAT regime.</param>
/// <param name="CompensationOverrides">The compensation percentages of the tenant by product kind.</param>
/// <param name="AnnualTurnover">The annual turnover.</param>
/// <param name="CompensationDefaults">The statutory compensation percentages.</param>
public sealed record TaxProfileDto(
    string Country,
    string Regime,
    IReadOnlyDictionary<string, decimal> CompensationOverrides,
    decimal AnnualTurnover,
    IReadOnlyDictionary<string, decimal> CompensationDefaults);
