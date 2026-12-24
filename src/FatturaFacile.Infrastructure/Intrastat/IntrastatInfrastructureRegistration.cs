// <copyright file="IntrastatInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.Intrastat;

/// <summary>Registers the infrastructure of INTRASTAT.</summary>
public static class IntrastatInfrastructureRegistration
{
    /// <summary>Adds the channel of the customs telematic service; its options are read from "Intrastat:Adm".</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddIntrastatTransmission(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<IntrastatAdmOptions>().Bind(configuration.GetSection(IntrastatAdmOptions.SectionName));
        _ = services.AddHttpClient<IntrastatAdmHttpsChannel>();
        _ = services.AddTransient<IIntrastatTransmissionChannel>(provider => provider.GetRequiredService<IntrastatAdmHttpsChannel>());
        return services;
    }
}
