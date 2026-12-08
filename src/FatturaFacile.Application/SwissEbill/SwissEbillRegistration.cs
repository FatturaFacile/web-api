// <copyright file="SwissEbillRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Customers;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Application.SwissEbill.Transmissions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.SwissEbill;

/// <summary>
/// Registers the services of the Swiss eBill module.
/// </summary>
public static class SwissEbillRegistration
{
    /// <summary>
    /// Adds the issuer store and the participant directory.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddSwissEbill(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<EbillSettingStore>();
        _ = services.AddScoped<ParticipantDirectory>();
        _ = services.AddScoped<EbillCustomerDirectory>();
        _ = services.AddScoped<EbillInvoiceLoader>();
        _ = services.AddScoped<EbillPayloadBuilder>();
        _ = services.AddScoped<EbillTransmissionStore>();
        _ = services.AddScoped<EbillTransmissionLifecycle>();
        _ = services.AddScoped<EbillDelivery>();
        _ = services.AddScoped<EbillTransmitter>();
        services.TryAddSingleton<IEbillCourtesyPdfRenderer, UnavailableEbillCourtesyPdfRenderer>();
        return services;
    }
}
