// <copyright file="ProcurementRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Workflows.Engine;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Registers the services of the procurement module (suppliers, settings, catalogues, agreements, approval matrices, purchase orders and their fulfilment; the later procurement slices add theirs here).
/// </summary>
public static class ProcurementRegistration
{
    /// <summary>
    /// Registers the procurement services and the default sources that later slices replace.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddProcurement(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddInvoiceMatching();
        _ = services.AddScoped<ProcurementSettingsService>();
        _ = services.AddScoped<SupplierAccess>();
        _ = services.AddScoped<SupplierCatalogAccess>();
        _ = services.AddScoped<SupplierContractAccess>();
        _ = services.AddScoped<ApprovalMatrixReader>();
        _ = services.AddScoped<ApprovalMatrixWriter>();
        _ = services.AddScoped<SupplierRegistrar>();
        _ = services.AddScoped<SupplierSuspensionEnforcer>();
        _ = services.AddScoped<SupplierEvaluationRecorder>();
        _ = services.AddScoped<SupplierScorecardBuilder>();
        _ = services.AddScoped<SupplierPerformanceCalculator>();
        _ = services.AddScoped<SupplierRatingCalculator>();
        services.TryAddScoped<ISupplierNcrSource, NoSupplierNcrSource>();
        _ = services.AddScoped<PurchaseOrderAccess>();
        _ = services.AddScoped<PurchaseOrderLoader>();
        _ = services.AddScoped<PurchaseOrderContractConsumption>();
        _ = services.AddScoped<PurchaseOrderLineWriter>();
        _ = services.AddScoped<PurchaseOrderWriter>();
        _ = services.AddScoped<PurchaseOrderApprovalPlanner>();
        _ = services.AddScoped<ProcurementApprovers>();
        _ = services.AddScoped<ProcurementApprovalStarter>();
        _ = services.AddScoped<SupplierInvoiceApprovalReader>();
        _ = services.AddScoped<ThreeWayMatchEscalator>();
        _ = services.AddScoped<SupplierInvoiceApprovalFlagger>();
        _ = services.AddScoped<IWorkflowTierSource, ProcurementTierSource>();
        _ = services.AddScoped<IWorkflowOutcomeHandler, PurchaseOrderWorkflowOutcome>();
        _ = services.AddScoped<IWorkflowOutcomeHandler, SupplierInvoiceWorkflowOutcome>();
        _ = services.AddScoped<IWorkflowOutcomeHandler, ThreeWayMatchWorkflowOutcome>();
        _ = services.AddScoped<PurchaseOrderEncumbrancePoster>();
        _ = services.AddScoped<PurchaseOrderJournal>();
        _ = services.AddScoped<SupplierOrderEligibility>();
        _ = services.AddScoped<FulfilmentContext>();
        _ = services.AddScoped<OrderConfirmationAccess>();
        _ = services.AddScoped<OrderConfirmationApplier>();
        _ = services.AddScoped<OrderConfirmationReader>();
        _ = services.AddScoped<SupplierConfirmationRecorder>();
        _ = services.AddScoped<OrderReminderSender>();
        _ = services.AddScoped<OverdueOrderFinder>();
        _ = services.AddScoped<ProcurementStockBooker>();
        _ = services.AddScoped<ProcurementStockPlaces>();
        _ = services.AddScoped<ProcurementStockRecords>();
        _ = services.AddScoped<PurchaseReceiptProcessor>();
        _ = services.AddScoped<PurchaseReturnProcessor>();
        _ = services.AddScoped<IPurchaseReturnJournalPoster, PurchaseReturnJournalPoster>();
        _ = services.AddScoped<IGoodsReceiptJournalPoster, GoodsReceiptJournalPoster>();
        _ = services.AddScoped<PurchaseReceiptReader>();
        _ = services.AddScoped<PurchaseReturnReader>();
        _ = services.AddScoped<GoodsReceiptInspector>();
        services.TryAddScoped<IContractOrderSource, PurchaseOrderContractOrderSource>();
        services.TryAddScoped<ICallOffOrderWriter, PurchaseOrderCallOffWriter>();
        services.TryAddScoped<ISupplierInvoiceMatchSource, NoSupplierInvoiceMatchSource>();
        _ = services.AddScoped<RfqCallContext>();
        _ = services.AddScoped<RfqLoader>();
        _ = services.AddScoped<RfqLookups>();
        _ = services.AddScoped<RfqBidAssembler>();
        _ = services.AddScoped<RfqAssembler>();
        _ = services.AddScoped<RfqWorkspace>();
        _ = services.AddScoped<RfqRequisitionSourcing>();
        _ = services.AddScoped<RfqLineWriter>();
        _ = services.AddScoped<RfqInvitationSync>();
        _ = services.AddScoped<RfqCreator>();
        _ = services.AddScoped<SupplierRatingResolver>();
        _ = services.AddScoped<ExchangeRateResolver>();
        _ = services.AddScoped<RfqScoring>();
        _ = services.AddScoped<RfqPortalAccess>();
        _ = services.AddScoped<RfqBidSubmitter>();
        _ = services.AddScoped<RfqInvitationDecliner>();
        _ = services.AddScoped<RfqPortalViewer>();
        _ = services.AddScoped<RfqBidWriter>();
        _ = services.AddScoped<RfqFileStorage>();
        _ = services.AddScoped<RfqAttachmentFinder>();
        _ = services.AddScoped<RfqPurchaseOrderCreator>();
        _ = services.AddScoped<RfqAwardSnapshotLoader>();
        _ = services.AddScoped<RfqAwardOutcome>();
        _ = services.AddScoped<RfqRecipientResolver>();
        _ = services.AddScoped<RfqNoticeFactory>();
        _ = services.AddScoped<RfqNoticeSender>();
        _ = services.AddDropshipments();
        _ = services.AddLandedCosts();
        _ = services.AddGrIrClosings();
        _ = services.AddProcurementInsights();

        return services;
    }
}
