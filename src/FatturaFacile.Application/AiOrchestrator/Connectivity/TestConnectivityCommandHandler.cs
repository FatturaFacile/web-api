// <copyright file="TestConnectivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// Handles <see cref="TestConnectivityCommand"/> (Laravel "TestAiProviderConnectivityHandler"): the stored settings of the capability
/// complete what the console sends, the residency mode is enforced and a hosted provider without a key is reported without a call.
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="vault">The key vault.</param>
/// <param name="probe">The provider probe.</param>
public sealed class TestConnectivityCommandHandler(IRepository<TenantAiProviderRouting> policies, RoutingKeyVault vault, IAiProviderProbe probe)
    : IRequestHandler<TestConnectivityCommand, ConnectivityResultDto>
{
    /// <inheritdoc/>
    public Task<ConnectivityResultDto> Handle(TestConnectivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ConnectivityResultDto Result(string provider, string model, ProviderHealth health) =>
        new(health.Reachable && health.ModelAvailable && health.ErrorCode is null, provider, model, health.Reachable, health.ModelAvailable, health.LatencyMs, health.ErrorCode, health.AvailableModels);

    private string? KeyToUse(string? given, string? stored) => string.IsNullOrEmpty(given) ? vault.Open(stored) : given;

    private async Task<ConnectivityResultDto> HandleCoreAsync(TestConnectivityCommand query, CancellationToken cancellationToken)
    {
        var capability = query.TaskCapability.Value!;
        var policy = (await policies.ListAsync(p => p.TaskCapability == capability, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var fallback = string.Equals(query.Target.Value, TestConnectivityCommandValidator.Fallback, StringComparison.Ordinal);
        var storedProvider = fallback ? policy?.FallbackProvider : policy?.PrimaryProvider;
        var provider = ConfigureRoutingPolicyRules.Text(query.Provider.Value) ?? storedProvider ?? throw AiOrchestratorErrors.PolicyMissing(capability);
        var sameProvider = string.Equals(provider, storedProvider, StringComparison.Ordinal);
        var storedEndpoint = fallback ? policy?.FallbackEndpointBaseUrl : policy?.EndpointBaseUrl;
        var given = ConfigureRoutingPolicyRules.Text(query.EndpointBaseUrl.Value)?.TrimEnd('/');
        var endpoint = given ?? (sameProvider ? storedEndpoint : null);
        EndpointUrlGuard.AssertValid(endpoint, provider);
        var mode = policy?.DataResidencyMode ?? DataResidencyModes.CloudAllowed;
        if (!DataResidencyModes.Allows(mode, provider, endpoint))
        {
            throw AiOrchestratorErrors.Residency(provider, mode);
        }

        var storedKey = fallback ? policy?.FallbackEncryptedApiKey : policy?.EncryptedApiKey;
        var key = KeyToUse(query.ApiKey.Value, sameProvider ? storedKey : null);
        var storedModel = fallback ? policy?.FallbackModelIdentifier ?? policy?.ModelIdentifier : policy?.ModelIdentifier;
        var model = ConfigureRoutingPolicyRules.Text(query.Model.Value) ?? storedModel ?? OrchestratorDefaults.LocalModel(capability);
        if (OrchestratorProviders.RequiresApiKey(provider) && string.IsNullOrEmpty(key))
        {
            return Result(provider, model, new ProviderHealth(Reachable: false, ModelAvailable: false, LatencyMs: 0, "api_key_required", []));
        }

        var health = await probe.CheckAsync(new ProviderProbeRequest(provider, model, endpoint ?? OrchestratorProviders.DefaultEndpoint(provider), key), cancellationToken).ConfigureAwait(false);
        return Result(provider, model, health);
    }
}
