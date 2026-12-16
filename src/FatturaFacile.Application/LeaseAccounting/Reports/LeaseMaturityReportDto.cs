// <copyright file="LeaseMaturityReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>The maturity analysis: amounts of different currencies are never added.</summary>
/// <param name="AsOf">The date of the analysis.</param>
/// <param name="Currencies">One section per currency.</param>
public sealed record LeaseMaturityReportDto(DateOnly AsOf, IReadOnlyList<LeaseMaturitySectionDto> Currencies);
