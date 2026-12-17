// <copyright file="ProductionMasterDataRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Structure;
using FatturaFacile.Application.ProductionMasterData.Accounting;
using FatturaFacile.Application.ProductionMasterData.BomEngineering;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.EngineeringChanges;
using FatturaFacile.Application.ProductionMasterData.Items;
using FatturaFacile.Application.ProductionMasterData.Machines;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.Structure;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.ProductionMasterData;

/// <summary>Registers the services of the production master data.</summary>
public static class ProductionMasterDataRegistration
{
    /// <summary>Adds the services and makes the master data the source of the production structure.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProductionMasterData(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<ManufacturingApprovalAccess>();
        _ = services.AddScoped<ItemReferences>();
        _ = services.AddScoped<WorkCenterReferences>();
        _ = services.AddScoped<BomReferences>();
        _ = services.AddScoped<BomExploder>();
        _ = services.AddScoped<BomWriter>();
        _ = services.AddScoped<BomReader>();
        _ = services.AddScoped<BomCreator>();
        _ = services.AddScoped<BomReviser>();
        _ = services.AddScoped<BomReleaser>();
        _ = services.AddScoped<BomDiffer>();
        _ = services.AddScoped<MultiLevelBomExploder>();
        _ = services.AddScoped<BomImportAnalyzer>();
        _ = services.AddScoped<EngineeringChangeWorkflow>();
        _ = services.AddScoped<RoutingReferences>();
        _ = services.AddScoped<RoutingReader>();
        _ = services.AddScoped<RoutingWriter>();
        _ = services.AddScoped<RoutingCatalog>();
        _ = services.AddScoped<ItemCostRollup>();
        _ = services.AddScoped<WorkCenterCapacityPlanner>();
        _ = services.AddScoped<WorkingCalendarStore>();
        _ = services.AddScoped<WorkingCalendarWriter>();
        _ = services.AddScoped<MachineReferences>();
        _ = services.AddScoped<ManufacturingAccounts>();
        _ = services.Replace(ServiceDescriptor.Scoped<IProductionStructureSource, ManufacturingStructureSource>());
        return services;
    }
}
