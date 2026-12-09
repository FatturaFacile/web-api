// <copyright file="AiCognitiveRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Executors;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.AiCognitive.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Registration of the services of the AI cognitive layer.
/// </summary>
public static class AiCognitiveRegistration
{
    /// <summary>
    /// Registers the services of the layer. The model gateway is not registered here: the infrastructure registers a safe default that
    /// never calls a model, and a deployment replaces it.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAiCognitive(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AutomationPolicy>();
        _ = services.AddScoped<AiAuditor>();
        _ = services.AddScoped<AiCredentialVault>();
        _ = services.AddScoped<AiProviderPresenter>();
        _ = services.AddScoped<ContactMatcher>();
        _ = services.AddScoped<ExtractionNormalizer>();
        _ = services.AddScoped<SuggestionService>();
        _ = services.AddScoped<CognitivePipelineService>();
        _ = services.AddScoped<DraftDispatcher>();
        _ = services.AddScoped<ISuggestionExecutor, AcknowledgeSuggestionExecutor>();
        _ = services.AddScoped<ISuggestionExecutor, ReconciliationSuggestionExecutor>();
        _ = services.AddScoped<ISuggestionExecutor, ContactSuggestionExecutor>();
        _ = services.AddScoped<ISuggestionExecutor, QuoteSuggestionExecutor>();
        _ = services.AddScoped<ISuggestionExecutor, PurchaseOrderSuggestionExecutor>();
        _ = services.AddScoped<ISuggestionExecutor, SupportTicketSuggestionExecutor>();
        services.TryAddScoped<ITenantAiConsent, TenantAiConsent>();
        return services;
    }
}
