// <copyright file="UsageSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The token and cost telemetry of a period, by provider.
/// </summary>
/// <param name="ByProvider">The telemetry of every provider that was called.</param>
/// <param name="TotalTokens">All the tokens.</param>
/// <param name="TotalCostUsd">The cost in US dollars, to four decimals.</param>
public sealed record UsageSummaryDto(IReadOnlyList<UsageProviderDto> ByProvider, long TotalTokens, decimal TotalCostUsd);
