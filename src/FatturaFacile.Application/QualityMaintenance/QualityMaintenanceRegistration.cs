// <copyright file="QualityMaintenanceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Application.QualityMaintenance.Ncrs;
using FatturaFacile.Application.QualityMaintenance.Plans;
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
        return services;
    }
}
