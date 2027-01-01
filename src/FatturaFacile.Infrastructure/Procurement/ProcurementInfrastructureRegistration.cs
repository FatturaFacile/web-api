// <copyright file="ProcurementInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Procurement;

/// <summary>
/// Registers the persistence services of the procurement module.
/// </summary>
public static class ProcurementInfrastructureRegistration
{
    /// <summary>
    /// Registers the persistence-backed lookups, the RFQ file store and the RFQ notifier of the procurement module.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProcurementInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddScoped<ISupplierDirectory, EfSupplierDirectory>();
        _ = services.AddOptions<RfqStorageOptions>().Bind(configuration.GetSection(RfqStorageOptions.SectionName));
        services.TryAddScoped<IRfqFileStore, FileSystemRfqFileStore>();
        services.TryAddMailer<IRfqNotifier, SmtpRfqNotifier, LoggingRfqNotifier>();
        return services;
    }
}
