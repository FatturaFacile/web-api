// <copyright file="WmsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Application.Wms.CartonTypes;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Application.Wms.DockAppointments;
using FatturaFacile.Application.Wms.DockDoors;
using FatturaFacile.Application.Wms.ItemProfiles;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.Manifests;
using FatturaFacile.Application.Wms.Map;
using FatturaFacile.Application.Wms.Overview;
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Application.Wms.PackingWorkbench;
using FatturaFacile.Application.Wms.Pallets;
using FatturaFacile.Application.Wms.PickingCarts;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Application.Wms.PickingWaves;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Application.Wms.ScannerDevices;
using FatturaFacile.Application.Wms.ScannerProfiles;
using FatturaFacile.Application.Wms.Scanning;
using FatturaFacile.Application.Wms.Scanning.Sync;
using FatturaFacile.Application.Wms.Scanning.Workflows;
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Application.Wms.SlottingRecommendations;
using FatturaFacile.Application.Wms.SlottingRules;
using FatturaFacile.Application.Wms.Tasks;
using FatturaFacile.Application.Wms.WaveRules;
using FatturaFacile.Application.Wms.Waves;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Wms;

/// <summary>
/// Registers the services of the WMS module.
/// </summary>
public static class WmsRegistration
{
    /// <summary>Adds the WMS services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddWms(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<DockDoorReader>();
        _ = services.AddScoped<DockDoorLookups>();
        _ = services.AddScoped<CarrierServiceReader>();
        _ = services.AddScoped<CarrierServiceLookups>();
        _ = services.AddScoped<CartonTypeLookups>();
        _ = services.AddScoped<ItemProfileReader>();
        _ = services.AddScoped<PickingCartReader>();
        _ = services.AddScoped<PickingCartLookups>();
        _ = services.AddScoped<PickingCartSlotSynchronizer>();
        _ = services.AddScoped<PackingStationReader>();
        _ = services.AddScoped<PackingStationLookups>();
        _ = services.AddScoped<PackingScaleReader>();
        _ = services.AddScoped<ScannerProfileReader>();
        _ = services.AddScoped<ScannerProfileLookups>();
        _ = services.AddScoped<ScannerProfileDefaults>();
        _ = services.AddScoped<ScannerDeviceReader>();
        _ = services.AddScoped<ScannerDeviceLookups>();
        _ = services.AddScoped<StockAlertsReader>();
        _ = services.AddScoped<InboundQueueReader>();
        _ = services.AddScoped<OutboundQueueReader>();
        _ = services.AddScoped<DockBaysReader>();
        _ = services.AddScoped<WarehouseMapBuilder>();
        _ = services.AddScoped<WaveRuleReader>();
        _ = services.AddScoped<WaveRuleLookups>();
        _ = services.AddScoped<SlottingRuleReader>();
        _ = services.AddScoped<SlottingRuleLookups>();
        _ = services.AddScoped<PickingWaveRuleReader>();
        _ = services.AddScoped<PickingWaveRuleLookups>();
        _ = services.AddScoped<PickingWavePreviewLookups>();
        _ = services.AddScoped<PickingWaveOrderSelector>();
        _ = services.AddScoped<PickingWaveStockLoader>();
        _ = services.AddScoped<PickingWavePreviewBuilder>();
        _ = services.AddScoped<DockAppointmentReader>();
        _ = services.AddScoped<DockAppointmentLookups>();
        _ = services.AddScoped<DockAppointmentScheduler>();
        _ = services.AddScoped<WmsBinDirectory>();
        _ = services.AddScoped<WaveReader>();
        _ = services.AddScoped<WaveLookups>();
        _ = services.AddScoped<WaveNumbering>();
        _ = services.AddScoped<WaveTaskSelector>();
        _ = services.AddScoped<SlottingRecommendationReader>();
        _ = services.AddScoped<SlottingRecommendationLookups>();
        _ = services.AddScoped<SlottingAnalysisReader>();
        _ = services.AddScoped<LoadUnitReader>();
        _ = services.AddScoped<LoadUnitLookups>();
        _ = services.AddScoped<LoadUnitMetricsBuilder>();
        _ = services.AddScoped<LoadUnitIdentifiers>();
        _ = services.AddScoped<OpenTasksReader>();
        _ = services.AddScoped<LoadUnitCountsReader>();
        _ = services.AddScoped<TaskReader>();
        _ = services.AddScoped<TaskLookups>();
        _ = services.AddScoped<TaskGuard>();
        _ = services.AddScoped<TaskActionScope>();
        _ = services.AddScoped<TaskStockPoster>();
        _ = services.AddScoped<LoadUnitTreeBuilder>();
        _ = services.AddScoped<LoadUnitPlacementGuard>();
        services.TryAddScoped<IAdrLoadAssessor, NullAdrLoadAssessor>();
        _ = services.AddScoped<CrossDockReader>();
        _ = services.AddScoped<CrossDockLookups>();
        _ = services.AddScoped<CrossDockNumbering>();
        _ = services.AddScoped<CrossDockRules>();
        _ = services.AddScoped<CrossDockScope>();
        _ = services.AddScoped<CrossDockAdrGuard>();
        _ = services.AddScoped<WmsLotGuard>();
        _ = services.AddScoped<LoadUnitScope>();
        _ = services.AddScoped<LoadUnitFamily>();
        _ = services.AddScoped<LoadUnitContentLookups>();
        _ = services.AddScoped<LoadUnitStockMover>();
        _ = services.AddScoped<ShipmentReader>();
        _ = services.AddScoped<ShipmentNumbering>();
        _ = services.AddScoped<ShipmentWaybillBuilder>();
        _ = services.AddScoped<ShipmentGoodsIssuer>();
        _ = services.AddScoped<PalletCriteriaRules>();
        _ = services.AddScoped<PalletPlanningService>();
        _ = services.AddScoped<PalletBuildReader>();
        _ = services.AddScoped<ShipmentDispatcher>();
        _ = services.AddScoped<ManifestReader>();
        _ = services.AddScoped<ScanResolver>();
        _ = services.AddScoped<ScanFeedbackWriter>();
        _ = services.AddScoped<ScanEventRecorder>();
        _ = services.AddScoped<ScanFlowSupport>();
        _ = services.AddScoped<InventoryCountBurst>();
        _ = services.AddScoped<IScanWorkflow, ReceivingWorkflow>();
        _ = services.AddScoped<IScanWorkflow, PutawayWorkflow>();
        _ = services.AddScoped<IScanWorkflow, PickingWorkflow>();
        _ = services.AddScoped<IScanWorkflow, PackingWorkflow>();
        _ = services.AddScoped<IScanWorkflow, InventoryCountWorkflow>();
        _ = services.AddScoped<IScanWorkflow, TransferWorkflow>();
        _ = services.AddScoped<ScanConflictPolicyReader>();
        _ = services.AddScoped<ScanSyncEngine>();
        _ = services.AddScoped<PickBinReader>();
        _ = services.AddScoped<HeldSupplyReader>();
        _ = services.AddScoped<PickingSupplySimulator>();
        _ = services.AddScoped<PickingWaveOrderHolder>();
        _ = services.AddScoped<PickingWaveNumbering>();
        _ = services.AddScoped<PickingStagingBinResolver>();
        _ = services.AddScoped<PickingCartSeater>();
        _ = services.AddScoped<PickingWaveContentWriter>();
        _ = services.AddScoped<PickingWavePlanResolver>();
        _ = services.AddScoped<PickingWaveGuard>();
        _ = services.AddScoped<PickingWaveGenerator>();
        _ = services.AddScoped<PickingWaveLifecycle>();
        _ = services.AddScoped<PickingWaveAssigner>();
        _ = services.AddScoped<PickingWaveReader>();
        _ = services.AddScoped<PickingWaveFilterRules>();
        _ = services.AddScoped<PickingWaveProgress>();
        _ = services.AddScoped<PickingStockPoster>();
        _ = services.AddScoped<PickExecutionService>();
        _ = services.AddScoped<PickingScanChecker>();
        _ = services.AddScoped<PickingTaskReader>();
        _ = services.AddScoped<PackagingCatalog>();
        _ = services.AddScoped<PackingGuard>();
        _ = services.AddScoped<PackingLineReader>();
        _ = services.AddScoped<PackingScanResolver>();
        _ = services.AddScoped<PackingSnapshotBuilder>();
        _ = services.AddScoped<PackingLookups>();
        _ = services.AddScoped<PackingSsccAllocator>();
        _ = services.AddScoped<PackingPrintTextReader>();
        _ = services.AddScoped<PackingLabelService>();
        _ = services.AddScoped<PackingParcelService>();
        _ = services.AddScoped<PackingCartonizer>();
        _ = services.AddScoped<PackingStockIssuer>();
        _ = services.AddScoped<PackingSessionListBuilder>();
        _ = services.AddScoped<PackingWaveCloser>();
        _ = services.AddScoped<PackingOrderCloser>();
        _ = services.AddScoped<PackingSessionOpener>();
        _ = services.AddScoped<PackingVentilationService>();
        return services;
    }
}
