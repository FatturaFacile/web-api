// <copyright file="TaxLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The part of a supply that falls in one rate interval.</summary>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="Days">The days.</param>
/// <param name="AllocationUnits">The units of the allocation method.</param>
/// <param name="AllocationShare">The share in percent.</param>
/// <param name="VatCode">The code.</param>
/// <param name="RatePercent">The rate.</param>
/// <param name="NetAmount">Net.</param>
/// <param name="VatAmount">VAT.</param>
/// <param name="GrossAmount">Gross.</param>
/// <param name="EstvFormCodeCh">The AFC / ESTV cipher.</param>
/// <param name="SdiNaturaCodeIt">The SDI Natura.</param>
public sealed record TaxLineDto(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    int Days,
    int AllocationUnits,
    decimal AllocationShare,
    string VatCode,
    decimal RatePercent,
    decimal NetAmount,
    decimal VatAmount,
    decimal GrossAmount,
    string? EstvFormCodeCh,
    string? SdiNaturaCodeIt);
