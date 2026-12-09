// <copyright file="ConsumptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// Consumption, cost and privacy telemetry of a company.
/// </summary>
/// <param name="Period">The period.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Budget">The budget utilisation.</param>
/// <param name="ByCapability">The breakdown by capability.</param>
/// <param name="ByProvider">The breakdown by provider.</param>
/// <param name="ByModel">The breakdown by model.</param>
/// <param name="ByStatus">The breakdown by status.</param>
/// <param name="Daily">The daily trend, oldest first.</param>
public sealed record ConsumptionDto(
    ConsumptionPeriodDto Period,
    ConsumptionTotalsDto Totals,
    ConsumptionBudgetDto Budget,
    IReadOnlyList<ConsumptionBreakdownDto> ByCapability,
    IReadOnlyList<ConsumptionBreakdownDto> ByProvider,
    IReadOnlyList<ConsumptionBreakdownDto> ByModel,
    IReadOnlyList<ConsumptionBreakdownDto> ByStatus,
    IReadOnlyList<ConsumptionDailyDto> Daily);
