// <copyright file="PricingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.History;
using FatturaFacile.Application.Pricing.Items;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Pricing.Promotions;
using FatturaFacile.Application.Pricing.Resolution;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Pricing;

/// <summary>
/// Registers the services of the advanced pricing module.
/// </summary>
public static class PricingRegistration
{
    /// <summary>Adds the pricing services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddPricing(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PriceHistoryRecorder>();
        _ = services.AddScoped<PriceListItemRules>();
        _ = services.AddScoped<PromotionRulesChecker>();
        _ = services.AddScoped<PromotionEvaluator>();
        _ = services.AddScoped<PriceResolutionEngine>();
        _ = services.AddScoped<MarginGuardrail>();
        _ = services.AddScoped<MarginDocumentLoader>();
        return services;
    }
}
