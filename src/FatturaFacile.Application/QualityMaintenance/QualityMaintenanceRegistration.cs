// <copyright file="QualityMaintenanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.QualityMaintenance.Conditions;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Application.QualityMaintenance.Kpis;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Application.QualityMaintenance.Ncrs;
using FatturaFacile.Application.QualityMaintenance.Plans;
using FatturaFacile.Application.QualityMaintenance.Schedules;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.QualityMaintenance;

/// <summary>Registers the services of the quality and maintenance module.</summary>
public static class QualityMaintenanceRegistration
{
    /// <summary>Adds the quality and maintenance services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddQualityMaintenance(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<InspectionPlanBook>();
        _ = services.AddScoped<InspectionPlanRules>();
        _ = services.AddScoped<InspectionBook>();
        _ = services.AddScoped<InspectionNcrRaiser>();
        _ = services.AddScoped<QmcApproverAccess>();
        _ = services.AddScoped<NcrBook>();
        _ = services.AddScoped<NcrValidation>();
        _ = services.AddScoped<EightDBook>();
        _ = services.AddScoped<EightDValidation>();
        _ = services.AddScoped<QmcWorkOrderBook>();
        _ = services.AddScoped<QmcPlanBook>();
        _ = services.AddScoped<QmcPlanWriter>();
        _ = services.AddScoped<PlantAssetBook>();
        _ = services.AddScoped<PlantAssetSelection>();
        _ = services.AddScoped<ConditionReadingBook>();
        _ = services.AddScoped<QmcPlanWorkOrderRaiser>();
        _ = services.AddScoped<ConditionRuleBook>();
        _ = services.AddScoped<ConditionWorkOrderRaiser>();
        _ = services.AddScoped<QmcOverdueCounter>();
        _ = services.AddScoped<QmsKpiCalculator>();
        _ = services.AddScoped<CmmsKpiCalculator>();
        _ = services.AddScoped<QmcAlertCollector>();
        _ = services.AddScoped<DueMaintenancePlanFinder>();
        _ = services.AddScoped<PlantStatusRefresher>();
        _ = services.AddScoped<QmcWorkOrderDesk>();
        _ = services.AddScoped<QmcWorkOrderSelection>();
        _ = services.AddScoped<QmcWorkOrderValidation>();
        return services;
    }
}
