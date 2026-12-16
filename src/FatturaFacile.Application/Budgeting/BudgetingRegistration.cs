// <copyright file="BudgetingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Lines;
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
        return services;
    }
}
