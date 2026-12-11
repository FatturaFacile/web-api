// <copyright file="SubscriptionBillingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.SubscriptionBilling;

/// <summary>
/// Registers the services of subscription billing.
/// </summary>
public static class SubscriptionBillingRegistration
{
    /// <summary>Adds the subscription billing services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddSubscriptionBilling(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PlanReader>();
        _ = services.AddScoped<SubscriptionReader>();
        _ = services.AddScoped<SubscriptionBook>();
        _ = services.AddScoped<SubscriptionLoader>();
        _ = services.AddScoped<SubscriptionLifecycle>();
        _ = services.AddScoped<SubscriptionInvoicer>();
        _ = services.AddScoped<SubscriptionProration>();
        _ = services.AddScoped<SubscriptionBiller>();
        _ = services.AddScoped<SubscriptionPlanChanger>();
        _ = services.AddScoped<SubscriptionIndexer>();
        _ = services.AddScoped<DunningCases>();
        _ = services.AddScoped<InvoiceScheduleReader>();
        _ = services.AddScoped<UsageAggregator>();
        _ = services.AddScoped<RevenueScheduler>();
        _ = services.AddScoped<RevenueRecognizer>();
        _ = services.AddScoped<DunningEffects>();
        _ = services.AddScoped<DunningRunner>();
        _ = services.AddScoped<SubscriptionPortalGate>();
        _ = services.AddScoped<SubscriptionMetrics>();
        _ = services.AddScoped<SubscriptionForecaster>();
        return services;
    }
}
