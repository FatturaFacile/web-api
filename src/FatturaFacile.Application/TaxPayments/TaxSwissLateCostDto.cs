// <copyright file="TaxSwissLateCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The interest of a late Swiss payment.</summary>
/// <param name="DefaultInterestRate">The default rate.</param>
/// <param name="RemunerativeInterestRate">The remunerative rate.</param>
/// <param name="DayBasis">The days of the interest year.</param>
/// <param name="DefaultInterest">The default interest.</param>
/// <param name="RemunerativeInterest">The remunerative interest.</param>
/// <param name="Lines">The details.</param>
public sealed record TaxSwissLateCostDto(
    decimal DefaultInterestRate,
    decimal RemunerativeInterestRate,
    int DayBasis,
    decimal DefaultInterest,
    decimal RemunerativeInterest,
    IReadOnlyList<TaxSwissInterestLineDto> Lines);
