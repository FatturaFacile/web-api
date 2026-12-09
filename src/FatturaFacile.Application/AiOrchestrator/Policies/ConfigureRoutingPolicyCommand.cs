// <copyright file="ConfigureRoutingPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Configures the routing of one task capability (Laravel "ConfigureTenantAiRoutingPolicyCommand"). The call replaces the policy: a
/// field that is not sent is cleared, except the API keys, which are kept when none is sent for the same provider.
/// </summary>
/// <param name="Capability">The capability.</param>
public sealed record ConfigureRoutingPolicyCommand(string Capability) : ICommand<RoutingPolicyDto>, ITransactionalRequest
{
    /// <summary>Gets the primary provider (required).</summary>
    public Optional<string?> PrimaryProvider { get; init; }

    /// <summary>Gets the model of the primary provider (required).</summary>
    public Optional<string?> ModelIdentifier { get; init; }

    /// <summary>Gets the fallback provider.</summary>
    public Optional<string?> FallbackProvider { get; init; }

    /// <summary>Gets the model of the fallback provider; the primary model when none is sent.</summary>
    public Optional<string?> FallbackModelIdentifier { get; init; }

    /// <summary>Gets the endpoint of the primary provider.</summary>
    public Optional<string?> EndpointBaseUrl { get; init; }

    /// <summary>Gets the API key of the primary provider.</summary>
    public Optional<string?> ApiKey { get; init; }

    /// <summary>Gets a value indicating whether the stored key of the primary provider is removed.</summary>
    public Optional<bool?> RemoveApiKey { get; init; }

    /// <summary>Gets the endpoint of the fallback provider.</summary>
    public Optional<string?> FallbackEndpointBaseUrl { get; init; }

    /// <summary>Gets the API key of the fallback provider.</summary>
    public Optional<string?> FallbackApiKey { get; init; }

    /// <summary>Gets a value indicating whether the stored key of the fallback provider is removed.</summary>
    public Optional<bool?> RemoveFallbackApiKey { get; init; }

    /// <summary>Gets the data residency mode (required).</summary>
    public Optional<string?> DataResidencyMode { get; init; }

    /// <summary>Gets a value indicating whether personal data is scrubbed before a call to a hosted provider (default true).</summary>
    public Optional<bool?> EnablePiiScrubbingBeforeCloudCall { get; init; }

    /// <summary>Gets a value indicating whether the policy routes calls (default true).</summary>
    public Optional<bool?> IsActive { get; init; }
}
