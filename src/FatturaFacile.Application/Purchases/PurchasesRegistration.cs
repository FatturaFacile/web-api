// <copyright file="PurchasesRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Purchases;

/// <summary>
/// Registration of the purchasing services (the MediatR handlers and the validators are discovered by assembly scanning).
/// </summary>
public static class PurchasesRegistration
{
    /// <summary>
    /// Registers the purchase order, goods receipt, received document and cost rule services. The host registers the lookups
    /// that need persistence ("IPassiveInvoiceHashLookup", "IChartAccountLookup") and the treasury exporter
    /// ("ISupplierPaymentFileExporter").
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPurchases(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddScoped<IChartAccountLookup, LedgerChartAccountLookup>();
        _ = services.AddScoped<PurchaseOrderLineStore>();
        _ = services.AddScoped<PurchaseOrderAssembler>();
        _ = services.AddScoped<GoodsReceiptAssembler>();
        _ = services.AddScoped<ProductStockItemResolver>();
        _ = services.AddScoped<PurchaseOrderStockBooker>();
        _ = services.AddScoped<PassiveInvoiceAssembler>();
        _ = services.AddScoped<SupplierPaymentRecorder>();
        _ = services.AddScoped<ISupplierPaymentJournalPoster, SupplierPaymentJournalPoster>();
        _ = services.AddScoped<SupplierCostRuleApplier>();
        _ = services.AddScoped<PassiveInvoiceRepositories>();
        _ = services.AddScoped<PassiveInvoiceReceiver>();
        _ = services.AddScoped<IPassiveInvoiceJournalPoster, PassiveInvoiceJournalPoster>();
        return services;
    }
}
