// <copyright file="PurchasesEndpoints.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The 24 purchases endpoints, for the cross-cutting tests.
/// </summary>
public static class PurchasesEndpoints
{
    public static IReadOnlyList<PurchasesEndpoint> All(Guid order, Guid receipt, Guid invoice, Guid line, Guid rule)
    {
        var supplierInvoice = $"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice}";
        return
        [
            new(HttpMethod.Get, PurchasesTestSupport.CostRulesRoot, false),
            new(HttpMethod.Post, PurchasesTestSupport.CostRulesRoot, true),
            new(HttpMethod.Delete, $"{PurchasesTestSupport.CostRulesRoot}/{rule}", true),
            new(HttpMethod.Post, PurchasesTestSupport.ExportRoot, true),
            new(HttpMethod.Get, PurchasesTestSupport.ReceiptsRoot, false),
            new(HttpMethod.Get, $"{PurchasesTestSupport.ReceiptsRoot}/{receipt}", false),
            new(HttpMethod.Get, PurchasesTestSupport.OrdersRoot, false),
            new(HttpMethod.Post, PurchasesTestSupport.OrdersRoot, true),
            new(HttpMethod.Get, $"{PurchasesTestSupport.OrdersRoot}/{order}", false),
            new(HttpMethod.Put, $"{PurchasesTestSupport.OrdersRoot}/{order}", true),
            new(HttpMethod.Post, $"{PurchasesTestSupport.OrdersRoot}/{order}/confirm", true),
            new(HttpMethod.Post, $"{PurchasesTestSupport.OrdersRoot}/{order}/receive", true),
            new(HttpMethod.Get, PurchasesTestSupport.PassiveInvoicesRoot, false),
            new(HttpMethod.Post, PurchasesTestSupport.PassiveInvoicesRoot + "/import-sdi", true),
            new(HttpMethod.Post, PurchasesTestSupport.PassiveInvoicesRoot + "/receive-xml", true),
            new(HttpMethod.Post, PurchasesTestSupport.PassiveInvoicesRoot + "/scan-qr-bill", true),
            new(HttpMethod.Post, $"{PurchasesTestSupport.PassiveInvoicesRoot}/{invoice}/self-invoice", true),
            new(HttpMethod.Get, PurchasesTestSupport.RequestsRoot, false),
            new(HttpMethod.Get, PurchasesTestSupport.SupplierInvoicesRoot, false),
            new(HttpMethod.Get, supplierInvoice, false),
            new(HttpMethod.Put, supplierInvoice + "/cost-account", true),
            new(HttpMethod.Get, supplierInvoice + "/lines", false),
            new(HttpMethod.Put, $"{supplierInvoice}/lines/{line}/competence", true),
            new(HttpMethod.Post, supplierInvoice + "/mark-paid", true),
        ];
    }
}
