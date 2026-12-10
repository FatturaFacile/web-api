// <copyright file="FinOpsTrafficDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// How the calls of a billing period were routed: on a sovereign route (on premise, or CH and EU with zero retention) or to a cloud.
/// </summary>
/// <param name="RoutedRequests">The calls that reached a provider.</param>
/// <param name="SovereignRequests">The calls on a sovereign route.</param>
/// <param name="CloudRequests">The other calls.</param>
/// <param name="SovereignPercent">The share of sovereign calls; 100 when nothing was routed.</param>
/// <param name="CloudPercent">The share of cloud calls; 0 when nothing was routed.</param>
public sealed record FinOpsTrafficDto(int RoutedRequests, int SovereignRequests, int CloudRequests, decimal SovereignPercent, decimal CloudPercent);
