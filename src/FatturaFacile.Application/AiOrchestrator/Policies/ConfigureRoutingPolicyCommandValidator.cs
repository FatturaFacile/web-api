// <copyright file="ConfigureRoutingPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiOrchestrator;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// Validates <see cref="ConfigureRoutingPolicyCommand"/> (the rules of the Laravel "ConfigureRoutingPolicyRequest").
/// </summary>
public sealed class ConfigureRoutingPolicyCommandValidator : OptionalFieldValidator<ConfigureRoutingPolicyCommand>
{
    private const int KeyMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureRoutingPolicyCommandValidator"/> class.
    /// </summary>
    public ConfigureRoutingPolicyCommandValidator()
    {
        RequiredChoice(c => c.PrimaryProvider, "primary_provider", OrchestratorProviders.All, _ => true);
        RequiredText(c => c.ModelIdentifier, "model_identifier", TenantAiProviderRouting.ModelMaxLength, _ => true);
        RequiredChoice(c => c.DataResidencyMode, "data_residency_mode", DataResidencyModes.All, _ => true);
        Choice(c => c.FallbackProvider, "fallback_provider", OrchestratorProviders.All);
        Text(c => c.FallbackModelIdentifier, "fallback_model_identifier", TenantAiProviderRouting.ModelMaxLength);
        Text(c => c.EndpointBaseUrl, "endpoint_base_url", TenantAiProviderRouting.EndpointMaxLength);
        Text(c => c.FallbackEndpointBaseUrl, "fallback_endpoint_base_url", TenantAiProviderRouting.EndpointMaxLength);
        Text(c => c.ApiKey, "api_key", KeyMaxLength);
        Text(c => c.FallbackApiKey, "fallback_api_key", KeyMaxLength);
        Flag(c => c.RemoveApiKey, "remove_api_key");
        Flag(c => c.RemoveFallbackApiKey, "remove_fallback_api_key");
        Flag(c => c.EnablePiiScrubbingBeforeCloudCall, "enable_pii_scrubbing_before_cloud_call");
        Flag(c => c.IsActive, "is_active");
    }

    private void Flag(Func<ConfigureRoutingPolicyCommand, FatturaFacile.Application.Messaging.Optional<bool?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field must be true or false.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }
}
