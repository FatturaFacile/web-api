// <copyright file="DispatchResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// The answer of the orchestrator to a dispatched prompt (Laravel "AiOrchestrationResult::toArray").
/// </summary>
/// <param name="Content">The text of the answer.</param>
/// <param name="Provider">The provider that answered.</param>
/// <param name="Model">The model that answered.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="OutputTokens">The tokens received.</param>
/// <param name="Cost">The estimated cost with six decimals.</param>
/// <param name="Currency">The currency of the cost.</param>
/// <param name="LatencyMs">The duration of the call in milliseconds.</param>
/// <param name="PiiRedactedCount">How many personal data items were hidden before the call.</param>
/// <param name="CacheHit">Whether the answer came from the cache.</param>
/// <param name="Status">The outcome: Success, DegradedLocal or FallbackSuccess.</param>
/// <param name="FallbackUsed">Whether the fallback answered.</param>
public sealed record DispatchResultDto(
    string Content,
    string Provider,
    string Model,
    int InputTokens,
    int OutputTokens,
    string Cost,
    string Currency,
    int LatencyMs,
    int PiiRedactedCount,
    bool CacheHit,
    string Status,
    bool FallbackUsed);
