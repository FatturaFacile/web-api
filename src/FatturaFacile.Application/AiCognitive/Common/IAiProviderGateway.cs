// <copyright file="IAiProviderGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The single door to every model: it applies the tenant policy (provider, data classification, PII masking), the quota, the
/// rate limit, the retries, the circuit breaker and the response cache, and it logs the usage and the cost. The API ships a safe
/// default that never leaves the installation (see the "Known gaps" of the README); a deployment replaces it with a client of the
/// provider the tenant chose (the registration uses "TryAdd").
/// </summary>
public interface IAiProviderGateway
{
    /// <summary>Asks a model.</summary>
    /// <param name="request">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<AiCompletionResult> CompleteAsync(AiCompletionRequest request, CancellationToken cancellationToken);
}
