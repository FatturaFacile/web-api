// <copyright file="ConsumptionDailyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// One day of the trend.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Key">The day, as the breakdown key.</param>
/// <param name="Invocations">The calls.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="OutputTokens">The tokens received.</param>
/// <param name="EstimatedCost">The cost with six decimals, in the budget currency.</param>
/// <param name="PiiRedactedCount">The personal data items redacted.</param>
/// <param name="Currency">The budget currency.</param>
public sealed record ConsumptionDailyDto(
    string Date,
    string Key,
    int Invocations,
    long InputTokens,
    long OutputTokens,
    string EstimatedCost,
    int PiiRedactedCount,
    string Currency);
