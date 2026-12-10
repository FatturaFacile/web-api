// <copyright file="RoutingPolicyFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.RoutingPolicies;

/// <summary>
/// The rules of the fields of a routing rule (Laravel "SaveRoutingPolicyRequest"): the class, the primary provider and the model are
/// required when a rule is created.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class RoutingPolicyFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : RoutingPolicyFields
{
    /// <summary>Initializes a new instance of the <see cref="RoutingPolicyFieldsValidator{TCommand}"/> class.</summary>
    /// <param name="isCreate">Whether the command creates a rule.</param>
    protected RoutingPolicyFieldsValidator(bool isCreate)
    {
        RequiredChoice(c => c.DataSensitivityClass, "data_sensitivity_class", DataSensitivityClasses.All, _ => isCreate);
        Choice(c => c.FeatureModule, "feature_module", FeatureCodes.Features);
        RequiredChoice(c => c.PrimaryProvider, "primary_provider", LlmProviders.All, _ => isCreate);
        Choice(c => c.FallbackProvider, "fallback_provider", LlmProviders.All);
        RequiredText(c => c.ModelName, "model_name", TenantLlmRoutingPolicy.ModelNameMaxLength, c => isCreate || c.ModelName.HasValue);
        Text(c => c.EndpointUrl, "endpoint_url", TenantLlmRoutingPolicy.EndpointMaxLength);
        Choice(c => c.RegionCode, "region_code", RegionCodes.All);
        Text(c => c.FallbackModelName, "fallback_model_name", TenantLlmRoutingPolicy.ModelNameMaxLength);
        Text(c => c.FallbackEndpointUrl, "fallback_endpoint_url", TenantLlmRoutingPolicy.EndpointMaxLength);
        Choice(c => c.FallbackRegionCode, "fallback_region_code", RegionCodes.All);
        Text(c => c.ApiKey, "api_key", TenantLlmRoutingPolicy.ApiKeyMaxLength);
        Endpoint(c => c.EndpointUrl, c => c.PrimaryProvider, "endpoint_url");
        Endpoint(c => c.FallbackEndpointUrl, c => c.FallbackProvider, "fallback_endpoint_url");
        Flag(c => c.IsSovereignLocal, "is_sovereign_local");
        Flag(c => c.ZeroDataRetention, "zero_data_retention");
        Flag(c => c.FallbackZeroDataRetention, "fallback_zero_data_retention");
        Flag(c => c.IsActive, "is_active");
        Tokens();
        Temperature();
    }

    private void Endpoint(Func<TCommand, Optional<string?>> url, Func<TCommand, Optional<string?>> provider, string field)
    {
        _ = RuleFor(c => url(c).Value)
            .Must((command, value) => RoutingEndpointRule.IsSafe(value, provider(command).Value))
            .WithMessage("The endpoint must be an http or https URL; a cloud provider needs https and no private or reserved address.")
            .When(c => url(c).HasValue && !string.IsNullOrEmpty(url(c).Value))
            .OverridePropertyName(field);
    }

    private void Flag(Func<TCommand, Optional<bool?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field must be true or false.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }

    private void Tokens()
    {
        _ = RuleFor(c => c.MaxTokensPerRequest.Value)
            .Must(value => value is >= TenantLlmRoutingPolicy.TokensPerRequestMin and <= TenantLlmRoutingPolicy.TokensPerRequestMax)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The max tokens per request field must be between {TenantLlmRoutingPolicy.TokensPerRequestMin} and {TenantLlmRoutingPolicy.TokensPerRequestMax}."))
            .When(c => c.MaxTokensPerRequest.HasValue)
            .OverridePropertyName("max_tokens_per_request");
    }

    private void Temperature()
    {
        _ = RuleFor(c => c.TemperatureCap.Value)
            .Must(value => value is >= 0m and <= TenantLlmRoutingPolicy.MaxTemperatureCap)
            .WithMessage(string.Create(CultureInfo.InvariantCulture, $"The temperature cap field must be between 0 and {TenantLlmRoutingPolicy.MaxTemperatureCap}."))
            .When(c => c.TemperatureCap.HasValue)
            .OverridePropertyName("temperature_cap");
    }
}
