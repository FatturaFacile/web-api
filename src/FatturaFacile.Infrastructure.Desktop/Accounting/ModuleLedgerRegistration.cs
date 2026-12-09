// <copyright file="ModuleLedgerRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Infrastructure.Persistence.Interceptors;
using FatturaFacile.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.Accounting;

/// <summary>
/// Registers what the module ledger needs on the desktop: the module repositories and unit of work over the desktop context, the
/// tenant, company and user providers, the interceptors that give the module rows their identifier, tenant and audit columns, and the
/// legacy ledger upgrade that runs when the host starts.
/// </summary>
public static class ModuleLedgerRegistration
{
    /// <summary>
    /// Registers the module ledger infrastructure of the desktop.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddModuleLedger(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.TryAddSingleton<ITenantProvider, DesktopTenantProvider>();
        services.TryAddScoped<ICompanyBranchProvider, CompanyBranchProvider>();
        services.TryAddScoped<ICurrentUserService, DesktopCurrentUser>();

        _ = services.AddScoped(typeof(IRepository<>), typeof(DesktopLedgerRepository<>));
        _ = services.AddScoped<IRepository<Tenant>, DesktopTenantRepository>();
        _ = services.AddScoped<IUnitOfWork, DesktopLedgerUnitOfWork>();

        _ = services.AddSingleton<UuidV7Interceptor>();
        _ = services.AddScoped<TenantStampingInterceptor>();
        _ = services.AddScoped<AuditableEntityInterceptor>();

        _ = services.AddSingleton<LegacyLedgerUpgrade>();
        _ = services.AddHostedService<LegacyLedgerUpgradeHostedService>();

        return services;
    }
}
