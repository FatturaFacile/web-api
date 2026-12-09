// <copyright file="ConsumptionTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// The totals of a consumption report; the cost is in the budget currency.
/// </summary>
/// <param name="Invocations">The calls, blocked ones included.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="OutputTokens">The tokens received.</param>
/// <param name="TotalTokens">The tokens in all.</param>
/// <param name="EstimatedCost">The cost with six decimals.</param>
/// <param name="Currency">The budget currency.</param>
/// <param name="AverageLatencyMs">The average latency of the calls that have one.</param>
/// <param name="PiiRedactedCount">The personal data items redacted.</param>
/// <param name="CacheHits">The calls answered from the cache.</param>
/// <param name="CacheHitRate">The percentage of calls answered from the cache.</param>
public sealed record ConsumptionTotalsDto(
    int Invocations,
    long InputTokens,
    long OutputTokens,
    long TotalTokens,
    string EstimatedCost,
    string Currency,
    int AverageLatencyMs,
    int PiiRedactedCount,
    int CacheHits,
    decimal CacheHitRate);
