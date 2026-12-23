// <copyright file="IntrastatSalesAdviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The advice for a category of sales.</summary>
/// <param name="Model">The model.</param>
/// <param name="QuarterlyTotals">The totals in euro of the quarters measured.</param>
/// <param name="Periodicity">"T" while no quarter exceeds the ceiling, otherwise "M".</param>
/// <param name="QuarterlyCeiling">The ceiling in euro.</param>
/// <param name="StatisticalDataRequired">Whether the monthly list carries statistical data; <see langword="null"/> for services.</param>
/// <param name="StatisticalDataThreshold">The threshold of the statistical data; <see langword="null"/> for services.</param>
public sealed record IntrastatSalesAdviceDto(
    string Model,
    IReadOnlyList<IntrastatQuarterTotalDto> QuarterlyTotals,
    string Periodicity,
    long QuarterlyCeiling,
    bool? StatisticalDataRequired,
    long? StatisticalDataThreshold);
