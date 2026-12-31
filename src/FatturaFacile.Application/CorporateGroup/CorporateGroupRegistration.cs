// <copyright file="CorporateGroupRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Registers the services of the corporate group module.</summary>
public static class CorporateGroupRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddCorporateGroup(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<CorporateAccess>();
        _ = services.AddScoped<CorporateCompanyScope>();
        _ = services.AddScoped<CompanyDocumentNumbering>();
        _ = services.AddScoped<CorporateIntercompanyLedger>();
        _ = services.AddScoped<IntercompanyPresenter>();
        _ = services.AddScoped<ConsolidationBooksReader>();
        return services;
    }
}
