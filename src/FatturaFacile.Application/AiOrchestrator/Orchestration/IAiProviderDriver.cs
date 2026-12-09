// <copyright file="IAiProviderDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// The port that calls a model provider (the Laravel drivers of the vendors). The infrastructure registers a safe default that never
/// leaves the installation; a deployment replaces it with the drivers. A driver throws
/// <see cref="FatturaFacile.Application.Exceptions.ServiceUnavailableException"/> for a failure worth retrying on the fallback
/// (429, 502, 503, 504, a timeout) and <see cref="FatturaFacile.Application.Exceptions.UpstreamFailureException"/> for the others.
/// </summary>
public interface IAiProviderDriver
{
    /// <summary>Asks a chat or vision model.</summary>
    /// <param name="endpoint">The provider, model, address and key.</param>
    /// <param name="prompt">The prompt, already scrubbed when the policy asks for it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<ProviderResponse> ChatAsync(ProviderEndpoint endpoint, AiPrompt prompt, CancellationToken cancellationToken);

    /// <summary>Computes the embeddings of some texts.</summary>
    /// <param name="endpoint">The provider, model, address and key.</param>
    /// <param name="texts">The texts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vectors, in the order of the texts.</returns>
    public Task<ProviderResponse> EmbedAsync(ProviderEndpoint endpoint, IReadOnlyList<string> texts, CancellationToken cancellationToken);
}
