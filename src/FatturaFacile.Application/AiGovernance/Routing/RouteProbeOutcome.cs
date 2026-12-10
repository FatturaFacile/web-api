// <copyright file="RouteProbeOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// What a provider answered to the connection test.
/// </summary>
/// <param name="Ok">Whether the provider answered.</param>
/// <param name="LatencyMs">The latency of the answer.</param>
/// <param name="Error">The reason the provider did not answer.</param>
public sealed record RouteProbeOutcome(bool Ok, int? LatencyMs, string? Error);
