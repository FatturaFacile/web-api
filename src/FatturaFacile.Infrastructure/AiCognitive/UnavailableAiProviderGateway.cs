// <copyright file="UnavailableAiProviderGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Infrastructure.AiCognitive;

/// <summary>
/// Interim <see cref="IAiProviderGateway"/>: the API ships no client of a model provider, so nothing the tenant sends ever leaves the
/// installation. A tenant without an enabled provider is told to enable one (409), as Laravel does; with one, the call fails with a
/// 503 problem until a deployment registers a gateway that implements the policy, the quota, the masking and the clients of the
/// providers (the registration uses "TryAdd").
/// </summary>
/// <param name="providers">The provider setups of the tenant.</param>
public sealed class UnavailableAiProviderGateway(IRepository<AiProviderConfig> providers) : IAiProviderGateway
{
    /// <inheritdoc/>
    public Task<AiCompletionResult> CompleteAsync(AiCompletionRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CompleteCoreAsync(cancellationToken);
    }

    private async Task<AiCompletionResult> CompleteCoreAsync(CancellationToken cancellationToken)
    {
        if (!await providers.AnyAsync(p => p.IsEnabled, cancellationToken).ConfigureAwait(false))
        {
            throw AiCognitiveErrors.NoProviderEnabled();
        }

        throw AiCognitiveErrors.Unavailable();
    }
}
