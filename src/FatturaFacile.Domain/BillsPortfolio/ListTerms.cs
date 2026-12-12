// <copyright file="ListTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The bank terms of a presentation list.
/// </summary>
/// <param name="PresentationDate">The presentation date.</param>
/// <param name="DiscountRatePercentage">The yearly discount rate.</param>
/// <param name="AdvancePercentage">The advance of an SBF list, 100 otherwise.</param>
/// <param name="ValueDays">The value days of the bank.</param>
/// <param name="CommissionPercentage">The commission on the nominal.</param>
/// <param name="CommissionFixedPerEffect">The fixed commission per effect.</param>
public sealed record ListTerms(
    DateOnly PresentationDate,
    decimal DiscountRatePercentage,
    decimal AdvancePercentage,
    int ValueDays,
    decimal CommissionPercentage,
    decimal CommissionFixedPerEffect);
