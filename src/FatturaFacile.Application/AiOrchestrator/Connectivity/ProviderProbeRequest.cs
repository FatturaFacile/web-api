// <copyright file="ProviderProbeRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// What a probe needs to reach a provider: the provider, the model, the endpoint and the key.
/// </summary>
/// <param name="Provider">The provider.</param>
/// <param name="Model">The model to look for.</param>
/// <param name="BaseUrl">The endpoint.</param>
/// <param name="ApiKey">The API key, or <see langword="null"/> for a local server.</param>
public sealed record ProviderProbeRequest(string Provider, string Model, string BaseUrl, string? ApiKey);
