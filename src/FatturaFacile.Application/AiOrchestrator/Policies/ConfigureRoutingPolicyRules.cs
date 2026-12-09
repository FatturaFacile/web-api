// <copyright file="ConfigureRoutingPolicyRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// The domain rules of a routing policy that the shape validation of the request cannot see (Laravel
/// "ConfigureTenantAiRoutingPolicyValidator"): the residency mode refuses the providers it does not allow, Claude has no embedding
/// model, the endpoints are safe, a hosted provider needs a key (given now or kept) and a fallback is a different route.
/// </summary>
public static class ConfigureRoutingPolicyRules
{
    /// <summary>Checks a command against the stored policy.</summary>
    /// <param name="command">The command.</param>
    /// <param name="existing">The stored policy of the capability, or <see langword="null"/>.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">A rule is broken.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The residency mode refuses a provider.</exception>
    public static void Assert(ConfigureRoutingPolicyCommand command, TenantAiProviderRouting? existing)
    {
        ArgumentNullException.ThrowIfNull(command);
        var mode = command.DataResidencyMode.Value!;
        var primary = command.PrimaryProvider.Value!;
        var model = command.ModelIdentifier.Value!;
        var endpoint = Text(command.EndpointBaseUrl.Value);
        var removeKey = command.RemoveApiKey.Or(fallback: false) == true;

        EndpointUrlGuard.AssertValid(endpoint, primary);
        var primaryEndpoint = endpoint is null ? OrchestratorProviders.DefaultEndpoint(primary) : endpoint.TrimEnd('/');
        var explicitEndpoint = string.Equals(primaryEndpoint, OrchestratorProviders.DefaultEndpoint(primary), StringComparison.Ordinal) ? null : primaryEndpoint;
        if (!DataResidencyModes.Allows(mode, primary, explicitEndpoint))
        {
            throw AiOrchestratorErrors.Residency(primary, mode);
        }

        if (TaskCapabilities.IsEmbedding(command.Capability) && !OrchestratorProviders.SupportsEmbeddings(primary))
        {
            throw AiOrchestratorErrors.NotSupported(command.Capability, primary);
        }

        var keyKept = existing is not null && string.Equals(existing.PrimaryProvider, primary, StringComparison.Ordinal) && existing.HasApiKey && !removeKey;
        if (OrchestratorProviders.RequiresApiKey(primary) && !removeKey && string.IsNullOrEmpty(command.ApiKey.Value) && !keyKept)
        {
            throw AiOrchestratorErrors.KeyRequired(primary);
        }

        AssertFallback(command, existing, mode, primary, model, endpoint);
    }

    /// <summary>Turns an empty text into <see langword="null"/>.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The text with the white space removed, or <see langword="null"/> when it is empty.</returns>
    public static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void AssertFallback(ConfigureRoutingPolicyCommand command, TenantAiProviderRouting? existing, string mode, string primary, string model, string? endpoint)
    {
        var fallback = Text(command.FallbackProvider.Value);
        if (fallback is null)
        {
            return;
        }

        var fallbackModel = Text(command.FallbackModelIdentifier.Value) ?? model;
        var fallbackEndpoint = Text(command.FallbackEndpointBaseUrl.Value);
        var removeKey = command.RemoveFallbackApiKey.Or(fallback: false) == true;
        EndpointUrlGuard.AssertValid(fallbackEndpoint, fallback);
        if (string.Equals(fallback, primary, StringComparison.Ordinal)
            && string.Equals(fallbackModel, model, StringComparison.Ordinal)
            && string.Equals(fallbackEndpoint ?? string.Empty, endpoint ?? string.Empty, StringComparison.Ordinal))
        {
            throw AiOrchestratorErrors.SameAsPrimary();
        }

        if (!DataResidencyModes.Allows(mode, fallback, fallbackEndpoint))
        {
            throw AiOrchestratorErrors.Residency(fallback, mode);
        }

        if (TaskCapabilities.IsEmbedding(command.Capability) && !OrchestratorProviders.SupportsEmbeddings(fallback))
        {
            throw AiOrchestratorErrors.NotSupported(command.Capability, fallback);
        }

        var keyKept = existing is not null && string.Equals(existing.FallbackProvider, fallback, StringComparison.Ordinal) && existing.HasFallbackApiKey && !removeKey;
        if (OrchestratorProviders.RequiresApiKey(fallback) && !removeKey && string.IsNullOrEmpty(command.FallbackApiKey.Value) && !keyKept)
        {
            throw AiOrchestratorErrors.KeyRequired(fallback);
        }
    }
}
