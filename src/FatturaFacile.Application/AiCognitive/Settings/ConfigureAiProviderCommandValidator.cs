// <copyright file="ConfigureAiProviderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Validates <see cref="ConfigureAiProviderCommand"/> (the rules of the Laravel "ConfigureAiProviderRequest"). A hosted provider
/// may only point at its own service: the endpoint of OpenAI, Anthropic and Gemini must be the official host and an Azure endpoint
/// an Azure OpenAI resource, so a tenant cannot send its API key (or the data) to an arbitrary address. Only the local Ollama
/// endpoint is free.
/// </summary>
public sealed partial class ConfigureAiProviderCommandValidator : OptionalFieldValidator<ConfigureAiProviderCommand>
{
    private static readonly IReadOnlyDictionary<string, string> OfficialHosts = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [AiProviders.OpenAi] = "api.openai.com",
        [AiProviders.Anthropic] = "api.anthropic.com",
        [AiProviders.Gemini] = "generativelanguage.googleapis.com",
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureAiProviderCommandValidator"/> class.
    /// </summary>
    public ConfigureAiProviderCommandValidator()
    {
        _ = RuleFor(c => c.Provider)
            .Must(AiProviders.IsKnown)
            .WithMessage("Unknown AI provider.")
            .OverridePropertyName("provider");
        Required(c => c.IsEnabled, "is_enabled");
        Required(c => c.PiiMaskingEnabled, "pii_masking_enabled");
        RequiredChoice(c => c.MaxDataClassification, "max_data_classification", DataClassifications.All, _ => true);
        Text(c => c.Label, "label", AiProviderConfig.LabelMaxLength);
        Text(c => c.Model, "model", AiProviderConfig.ModelMaxLength);
        Text(c => c.LightModel, "light_model", AiProviderConfig.ModelMaxLength);
        Text(c => c.EmbeddingModel, "embedding_model", AiProviderConfig.ModelMaxLength);
        Text(c => c.ApiKey, "api_key", 500);
        Text(c => c.Endpoint, "endpoint", AiProviderConfig.EndpointMaxLength);
        AddEndpointRules();
        AddExtraRules();
        AddLimitRules();
    }

    [GeneratedRegex("^[0-9a-z.-]+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ApiVersionPattern { get; }

    private static string? EndpointProblem(string provider, string endpoint)
    {
        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) || (!string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal) && !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
        {
            return "The endpoint field must be a valid URL.";
        }

        if (!AiProviders.IsKnown(provider) || AiProviders.IsLocal(provider))
        {
            return null;
        }

        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            return "A hosted provider is reached over https.";
        }

        var host = uri.Host.ToLowerInvariant();
        var allowed = string.Equals(provider, AiProviders.AzureOpenAi, StringComparison.Ordinal)
            ? host.EndsWith(".openai.azure.com", StringComparison.Ordinal) || host.EndsWith(".cognitiveservices.azure.com", StringComparison.Ordinal)
            : OfficialHosts.TryGetValue(provider, out var official) && string.Equals(host, official, StringComparison.Ordinal);
        return allowed ? null : "The address must be the official service address of the provider.";
    }

    private void Required(Func<ConfigureAiProviderCommand, Optional<bool?>> get, string field)
    {
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {Label(field)} field is required.")
            .OverridePropertyName(field);
    }

    private void AddEndpointRules()
    {
        _ = RuleFor(c => c)
            .Custom((command, context) =>
            {
                var endpoint = command.Endpoint.Value;
                if (!command.Endpoint.HasValue || string.IsNullOrEmpty(endpoint) || endpoint.Length > AiProviderConfig.EndpointMaxLength)
                {
                    return;
                }

                if (EndpointProblem(command.Provider, endpoint) is { } problem)
                {
                    context.AddFailure("endpoint", problem);
                }
            });
    }

    private void AddExtraRules()
    {
        _ = RuleFor(c => c.Extra.Value)
            .Custom((extra, context) =>
            {
                if (extra is null)
                {
                    return;
                }

                foreach (var (key, max) in new[] { ("deployment", 100), ("embedding_deployment", 100), ("api_version", 30) })
                {
                    if (extra.TryGetValue(key, out var value) && value.Length > max)
                    {
                        context.AddFailure("extra." + key, $"The extra.{key.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
                    }
                }

                if (extra.TryGetValue("api_version", out var version) && version.Length <= 30 && !ApiVersionPattern.IsMatch(version))
                {
                    context.AddFailure("extra.api_version", "The extra.api version field format is invalid.");
                }
            });
    }

    private void AddLimitRules()
    {
        Between(c => c.LatencySlaMs.Value, c => c.LatencySlaMs.HasValue, "latency_sla_ms", 100, 120000);
        Between(c => c.RateLimitPerMinute.Value, c => c.RateLimitPerMinute.HasValue, "rate_limit_per_minute", 1, 10000);
        _ = RuleFor(c => c.MonthlyTokenBudget.Value)
            .Must(value => value is null || value.Value >= 0m)
            .WithMessage("The monthly token budget field must be at least 0.")
            .When(c => c.MonthlyTokenBudget.HasValue)
            .OverridePropertyName("monthly_token_budget");
        _ = RuleFor(c => c.MonthlyTokenBudget.Value)
            .Must(value => value is null || (value.Value == decimal.Truncate(value.Value) && value.Value <= long.MaxValue))
            .WithMessage("The monthly token budget field must be an integer.")
            .When(c => c.MonthlyTokenBudget.HasValue)
            .OverridePropertyName("monthly_token_budget");
    }

    private void Between(Func<ConfigureAiProviderCommand, int?> get, Func<ConfigureAiProviderCommand, bool> present, string field, int minimum, int maximum)
    {
        _ = RuleFor(c => get(c))
            .Must(value => value is null || value.Value >= minimum)
            .WithMessage($"The {Label(field)} field must be at least {minimum.ToString(CultureInfo.InvariantCulture)}.")
            .When(present)
            .OverridePropertyName(field);
        _ = RuleFor(c => get(c))
            .Must(value => value is null || value.Value <= maximum)
            .WithMessage($"The {Label(field)} field must not be greater than {maximum.ToString(CultureInfo.InvariantCulture)}.")
            .When(present)
            .OverridePropertyName(field);
    }
}
