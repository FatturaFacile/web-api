// <copyright file="ProRataDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The allocation of a supply across the rate intervals of its service period.</summary>
/// <param name="IsProRataSplit">Whether it was split.</param>
/// <param name="BoundaryDates">The first day of every interval after the first.</param>
/// <param name="AllocationMethod">The method.</param>
/// <param name="TotalUnits">The units.</param>
/// <param name="TotalNetAmount">Net.</param>
/// <param name="TotalVatAmount">VAT.</param>
/// <param name="TotalGrossAmount">Gross.</param>
/// <param name="RoundingAdjustment">The effect of the rounding of the VAT.</param>
/// <param name="Lines">The parts.</param>
public sealed record ProRataDto(
    bool IsProRataSplit,
    IReadOnlyList<DateOnly> BoundaryDates,
    string AllocationMethod,
    int TotalUnits,
    decimal TotalNetAmount,
    decimal TotalVatAmount,
    decimal TotalGrossAmount,
    decimal RoundingAdjustment,
    IReadOnlyList<TaxLineDto> Lines);
