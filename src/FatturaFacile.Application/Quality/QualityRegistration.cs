// <copyright file="QualityRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Analyses;
using FatturaFacile.Application.Quality.Audits;
using FatturaFacile.Application.Quality.Capa;
using FatturaFacile.Application.Quality.Certificates;
using FatturaFacile.Application.Quality.Complaints;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.Quality.Kpis;
using FatturaFacile.Application.Quality.Ncrs;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Application.Quality.Spc;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Quality;

/// <summary>Registers the services of the quality module.</summary>
public static class QualityRegistration
{
    /// <summary>Adds the quality services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddQuality(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<NonconformityBook>();
        _ = services.AddScoped<NonconformityCloser>();
        _ = services.AddScoped<NonconformityJournal>();
        _ = services.AddScoped<NonconformityReferences>();
        _ = services.AddScoped<NonconformityReportRenderer>();
        _ = services.AddScoped<RcaBook>();
        _ = services.AddScoped<CapaRules>();
        _ = services.AddScoped<CapaBook>();
        _ = services.AddScoped<EvidenceVault>();
        _ = services.AddScoped<AuditRules>();
        _ = services.AddScoped<AuditBook>();
        _ = services.AddScoped<ComplaintRules>();
        _ = services.AddScoped<ComplaintBook>();
        _ = services.AddScoped<InstrumentBook>();
        _ = services.AddScoped<SpcCharacteristicRules>();
        _ = services.AddScoped<SpcCharacteristicBook>();
        _ = services.AddScoped<SpcSampleBook>();
        _ = services.AddScoped<ProcedureBook>();
        _ = services.AddScoped<ProcedureApproverAccess>();
        _ = services.AddScoped<QualityKpiReader>();
        _ = services.AddScoped<ControlPlanBook>();
        _ = services.AddScoped<InspectionBook>();
        _ = services.AddScoped<InspectionLotHolds>();
        _ = services.AddScoped<NcrBook>();
        _ = services.AddScoped<NcrHolds>();
        _ = services.AddScoped<NcrDocuments>();
        _ = services.AddScoped<CertificateRenderer>();
        _ = services.AddScoped<InspectionOpener>();
        _ = services.AddScoped<AutomaticInspections>();
        _ = services.AddScoped<QualityEightDBook>();
        _ = services.AddScoped<QualityEightDContentRules>();
        return services;
    }
}
