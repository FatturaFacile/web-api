// <copyright file="AgentCommissionsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.AgentCommissions.Zones;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// Registers the services of the agent commissions.
/// </summary>
public static class AgentCommissionsRegistration
{
    /// <summary>Registers the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddAgentCommissions(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<AgentCommissionReferences>();
        _ = services.AddScoped<AgentReader>();
        _ = services.AddScoped<AgentParentGuard>();
        _ = services.AddScoped<ZoneCatalogue>();
        _ = services.AddScoped<RuleReader>();
        _ = services.AddScoped<RuleTierWriter>();
        _ = services.AddScoped<ZoneResolver>();
        _ = services.AddScoped<RuleResolver>();
        _ = services.AddScoped<FiscalParameterResolver>();
        _ = services.AddScoped<LedgerReader>();
        _ = services.AddScoped<InvoiceCollections>();
        _ = services.AddScoped<CommissionAgentDirectory>();
        _ = services.AddScoped<CommissionLinePlanner>();
        _ = services.AddScoped<CommissionAccruer>();
        _ = services.AddScoped<CommissionEligibilityService>();
        _ = services.AddScoped<CommissionAccrualService>();
        _ = services.AddScoped<ComplianceExportService>();
        _ = services.AddScoped<AgentFiscalEngine>();
        _ = services.AddScoped<StatementReader>();
        _ = services.AddScoped<StatementComputer>();
        _ = services.AddScoped<StatementNumbering>();
        _ = services.AddScoped<StatementLifecycle>();
        _ = services.AddScoped<StatementPdfRenderer>();
        services.TryAddScoped<IProductCategoryLookup, NoProductCategoryLookup>();
        return services;
    }
}
