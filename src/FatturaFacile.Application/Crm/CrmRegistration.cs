// <copyright file="CrmRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Fiscal;
using FatturaFacile.Application.Crm.Insights;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Crm;

/// <summary>
/// Registration of the CRM services (the MediatR handlers and the validators are discovered by assembly scanning).
/// </summary>
public static class CrmRegistration
{
    /// <summary>
    /// Registers the hierarchy services and the default fiscal registry lookup (which a host can replace by registering
    /// its own <see cref="IFiscalRegistryLookup"/> first).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddCrm(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ContactLoopGuard>();
        _ = services.AddScoped<ContactHierarchyWalker>();
        _ = services.AddScoped<ContactStatementBuilder>();
        services.TryAddScoped<IFiscalRegistryLookup, FormatFiscalRegistryLookup>();
        return services;
    }
}
