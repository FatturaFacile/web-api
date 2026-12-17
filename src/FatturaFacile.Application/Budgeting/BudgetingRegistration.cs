// <copyright file="BudgetingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Budgeting.Variance;
using FatturaFacile.Application.Budgeting.Versions;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Budgeting;

/// <summary>Registers the services of the budgets.</summary>
public static class BudgetingRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddBudgeting(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<BudgetApproverAccess>();
        _ = services.AddScoped<BudgetVersionPresenter>();
        _ = services.AddScoped<BudgetVersionCopier>();
        _ = services.AddScoped<BudgetLineStore>();
        _ = services.AddScoped<BudgetDriverGenerator>();
        _ = services.AddScoped<BudgetActuals>();
        _ = services.AddScoped<BudgetAuditTrail>();
        _ = services.AddScoped<BudgetControlAccess>();
        _ = services.AddScoped<BudgetDimensions>();
        _ = services.AddScoped<BudgetGroupLabels>();
        _ = services.AddScoped<BudgetVarianceReporter>();
        _ = services.AddScoped<BudgetScenarioComparer>();
        _ = services.AddScoped<BudgetVolumeAnalyzer>();
        _ = services.AddScoped<BudgetOverrideAccess>();
        _ = services.AddScoped<BudgetOverridePresenter>();
        _ = services.AddScoped<BudgetSpendDimensions>();
        _ = services.AddScoped<BudgetAvailabilityCalculator>();
        _ = services.AddScoped<BudgetOverrideCoverage>();
        _ = services.AddScoped<BudgetSpendGuard>();
        _ = services.AddScoped<BudgetCommitmentLedger>();
        _ = services.AddScoped<BudgetSpendRuleWriter>();
        _ = services.AddScoped<IPurchaseBudgetControl, PurchaseBudgetControl>();
        return services;
    }
}
