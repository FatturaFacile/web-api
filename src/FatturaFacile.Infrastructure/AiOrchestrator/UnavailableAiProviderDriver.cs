// <copyright file="UnavailableAiProviderDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;

namespace FatturaFacile.Infrastructure.AiOrchestrator;

/// <summary>
/// The default <see cref="IAiProviderDriver"/>: no vendor driver is installed in this API, so no call leaves the installation and every
/// call fails as the provider being unavailable (503, "ai_orch_provider_unavailable"). A deployment replaces it with the drivers.
/// </summary>
public sealed class UnavailableAiProviderDriver : IAiProviderDriver
{
    /// <summary>The reason reported to the caller.</summary>
    public const string Reason = "driver_not_installed";

    /// <inheritdoc/>
    public Task<ProviderResponse> ChatAsync(ProviderEndpoint endpoint, AiPrompt prompt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        throw AiOrchestratorErrors.Unavailable(endpoint.Provider, Reason);
    }

    /// <inheritdoc/>
    public Task<ProviderResponse> EmbedAsync(ProviderEndpoint endpoint, IReadOnlyList<string> texts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        throw AiOrchestratorErrors.Unavailable(endpoint.Provider, Reason);
    }
}
