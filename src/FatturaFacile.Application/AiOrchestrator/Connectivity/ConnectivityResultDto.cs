// <copyright file="ConnectivityResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// The result of the connection test of a provider.
/// </summary>
/// <param name="Ok">Whether the provider is reachable and serves the model.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model.</param>
/// <param name="Reachable">Whether the provider answered.</param>
/// <param name="ModelAvailable">Whether the model is served.</param>
/// <param name="LatencyMs">The latency in milliseconds.</param>
/// <param name="ErrorCode">The error code.</param>
/// <param name="AvailableModels">The models the provider lists.</param>
public sealed record ConnectivityResultDto(
    bool Ok,
    string Provider,
    string Model,
    bool Reachable,
    bool ModelAvailable,
    int LatencyMs,
    string? ErrorCode,
    IReadOnlyList<string> AvailableModels);
