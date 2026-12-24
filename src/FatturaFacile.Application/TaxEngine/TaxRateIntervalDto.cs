// <copyright file="TaxRateIntervalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A validity interval of a rate.</summary>
/// <param name="Id">The interval.</param>
/// <param name="VatCode">The code.</param>
/// <param name="ValidFromDate">The first day.</param>
/// <param name="ValidToDate">The last day.</param>
/// <param name="PercentageRate">The rate in percent.</param>
/// <param name="EstvFormCodeCh">The AFC / ESTV cipher.</param>
/// <param name="SdiNaturaCodeIt">The SDI Natura.</param>
public sealed record TaxRateIntervalDto(
    Guid Id,
    string VatCode,
    DateOnly ValidFromDate,
    DateOnly? ValidToDate,
    decimal PercentageRate,
    string? EstvFormCodeCh,
    string? SdiNaturaCodeIt);
