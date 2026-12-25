// <copyright file="DssScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The balanced scorecard.</summary>
/// <param name="Financial">The financial indicators.</param>
/// <param name="Customer">The customer indicators.</param>
/// <param name="Efficiency">The efficiency indicators.</param>
public sealed record DssScorecardDto(IReadOnlyList<DssKpiDto> Financial, IReadOnlyList<DssKpiDto> Customer, IReadOnlyList<DssKpiDto> Efficiency);
