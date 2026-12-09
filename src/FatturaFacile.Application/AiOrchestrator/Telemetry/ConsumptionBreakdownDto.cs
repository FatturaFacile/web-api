// <copyright file="ConsumptionBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// One line of a breakdown by capability, provider, model or status.
/// </summary>
/// <param name="Key">The capability, provider, model or status.</param>
/// <param name="Invocations">The calls.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="OutputTokens">The tokens received.</param>
/// <param name="EstimatedCost">The cost with six decimals, in the budget currency.</param>
/// <param name="PiiRedactedCount">The personal data items redacted.</param>
/// <param name="Currency">The budget currency.</param>
public sealed record ConsumptionBreakdownDto(
    string Key,
    int Invocations,
    long InputTokens,
    long OutputTokens,
    string EstimatedCost,
    int PiiRedactedCount,
    string Currency);
