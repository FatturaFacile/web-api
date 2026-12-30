// <copyright file="ProcurementMatchingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the data of the invoice matching, three-way match and supplier invoice approval tests.
/// </summary>
public static class ProcurementMatchingTestSupport
{
    /// <summary>
    /// The route of the invoice matching.
    /// </summary>
    public const string MatchingRoot = ProcurementTestSupport.Root + "/invoice-matching";

    /// <summary>
    /// The route of the matching tolerance rules.
    /// </summary>
    public const string RulesRoot = MatchingRoot + "/tolerance-rules";

    /// <summary>
    /// The route of the three-way matches.
    /// </summary>
    public const string ThreeWayRoot = ProcurementTestSupport.Root + "/three-way-match";

    /// <summary>
    /// The route of the supplier invoices of the procurement module.
    /// </summary>
    public const string InvoicesRoot = ProcurementTestSupport.Root + "/supplier-invoices";

    /// <summary>
    /// The module whose approval right the override needs.
    /// </summary>
    public const string ApprovalDenial = "deny:accounts_payable_approval";

    /// <summary>
    /// Adds an administrator of the tenant who may write procurement but not approve payables (a deny does not bind the owner).
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The e-mail of the user.</returns>
    public static Task<string> AddApprovalDeniedUserAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var user = await TestData.AddUserAsync(ctx, $"match-noapproval-{suffix}@api.test", activeTenantId: tenantId);
            _ = await TestData.AddMembershipAsync(ctx, tenantId, user.Id, TenantRoles.Admin, ApprovalDenial);
            return user.Email!;
        });
    }

    /// <summary>
    /// Seeds a sent order of 10 pieces at 10 with a receipt of the given quantity and a supplier invoice of the same supplier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="invoicePrice">The unit price of the invoice line.</param>
    /// <param name="received">The accepted quantity of the receipt (no receipt when zero).</param>
    /// <returns>The identifiers of the seeded documents.</returns>
    public static Task<MatchScenario> AddMatchScenarioAsync(this ApiFactory factory, Guid tenantId, decimal invoicePrice = 10m, decimal received = 10m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddMatchScenarioCoreAsync(factory, tenantId, invoicePrice, received);
    }

    /// <summary>
    /// Seeds another supplier invoice for a supplier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="price">The unit price of the invoice line.</param>
    /// <returns>The invoice identifier.</returns>
    public static Task<Guid> AddMatchInvoiceAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, decimal price = 10m)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplierId, "INV-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow));
            invoice.AssignTenant(tenantId);
            invoice.SetKind("TD01", "EUR");
            invoice.SetAmounts(price * 10m * 1.22m, price * 10m, price * 10m * 0.22m, 0m, 0m, 0m);
            invoice.SetSource(Guid.NewGuid().ToString("N"), "seed.xml", null, null);
            _ = ctx.PassiveInvoices.Add(invoice);
            var line = new PassiveInvoiceLine(invoice.Id, 1, "Seed line", price, price * 10m, 22m);
            line.AssignTenant(tenantId);
            line.SetDetails(10m, "pz", null);
            _ = ctx.PassiveInvoiceLines.Add(line);
            await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>
    /// Counts the matching runs stored for a tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The number of runs.</returns>
    public static Task<int> MatchRunCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<InvoiceMatchingRun>().IgnoreQueryFilters().CountAsync(r => r.TenantId == tenantId));
    }

    /// <summary>
    /// Counts the tolerance rules stored for a tenant, deleted ones included.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The number of rules.</returns>
    public static Task<int> RuleCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<InvoiceMatchToleranceRule>().IgnoreQueryFilters().CountAsync(r => r.TenantId == tenantId));
    }

    /// <summary>
    /// Counts the three-way matches stored for a tenant.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The number of matches.</returns>
    public static Task<int> ThreeWayCountAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<ThreeWayMatchLog>().IgnoreQueryFilters().CountAsync(r => r.TenantId == tenantId));
    }

    /// <summary>
    /// Posts a JSON body and returns the raw response.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostAsJsonBodyAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(new Uri(path, UriKind.Relative), body);
    }

    /// <summary>
    /// Sends a JSON body with PUT.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PutBodyAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PutAsJsonAsync(new Uri(path, UriKind.Relative), body);
    }

    /// <summary>
    /// Matches an invoice against an order and returns the data of the run.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="scenario">The seeded documents.</param>
    /// <returns>The data member.</returns>
    public static Task<JsonElement> RunMatchAsync(this HttpClient client, MatchScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(scenario);
        return client.PostForDataAsync(MatchingRoot + "/run", new { passive_invoice_id = scenario.Invoice, purchase_order_id = scenario.Order }, System.Net.HttpStatusCode.Created);
    }

    /// <summary>
    /// Gets the identifier of a data member.
    /// </summary>
    /// <param name="data">The data member.</param>
    /// <returns>The identifier.</returns>
    public static Guid IdOf(this JsonElement data) => Guid.Parse(data.GetProperty("id").GetString()!);

    private static async Task<MatchScenario> AddMatchScenarioCoreAsync(ApiFactory factory, Guid tenantId, decimal invoicePrice, decimal received)
    {
        var supplier = await factory.AddSupplierAsync(tenantId, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenantId, supplier, PurchaseOrderStatus.Sent);
        var orderLine = Assert.Single(await factory.LineIdsAsync(order));
        var receipt = await factory.AddMatchReceiptAsync(tenantId, order, orderLine, received);
        var invoice = await factory.AddMatchInvoiceAsync(tenantId, supplier, invoicePrice);
        return new MatchScenario(supplier, order, orderLine, receipt, invoice);
    }

    private static Task<Guid> AddMatchReceiptAsync(this ApiFactory factory, Guid tenantId, Guid orderId, Guid lineId, decimal accepted)
    {
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var receipt = new PurchaseReceipt(orderId, "GR-" + Guid.NewGuid().ToString("N")[..8], DateOnly.FromDateTime(DateTime.UtcNow), Guid.NewGuid());
            receipt.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReceipt>().Add(receipt);
            var line = new PurchaseReceiptLine(receipt.Id, lineId, accepted, accepted, 0m);
            line.AssignTenant(tenantId);
            _ = ctx.Set<PurchaseReceiptLine>().Add(line);
            await ctx.SaveChangesAsync();
            return receipt.Id;
        });
    }
}
