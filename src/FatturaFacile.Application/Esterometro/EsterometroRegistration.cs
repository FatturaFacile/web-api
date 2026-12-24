// <copyright file="EsterometroRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Registers the services of the self-invoices (esterometro).</summary>
public static class EsterometroRegistration
{
    /// <summary>Adds the services of the self-invoices.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddEsterometro(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<SelfInvoiceClassifier>();
        _ = services.AddScoped<SelfInvoiceFx>();
        _ = services.AddScoped<SelfInvoiceSettingsReader>();
        _ = services.AddScoped<SelfInvoiceTenants>();
        _ = services.AddScoped<SelfInvoiceFinder>();
        _ = services.AddScoped<SelfInvoiceWriter>();
        _ = services.AddScoped<SelfInvoicePresenter>();
        _ = services.AddScoped<SelfInvoiceVatReconciler>();
        _ = services.AddScoped<SelfInvoiceFinalizer>();
        _ = services.AddScoped<SelfInvoiceEnvelopeRecorder>();
        _ = services.AddScoped<SelfInvoiceDispatcher>();
        _ = services.AddScoped<PassiveInvoiceSourceLoader>();
        _ = services.AddScoped<ManualSelfInvoiceGenerator>();
        _ = services.AddScoped<PassiveSelfInvoiceGenerator>();
        return services;
    }
}
