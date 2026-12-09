// <copyright file="IAiProviderProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// The port that talks to a model provider to check that it is reachable and serves a model. The infrastructure registers a safe
/// default that never leaves the installation; a deployment replaces it with the drivers of the vendors.
/// </summary>
public interface IAiProviderProbe
{
    /// <summary>Performs the handshake.</summary>
    /// <param name="request">The provider, model, endpoint and key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<ProviderHealth> CheckAsync(ProviderProbeRequest request, CancellationToken cancellationToken);
}
