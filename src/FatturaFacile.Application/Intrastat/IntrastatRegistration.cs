// <copyright file="IntrastatRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Registers the services of INTRASTAT.</summary>
public static class IntrastatRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddIntrastat(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IntrastatDeclarationStore>();
        _ = services.AddScoped<IntrastatDeclarationPresenter>();
        _ = services.AddScoped<IntrastatSourceReader>();
        _ = services.AddScoped<IntrastatGenerator>();
        _ = services.AddScoped<IntrastatPeriodicityAdvisor>();
        _ = services.AddScoped<IntrastatProductProfileStore>();
        _ = services.AddScoped<IntrastatProductProfilePresenter>();
        _ = services.AddScoped<IntrastatCompany>();
        _ = services.AddSingleton<IIntrastatTransmissionChannel, IntrastatSandboxChannel>();
        return services;
    }
}
