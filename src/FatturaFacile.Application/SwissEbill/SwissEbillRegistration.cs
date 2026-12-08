// <copyright file="SwissEbillRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Participants;
using Microsoft.Extensions.DependencyInjection;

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
        return services;
    }
}
