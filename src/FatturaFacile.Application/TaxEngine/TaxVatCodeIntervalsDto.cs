// <copyright file="TaxVatCodeIntervalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A VAT code with its intervals after a change.</summary>
/// <param name="Id">The code; the copy of the company when a shared code was changed.</param>
/// <param name="Code">The code string.</param>
/// <param name="CountryJurisdiction">The jurisdiction.</param>
/// <param name="TaxCategory">The category.</param>
/// <param name="IsGlobal">Whether it is shared reference data.</param>
/// <param name="Intervals">The rate history.</param>
public sealed record TaxVatCodeIntervalsDto(
    Guid Id,
    string Code,
    string CountryJurisdiction,
    string TaxCategory,
    bool IsGlobal,
    IReadOnlyList<TaxVatRateIntervalRowDto> Intervals);
