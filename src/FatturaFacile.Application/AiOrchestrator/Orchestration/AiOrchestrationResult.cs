// <copyright file="AiOrchestrationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// What every module gets back from the orchestrator, whatever vendor answered (Laravel "AiOrchestrationResult").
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
/// <param name="Status">The outcome, one of <see cref="FatturaFacile.Domain.AiOrchestrator.InvocationStatuses"/>.</param>
/// <param name="FallbackUsed">Whether the fallback answered.</param>
/// <param name="Embeddings">The vectors of an embedding call.</param>
public sealed record AiOrchestrationResult(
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
    bool FallbackUsed,
    IReadOnlyList<IReadOnlyList<double>> Embeddings);
