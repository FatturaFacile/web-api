// <copyright file="TransferPricingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Registers the services of the transfer pricing module.</summary>
public static class TransferPricingRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddTransferPricing(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AgreementViews>();
        _ = services.AddScoped<RunCostCollector>();
        _ = services.AddScoped<RunSimulator>();
        _ = services.AddScoped<RunWriter>();
        _ = services.AddScoped<RunTexts>();
        _ = services.AddScoped<RunViews>();
        _ = services.AddScoped<RunParties>();
        _ = services.AddScoped<RunInvoicingRepositories>();
        _ = services.AddScoped<RunDocumentIssuers>();
        _ = services.AddScoped<RunInvoicing>();
        _ = services.AddScoped<RunApproval>();
        _ = services.AddScoped<RunCrediting>();
        _ = services.AddScoped<InvestedCapitalReader>();
        _ = services.AddScoped<CorridorStudies>();
        _ = services.AddScoped<CorridorService>();
        _ = services.AddScoped<DossierBuilder>();
        _ = services.AddScoped<DossierStore>();
        _ = services.AddScoped<DossierExporter>();
        return services;
    }
}
