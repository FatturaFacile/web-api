// <copyright file="PlmRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.BomDiff;
using FatturaFacile.Application.Plm.CadImports;
using FatturaFacile.Application.Plm.ChangeOrders;
using FatturaFacile.Application.Plm.Compliance;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Application.Plm.Revisions;
using FatturaFacile.Application.Plm.WhereUsed;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Plm;

/// <summary>Registers the services of product lifecycle management.</summary>
public static class PlmRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddPlm(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<RevisionReader>();
        _ = services.AddScoped<RevisionReferences>();
        _ = services.AddScoped<IRevisionReleaseGate, DocumentRevisionReleaseGate>();
        _ = services.AddScoped<IPlmRegulatoryComplianceStrategy, CeUkcaMachineryRoHsStrategy>();
        _ = services.AddScoped<PlmComplianceStrategies>();
        _ = services.AddScoped<IPlmOpenProductionOrders, NoOpenProductionOrders>();
        _ = services.AddScoped<PlmSupplyReader>();
        _ = services.AddScoped<BomFlattener>();
        _ = services.AddScoped<PlmApprovalAccess>();
        _ = services.AddScoped<DocumentGuard>();
        _ = services.AddScoped<DocumentVault>();
        _ = services.AddScoped<DocumentReader>();
        _ = services.AddScoped<CadBomCommitter>();
        _ = services.AddScoped<CadImportReader>();
        _ = services.AddScoped<ChangeOrderReferences>();
        _ = services.AddScoped<ChangeOrderStore>();
        _ = services.AddScoped<ChangeOrderReader>();
        _ = services.AddScoped<CutoverStock>();
        _ = services.AddScoped<RevisionLifecycle>();
        _ = services.AddScoped<AffectedBomActivator>();
        _ = services.AddScoped<RevisionCutover>();
        return services;
    }
}
