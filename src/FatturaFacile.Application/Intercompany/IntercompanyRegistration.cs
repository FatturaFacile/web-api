// <copyright file="IntercompanyRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Registers the services of the module.
/// </summary>
public static class IntercompanyRegistration
{
    /// <summary>Adds the services of the intercompany module.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddIntercompany(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IntercompanyGroupScope>();
        _ = services.AddScoped<IntercompanySettingsStore>();
        _ = services.AddScoped<IntercompanySyncLog>();
        _ = services.AddScoped<IntercompanyMirrorDocuments>();
        _ = services.AddScoped<IntercompanyMirrorRepositories>();
        _ = services.AddScoped<IntercompanyMirrorService>();
        _ = services.AddScoped<IntercompanyPresenter>();
        _ = services.AddScoped<IntercompanyTransactionAccess>();
        _ = services.AddScoped<IntercompanyDocumentSignals>();
        _ = services.AddScoped<IntercompanyHookReaders>();
        _ = services.AddScoped<IntercompanyAutoMirror>();
        _ = services.AddScoped<IntercompanyPaymentSync>();
        _ = services.AddScoped<IntercompanyNettedAmounts>();
        _ = services.AddScoped<IntercompanyMirrorPayments>();
        _ = services.AddScoped<IntercompanyNettingRepositories>();
        _ = services.AddScoped<IntercompanyNettingService>();
        _ = services.AddScoped<IntercompanyNettingPresenter>();
        _ = services.AddScoped<IntercompanyNettingAccess>();
        _ = services.AddScoped<IntercompanyBooks>();
        _ = services.AddScoped<IntercompanyGroupRates>();
        _ = services.AddScoped<IntercompanyPairComparer>();
        _ = services.AddScoped<IntercompanyReconciliationRepositories>();
        _ = services.AddScoped<IntercompanyReconciliationEngine>();
        _ = services.AddScoped<IntercompanyReconciliationResolver>();
        _ = services.AddScoped<IntercompanyMatrixBuilder>();
        _ = services.AddScoped<IntercompanyReconciliationPresenter>();
        _ = services.AddScoped<IntercompanyReconciliationAccess>();
        _ = services.AddScoped<IntercompanyRunAccess>();
        _ = services.AddScoped<IntercompanyRunWorkflows>();
        _ = services.AddScoped<IntercompanyScopeValidator>();
        _ = services.AddScoped<IntercompanyRunFigures>();
        _ = services.AddScoped<IntercompanyRunSchedules>();
        _ = services.AddScoped<IntercompanyCashFlows>();
        _ = services.AddScoped<IntercompanyStatementsService>();
        _ = services.AddScoped<IntercompanyJournalReader>();
        _ = services.AddScoped<IntercompanyPackages>();
        _ = services.AddScoped<IntercompanyPackageAccess>();
        return services;
    }
}
