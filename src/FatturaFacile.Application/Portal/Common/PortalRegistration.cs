// <copyright file="PortalRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Registers customer portal application services.
/// </summary>
public static class PortalRegistration
{
    /// <summary>Adds the customer portal services to the DI container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddCustomerPortal(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<PortalTokenService>();
        _ = services.AddScoped<PortalBrandingResolver>();
        _ = services.AddScoped<PortalDeliveryNotePdfRenderer>();
        _ = services.AddScoped<PortalInvoicePdfRenderer>();
        _ = services.AddScoped<PortalQuotePdfRenderer>();
        return services;
    }
}
