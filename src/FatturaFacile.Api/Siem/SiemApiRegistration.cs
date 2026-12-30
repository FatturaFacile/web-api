// <copyright file="SiemApiRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Siem;

namespace FatturaFacile.Api.Siem;

/// <summary>Registers the SIEM adapters of the web host.</summary>
public static class SiemApiRegistration
{
    /// <summary>Adds the request client, the recorders and the settings.</summary>
    /// <param name="services">The services.</param>
    /// <param name="configuration">The configuration.</param>
    /// <returns>The same instance.</returns>
    public static IServiceCollection AddSiemApi(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.Configure<SiemOptions>(configuration.GetSection(SiemOptions.SectionName));
        return services
            .AddScoped<ISiemClientContext, HttpSiemClientContext>()
            .AddScoped<AuthenticationAuditor>()
            .AddScoped<ServerErrorRecorder>();
    }
}
