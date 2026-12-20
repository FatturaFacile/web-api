// <copyright file="ArubaEInvoicingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Registers the services of the Aruba e-invoicing module.</summary>
public static class ArubaEInvoicingRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddArubaEInvoicing(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<ArubaEInvoicingOptions>();
        _ = services.AddScoped<ArubaFileStorage>();
        _ = services.AddScoped<ArubaTransmissionFinder>();
        _ = services.AddScoped<ArubaDocumentReader>();
        _ = services.AddScoped<ArubaTransmissionPresenter>();
        _ = services.AddScoped<ArubaDownloadPoller>();
        _ = services.AddScoped<ArubaEsitoRefresher>();
        _ = services.AddScoped<ArubaFinancialCommunicationRefresher>();
        _ = services.AddScoped<ArubaNotificationRecorder>();
        _ = services.AddScoped<ArubaTransmissionRefresher>();
        _ = services.AddScoped<ArubaCredentialVault>();
        _ = services.AddScoped<ArubaConfigurationStore>();
        _ = services.AddScoped<ArubaManagerAccess>();
        _ = services.AddScoped<ArubaConfigurationPresenter>();
        _ = services.AddScoped<ArubaMulticedentiSynchronizer>();
        _ = services.AddScoped<ArubaInvoiceImporter>();
        _ = services.AddScoped<ArubaUploadPreflight>();
        _ = services.AddScoped<ArubaInvoiceSynchronizer>();
        _ = services.AddScoped<ArubaWebhookApplier>();
        return services;
    }
}
