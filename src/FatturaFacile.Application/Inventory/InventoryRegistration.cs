// <copyright file="InventoryRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Abc;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Book;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.CountPlans;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Inventory.LandedCosts;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Packing;
using FatturaFacile.Application.Inventory.Periods;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Putaway;
using FatturaFacile.Application.Inventory.Quants;
using FatturaFacile.Application.Inventory.Replenishment;
using FatturaFacile.Application.Inventory.Reservations;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.Inventory.Scanning;
using FatturaFacile.Application.Inventory.Serials;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Inventory.Shipments;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Terminal;
using FatturaFacile.Application.Inventory.Traceability;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Inventory.Waves;
using FatturaFacile.Application.Inventory.Weighbridge;
using FatturaFacile.Application.Procurement.Suggestions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Inventory;

/// <summary>
/// Registers the services of the inventory handlers (barcodes, labels, product variants, stock levels, ABC classification,
/// stock adjustments, availability, barcode scanning, bins, the inventory book, the carriers and the counts).
/// </summary>
public static class InventoryRegistration
{
    /// <summary>
    /// Adds the inventory services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddInventory(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<BarcodeService>();
        _ = services.AddScoped<ProductVariantFactory>();
        _ = services.AddScoped<ProductStockReader>();
        _ = services.AddScoped<LabelPresetRegistry>();
        _ = services.AddScoped<LabelLayoutResolver>();
        _ = services.AddScoped<InventoryManagerAccess>();
        _ = services.AddScoped<BinLocator>();
        _ = services.AddScoped<StockLedgerPoster>();
        _ = services.AddScoped<AbcHistory>();
        _ = services.AddScoped<AbcClassificationService>();
        _ = services.AddScoped<InventoryAdjustmentPoster>();
        _ = services.AddScoped<StockAllocationPlanner>();
        _ = services.AddScoped<StockSnapshotBuilder>();
        _ = services.AddScoped<BarcodeLookupService>();
        _ = services.AddScoped<BarcodeScanner>();
        _ = services.AddScoped<CycleCountPlanRunner>();
        _ = services.AddScoped<WarehouseCapacityService>();
        _ = services.AddScoped<StockBalanceReader>();
        _ = services.AddScoped<InventoryBookCatalog>();
        _ = services.AddScoped<InventoryBookLedger>();
        _ = services.AddScoped<InventoryBookBuilder>();
        _ = services.AddScoped<CarrierCredentialVault>();
        _ = services.AddScoped<CarrierCallPreparer>();
        _ = services.AddScoped<CountPolicyReader>();
        _ = services.AddScoped<InventoryCountLoader>();
        _ = services.AddScoped<InventoryCountGuard>();
        _ = services.AddScoped<InventoryCountAudit>();
        _ = services.AddScoped<InventoryCountRecorder>();
        _ = services.AddScoped<InventoryCountApprovalFlow>();
        _ = services.AddScoped<InventoryCountAdjustmentLink>();
        _ = services.AddScoped<StockLotBinDirectory>();
        _ = services.AddScoped<StockLotDtoBuilder>();
        _ = services.AddScoped<StockLotRestrictions>();
        _ = services.AddScoped<LotTraceabilityBuilder>();
        _ = services.AddScoped<LotReferenceReader>();
        _ = services.AddScoped<LotGraphBuilder>();
        _ = services.AddScoped<SerialGraphBuilder>();
        _ = services.AddScoped<LotRecallAccess>();
        _ = services.AddScoped<LotRecallStockReader>();
        _ = services.AddScoped<LotRecallReportBuilder>();
        _ = services.AddScoped<InventoryPeriodAccess>();
        _ = services.AddScoped<InventoryPeriodValuer>();
        _ = services.AddScoped<InventoryClosingAccounts>();
        _ = services.AddScoped<InventoryPeriodLedgerReconciler>();
        _ = services.AddScoped<InventoryPeriodCloser>();
        _ = services.AddScoped<PickListBuilder>();
        _ = services.AddScoped<PickStopAllocator>();
        _ = services.AddScoped<PickStopSequencer>();
        _ = services.AddScoped<PickStockHold>();
        _ = services.AddScoped<StockPickListDtoBuilder>();
        _ = services.AddScoped<StockMovementGuard>();
        _ = services.AddScoped<StockTransferExecutor>();
        _ = services.AddScoped<PutawayLayoutReader>();
        _ = services.AddScoped<PutawaySuggester>();
        _ = services.AddScoped<StockReservationAllocator>();
        _ = services.AddScoped<StockQuantDtoBuilder>();
        _ = services.AddScoped<StockBalanceAtDateService>();
        _ = services.AddScoped<ReplenishmentCalculator>();
        _ = services.AddScoped<StockReservationReleaser>();
        _ = services.AddScoped<StockReservationDtoBuilder>();
        _ = services.AddScoped<SalesOrderStockReserver>();
        _ = services.AddScoped<SalesOrderStockReleaser>();
        _ = services.AddScoped<StockSerialDtoBuilder>();
        _ = services.AddScoped<StockSerialApplier>();
        _ = services.AddScoped<StockSerialRestrictions>();
        _ = services.AddScoped<ShelfLifeRuleDtoBuilder>();
        _ = services.AddScoped<SafetySheetFileStorage>();
        _ = services.AddScoped<BinZoneReader>();
        _ = services.AddScoped<ShelfLifeStockReader>();
        _ = services.AddScoped<ExpiredLotHolds>();
        _ = services.AddScoped<ExpiredLotStockMover>();
        _ = services.AddScoped<QuarantineLocationResolver>();
        _ = services.AddScoped<ExpiredLotQuarantineSweeper>();
        _ = services.AddScoped<ShipmentDtoBuilder>();
        _ = services.AddScoped<ShipmentTracker>();
        _ = services.AddScoped<TerminalScanRunner>();
        _ = services.AddScoped<TerminalCodeResolver>();
        _ = services.AddScoped<WarehouseBinResolver>();
        _ = services.AddScoped<TransferOrderLoader>();
        _ = services.AddScoped<TransferOrderDtoBuilder>();
        _ = services.AddScoped<TransferOrderStockMover>();
        _ = services.AddScoped<StockValuationReporter>();
        _ = services.AddScoped<InventoryLandedCostLookups>();
        _ = services.AddScoped<InventoryLandedCostAllocator>();
        _ = services.AddScoped<InventoryLandedCostBooker>();
        _ = services.AddScoped<InventoryLandedCostReader>();
        _ = services.AddScoped<InventoryLandedCostAccess>();
        _ = services.AddScoped<PickWaveReleaser>();
        _ = services.AddScoped<PickWaveCanceller>();
        _ = services.AddScoped<PickWaveOpenQuantities>();
        _ = services.AddScoped<PickWaveNumbering>();
        _ = services.AddScoped<PickWaveReader>();
        _ = services.AddScoped<WeighbridgeWeights>();
        _ = services.AddScoped<WeighbridgeTicketRules>();
        _ = services.AddScoped<InventoryCostLayerKeeper>();
        _ = services.AddScoped<ShelfLifeRuleResolver>();
        _ = services.AddScoped<FefoAllocationEngine>();
        _ = services.AddScoped<PickShelfLifeEvaluator>();
        _ = services.AddScoped<ShelfLifeOverrideAuthorizer>();
        _ = services.AddScoped<PickShelfLifeGuard>();
        _ = services.AddScoped<InventoryCostLayerBuilder>();
        _ = services.AddScoped<InventoryKpiCalculator>();
        _ = services.AddScoped<WarehouseStructureReader>();
        _ = services.AddScoped<WarehouseLocationBuilder>();
        _ = services.AddScoped<WarehouseDetailBuilder>();
        _ = services.AddScoped<PackingListBuilder>();
        _ = services.AddScoped<PackingListDtoBuilder>();
        _ = services.AddScoped<PickWaveCloser>();
        _ = services.AddScoped<InventoryMethodRevaluer>();
        _ = services.Replace(ServiceDescriptor.Scoped<IPurchaseDemandSource, InventoryPurchaseDemandSource>());
        return services;
    }
}
