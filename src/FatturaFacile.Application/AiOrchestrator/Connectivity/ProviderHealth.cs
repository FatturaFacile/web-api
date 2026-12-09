// <copyright file="ProviderHealth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// The outcome of a handshake with a provider (Laravel "ProviderHealth").
/// </summary>
/// <param name="Reachable">Whether the provider answered.</param>
/// <param name="ModelAvailable">Whether the configured model is served.</param>
/// <param name="LatencyMs">The latency in milliseconds.</param>
/// <param name="ErrorCode">The error code, or <see langword="null"/>.</param>
/// <param name="AvailableModels">The models the provider lists.</param>
public sealed record ProviderHealth(bool Reachable, bool ModelAvailable, int LatencyMs, string? ErrorCode, IReadOnlyList<string> AvailableModels);
