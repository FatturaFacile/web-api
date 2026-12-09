// <copyright file="UsageProviderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The token and cost telemetry of one provider in a period.
/// </summary>
/// <param name="Provider">The provider.</param>
/// <param name="Calls">The model calls.</param>
/// <param name="PromptTokens">The tokens of the prompts.</param>
/// <param name="CompletionTokens">The tokens of the answers.</param>
/// <param name="TotalTokens">All the tokens.</param>
/// <param name="CostUsd">The cost in US dollars, to four decimals.</param>
/// <param name="CacheHits">The calls answered from the cache.</param>
/// <param name="Failures">The calls that did not succeed.</param>
public sealed record UsageProviderDto(string Provider, int Calls, long PromptTokens, long CompletionTokens, long TotalTokens, decimal CostUsd, int CacheHits, int Failures);
