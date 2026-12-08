// <copyright file="SdiRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Xml;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Sdi;

/// <summary>
/// Registers the services of the SDI module.
/// </summary>
public static class SdiRegistration
{
    /// <summary>
    /// Adds the source loader, the envelope services and the transmitter.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSdi(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<FatturaPaSourceRepositories>();
        _ = services.AddScoped<FatturaPaSourceLoader>();
        _ = services.AddScoped<FpaEnvelopeRecorder>();
        _ = services.AddScoped<SdiNotificationProcessor>();
        _ = services.AddScoped<SdiTransmissionStores>();
        _ = services.AddScoped<RejectedInvoiceTransmitter>();
        _ = services.AddScoped<SdiChannelPoller>();
        return services;
    }
}
