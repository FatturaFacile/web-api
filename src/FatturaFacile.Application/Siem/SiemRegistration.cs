// <copyright file="SiemRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Siem;

/// <summary>Registers the SIEM services.</summary>
public static class SiemRegistration
{
    /// <summary>Adds the services; <see cref="ISiemLedger"/> and <see cref="ISiemClientContext"/> come from the outer layers.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same instance.</returns>
    public static IServiceCollection AddSiem(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<ISiemClientContext, DetachedSiemClientContext>()
            .AddSingleton<SiemThreatBlocklist>()
            .AddScoped<SiemThreatResponder>()
            .AddSingleton<GeoIpResolver>()
            .AddScoped<ISessionOriginStamper, SessionOriginStamper>()
            .AddScoped<ISiemAlertNotifier, CommunicationSiemAlertNotifier>()
            .AddScoped<AccessAuditRecorder>()
            .AddScoped<PersonalDataJournal>()
            .AddScoped<SiemDirectory>()
            .AddScoped<SiemSessionPresenter>()
            .AddScoped<SiemChainVerifier>()
            .AddScoped<CompliancePackageBuilder>();
    }
}
