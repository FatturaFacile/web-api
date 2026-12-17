// <copyright file="CmmsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Meters;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Cmms;

/// <summary>Registers the services of the CMMS module.</summary>
public static class CmmsRegistration
{
    /// <summary>Adds the CMMS services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCmms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CmmsAssetBook>();
        _ = services.AddScoped<CmmsAssetWriter>();
        _ = services.AddScoped<CmmsAssetSelection>();
        _ = services.AddScoped<CmmsHierarchyRules>();
        _ = services.AddScoped<CmmsMeterRecorder>();
        _ = services.AddScoped<CmmsTelemetryIngester>();
        return services;
    }
}
