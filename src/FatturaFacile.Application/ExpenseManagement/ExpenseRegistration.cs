// <copyright file="ExpenseRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Registers the services of the expense management module.</summary>
public static class ExpenseRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same services.</returns>
    public static IServiceCollection AddExpenseManagement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ExpenseActors>();
        _ = services.AddScoped<ExpenseTenantContext>();
        _ = services.AddScoped<ExpenseVehicleRates>();
        _ = services.AddScoped<IExpenseFiscalStrategy, ItalianExpenseStrategy>();
        _ = services.AddScoped<IExpenseFiscalStrategy, SwissExpenseStrategy>();
        _ = services.AddScoped<ExpenseStrategyRegistry>();
        _ = services.AddScoped<ExpensePolicyEvaluator>();
        _ = services.AddScoped<ExpenseDuplicateDetector>();
        _ = services.AddScoped<ExpenseLineAssessor>();
        _ = services.AddScoped<ExpenseReportTotals>();
        _ = services.AddScoped<ExpenseReportChildren>();
        _ = services.AddScoped<ExpenseAudit>();
        _ = services.AddScoped<ExpenseCardReconciliation>();
        _ = services.AddScoped<ExpenseCardRelease>();
        _ = services.AddScoped<ExpenseLineWriter>();
        _ = services.AddScoped<ExpenseCardPresenter>();
        _ = services.AddScoped<ExpenseMileageService>();
        _ = services.AddScoped<ExpensePerDiemService>();
        _ = services.AddScoped<ExpenseReportAccess>();
        _ = services.AddScoped<ExpenseReportNumbering>();
        _ = services.AddScoped<ExpenseReportPresenter>();
        return services;
    }
}
