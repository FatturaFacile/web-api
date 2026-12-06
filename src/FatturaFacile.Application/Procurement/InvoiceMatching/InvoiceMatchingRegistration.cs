// <copyright file="InvoiceMatchingRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FatturaFacile.Application.Procurement.ThreeWayMatching;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Registers the services of the invoice matching, the three-way match and the approval of supplier invoices.
/// </summary>
public static class InvoiceMatchingRegistration
{
    /// <summary>
    /// Registers the services and wires the GR/IR invoiced quantities and the invoice accuracy of the supplier rating to the
    /// matching runs. Call it before the registration of the GR/IR closings and the registration of the default rating sources, whose defaults
    /// only apply when nothing else is registered. The hold gateway defaults to "no supplier ledger".
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddInvoiceMatching(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IInvoiceHoldGateway, NoInvoiceHoldGateway>();
        _ = services.AddScoped<IGrIrInvoicedQuantityReader, InvoiceMatchGrIrInvoicedQuantities>();
        _ = services.AddScoped<ISupplierInvoiceMatchSource, InvoiceMatchSupplierSummarySource>();
        _ = services.AddScoped<ToleranceBookLoader>();
        _ = services.AddScoped<ReceivedQuantityReader>();
        _ = services.AddScoped<ClearedInvoiceReader>();
        _ = services.AddScoped<MatchEvidenceLoader>();
        _ = services.AddScoped<PurchaseOrderResolver>();
        _ = services.AddScoped<InvoiceMatchRunWriter>();
        _ = services.AddScoped<InvoiceMatchRunner>();
        _ = services.AddScoped<InvoiceMatchBatchRunner>();
        _ = services.AddScoped<InvoiceMatchResolver>();
        _ = services.AddScoped<InvoiceMatchReader>();
        _ = services.AddScoped<ThreeWayMatchValues>();
        _ = services.AddScoped<ThreeWayMatchRecorder>();
        _ = services.AddScoped<InvoiceApprovalPlanner>();
        return services;
    }

    /// <summary>
    /// Replaces the default hold gateway with the one that blocks the open items of the supplier ledger. Call it where the payables
    /// module is registered too.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddInvoiceMatchingPayablesBridge(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.Replace(ServiceDescriptor.Scoped<IInvoiceHoldGateway, PayablesInvoiceHoldGateway>());
    }
}
