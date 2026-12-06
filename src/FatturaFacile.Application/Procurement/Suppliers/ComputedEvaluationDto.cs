// <copyright file="ComputedEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// An evaluation computed from the deliveries and orders of a period.
/// </summary>
/// <param name="Id">The evaluation.</param>
/// <param name="SupplierId">The evaluated supplier.</param>
/// <param name="EvaluationPeriodStart">The first day of the period, as "yyyy-MM-dd".</param>
/// <param name="EvaluationPeriodEnd">The last day of the period, as "yyyy-MM-dd".</param>
/// <param name="OnTimeDeliveryRate">The on-time delivery rate, with two decimals.</param>
/// <param name="QualityAcceptanceRate">The quality acceptance rate, with two decimals.</param>
/// <param name="PriceCompetitivenessScore">The price competitiveness score, with two decimals.</param>
/// <param name="OverallRating">The overall rating letter.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record ComputedEvaluationDto(
    Guid Id,
    Guid SupplierId,
    string EvaluationPeriodStart,
    string EvaluationPeriodEnd,
    string OnTimeDeliveryRate,
    string QualityAcceptanceRate,
    string PriceCompetitivenessScore,
    string OverallRating);
