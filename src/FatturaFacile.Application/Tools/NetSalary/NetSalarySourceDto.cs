// <copyright file="NetSalarySourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>How the withholding tax of a regular month was found.</summary>
/// <param name="TariffCode">The tariff code used, or the one asked for when there is no tariff; empty with a manual rate.</param>
/// <param name="RatePercent">The rate, when there is one.</param>
/// <param name="DeterminingIncome">The monthly income the rate was read at.</param>
/// <param name="MinimumTaxApplied">Whether the minimum tax of the tariff is higher than the rate gives.</param>
/// <param name="Manual">Whether the rate was entered by hand.</param>
public sealed record NetSalarySourceDto(
    string TariffCode,
    decimal? RatePercent,
    decimal DeterminingIncome,
    bool MinimumTaxApplied,
    bool Manual);
