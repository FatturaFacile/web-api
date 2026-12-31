// <copyright file="StatutoryFinancialsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Registers the services of the statutory financial statements.</summary>
public static class StatutoryFinancialsRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddStatutoryFinancials(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<StatutoryLedgerReader>()
            .AddScoped<StatementBuilder>()
            .AddScoped<CashFlowBuilder>()
            .AddScoped<FixedAssetRegister>()
            .AddScoped<DueDateSchedule>()
            .AddScoped<LeaseRegister>()
            .AddScoped<WorkforceRegister>()
            .AddScoped<NotesTables>()
            .AddScoped<DossierAccess>()
            .AddScoped<DossierViews>()
            .AddScoped<DossierProcessor>()
            .AddScoped<DepositPackages>()
            .AddScoped<XbrlSources>()
            .AddScoped<IndicatorService>();
    }
}
