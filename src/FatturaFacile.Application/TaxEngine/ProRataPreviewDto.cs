// <copyright file="ProRataPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The preview of the pro rata temporis split of an amount.</summary>
/// <param name="VatCode">The code.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalDays">The calendar days of the period.</param>
/// <param name="Intervals">The rate intervals the period crosses.</param>
/// <param name="IsProRataSplit">Whether it was split.</param>
/// <param name="BoundaryDates">The first day of every interval after the first.</param>
/// <param name="AllocationMethod">The method.</param>
/// <param name="TotalUnits">The units.</param>
/// <param name="TotalNetAmount">Net.</param>
/// <param name="TotalVatAmount">VAT.</param>
/// <param name="TotalGrossAmount">Gross.</param>
/// <param name="RoundingAdjustment">The effect of the rounding of the VAT.</param>
/// <param name="Lines">The parts.</param>
public sealed record ProRataPreviewDto(
    TaxVatCodeDto VatCode,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    string Currency,
    int TotalDays,
    IReadOnlyList<TaxRateIntervalDto> Intervals,
    bool IsProRataSplit,
    IReadOnlyList<DateOnly> BoundaryDates,
    string AllocationMethod,
    int TotalUnits,
    decimal TotalNetAmount,
    decimal TotalVatAmount,
    decimal TotalGrossAmount,
    decimal RoundingAdjustment,
    IReadOnlyList<TaxLineDto> Lines);
