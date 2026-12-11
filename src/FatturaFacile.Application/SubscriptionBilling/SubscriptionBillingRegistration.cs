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
        return services;
    }
}
