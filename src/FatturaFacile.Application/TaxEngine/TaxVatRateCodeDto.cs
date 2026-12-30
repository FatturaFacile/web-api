// <copyright file="TaxVatRateCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A VAT code with its rate history.</summary>
/// <param name="Id">The code.</param>
/// <param name="Code">The code string.</param>
/// <param name="CountryJurisdiction">The jurisdiction.</param>
/// <param name="TaxCategory">The category.</param>
/// <param name="IsActive">Whether it is in use.</param>
/// <param name="IsGlobal">Whether it is shared reference data.</param>
/// <param name="Name">The name in the language of the request.</param>
/// <param name="MandatoryInvoiceLegalWording">The wording in the language of the request.</param>
/// <param name="Translations">The texts by language.</param>
/// <param name="RateOnDate">The rate on the asked day.</param>
/// <param name="Intervals">The rate history.</param>
public sealed record TaxVatRateCodeDto(
    Guid Id,
    string Code,
    string CountryJurisdiction,
    string TaxCategory,
    bool IsActive,
    bool IsGlobal,
    string Name,
    string? MandatoryInvoiceLegalWording,
    IReadOnlyList<TaxVatRateTextDto> Translations,
    decimal? RateOnDate,
    IReadOnlyList<TaxVatRateIntervalRowDto> Intervals);
