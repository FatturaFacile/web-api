// <copyright file="InsightsDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Suggestions;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// The Predictive Insights and Anomaly Center in one call.
/// </summary>
/// <param name="CashFlow">The cash flow projection with its confidence bands; <see langword="null"/> when no forecast was run.</param>
/// <param name="PaymentRisk">The ten customers with the worst payment risk.</param>
/// <param name="Recommendations">The open recommendations (cash alert, late payment, churn, reorder), the most urgent first.</param>
/// <param name="Anomalies">The open anomaly alerts, the most urgent first.</param>
public sealed record InsightsDashboardDto(
    CashFlowProjection? CashFlow,
    IReadOnlyList<PaymentBehaviour> PaymentRisk,
    IReadOnlyList<SuggestionDto> Recommendations,
    IReadOnlyList<SuggestionDto> Anomalies);
