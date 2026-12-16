// <copyright file="CreditMonitoringRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Dashboard;
using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.CreditManagement.LimitRequests;
using FatturaFacile.Application.CreditManagement.Scoring;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CreditManagement;

/// <summary>Registers the services of the credit exposure, the credit dashboard and the credit limit requests.</summary>
public static class CreditMonitoringRegistration
{
    /// <summary>Adds the credit monitoring services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddCreditMonitoring(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<LimitProposalReader>();
        _ = services.AddScoped<CreditApprovalAccess>();
        _ = services.AddScoped<CreditExposureReader>();
        _ = services.AddScoped<CreditDashboardReader>();
        _ = services.AddScoped<ICreditCollectionActivity, EmptyCreditCollectionActivity>();
        _ = services.AddScoped<ApprovedLimitWriter>();
        _ = services.AddScoped<LimitRequestPresenter>();
        return services;
    }
}
