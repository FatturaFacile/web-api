// <copyright file="UnavailableAiProviderProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Connectivity;

namespace FatturaFacile.Infrastructure.AiOrchestrator;

/// <summary>
/// The default <see cref="IAiProviderProbe"/>: no vendor driver is installed in this API, so no call leaves the installation and the
/// provider is reported as unreachable with the error code "probe_unavailable". A deployment replaces it with the drivers.
/// </summary>
public sealed class UnavailableAiProviderProbe : IAiProviderProbe
{
    /// <summary>The error code of an unreachable provider.</summary>
    public const string ErrorCode = "probe_unavailable";

    /// <inheritdoc/>
    public Task<ProviderHealth> CheckAsync(ProviderProbeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new ProviderHealth(Reachable: false, ModelAvailable: false, LatencyMs: 0, ErrorCode, []));
    }
}
