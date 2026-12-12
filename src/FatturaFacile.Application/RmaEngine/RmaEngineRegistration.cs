// <copyright file="RmaEngineRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Inspection;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Application.RmaEngine.Queue;
using FatturaFacile.Application.RmaEngine.Settlement;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.RmaEngine;

/// <summary>
/// Registers the services of the RMA engine module (Laravel module "RmaEngine", Mod 089).
/// </summary>
public static class RmaEngineRegistration
{
    /// <summary>
    /// Adds the policy, eligibility, lifecycle, label, queue and view services of the RMA engine.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, to chain the calls.</returns>
    public static IServiceCollection AddRmaEngine(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RmaEngineApprovalAccess>();
        _ = services.AddScoped<RmaEngineNumbering>();
        _ = services.AddScoped<RmaPolicyResolver>();
        _ = services.AddScoped<RmaSourceLoader>();
        _ = services.AddScoped<RmaTraceabilityChecker>();
        _ = services.AddScoped<RmaEligibility>();
        _ = services.AddScoped<RmaStateMachine>();
        _ = services.AddScoped<IReturnLabelGateway, LocalReturnLabelGateway>();
        _ = services.AddScoped<RmaLabelIssuer>();
        _ = services.AddScoped<RmaAuthorizationAssembler>();
        _ = services.AddScoped<RmaAuthorizationReader>();
        _ = services.AddScoped<RmaQueueNarrower>();
        _ = services.AddScoped<RmaInspectionStock>();
        _ = services.AddScoped<RmaFiscalAdviceResolver>();
        _ = services.AddScoped<RmaSettlementPlanner>();
        return services;
    }
}
