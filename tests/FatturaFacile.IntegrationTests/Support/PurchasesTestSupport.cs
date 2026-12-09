// <copyright file="PurchasesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the purchases HTTP tests.
/// </summary>
public static class PurchasesTestSupport
{
    public const string Root = "/api/v1/purchases";

    public const string OrdersRoot = Root + "/orders";

    public const string ReceiptsRoot = Root + "/goods-receipts";

    public const string RequestsRoot = Root + "/requests";

    public const string CostRulesRoot = Root + "/cost-rules";

    public const string SupplierInvoicesRoot = Root + "/supplier-invoices";

    public const string PassiveInvoicesRoot = Root + "/passive-invoices";

    public const string ExportRoot = Root + "/export-pain001";

    public const string TenantFiscalCode = "RSSMRA80A01H501U";

    public static Task<PurchasesWorld> SeedPurchasesWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedPurchasesWorldCoreAsync(factory, label);
    }

    public static object OrderBody(Guid supplier, string date = "2026-03-01", string description = "Widget", decimal quantity = 2m, decimal unitPrice = 50m) => new
    {
        supplier_id = supplier,
        date,
        currency = "EUR",
        delivery_due_date = "2026-04-01",
        notes = "Please deliver",
        items = new[] { new { description, quantity, unit_price = unitPrice, tax_rate = 22m } },
    };

    public static Task<JsonElement> CreatePurchaseOrderAsync(this HttpClient client, Guid supplier, string date = "2026-03-01", string description = "Widget", decimal quantity = 2m)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(OrdersRoot, OrderBody(supplier, date, description, quantity));
    }

    public static Task<HttpResponseMessage> UploadFileAsync(this HttpClient client, string path, string field, string content, string fileName = "invoice.xml", string? idempotencyKey = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");
        form.Add(file, field, fileName);
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = form };
        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        return client.SendAsync(request);
    }

    public static Task<HttpResponseMessage> PutAtAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PutAsJsonAsync(path, body);
    }

    public static Task<HttpResponseMessage> PostAtAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(path, new { });
    }

    public static Task<SeededPurchaseOrder> AddOrderAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid supplierId,
        string number = "PO-SEED-1",
        bool sent = true,
        params (string Description, decimal Quantity, decimal UnitPrice)[] lines)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var rows = lines.Length == 0 ? new[] { ("Seed line", 10m, 5m) } : lines;
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var order = new PurchaseOrder(supplierId, number, new DateOnly(2026, 3, 1), "EUR");
            order.AssignTenant(tenantId);
            if (sent)
            {
                order.Send();
            }

            ctx.PurchaseOrders.Add(order);
            var ids = new List<Guid>();
            var position = 0;
            var net = 0m;
            foreach (var (description, quantity, unitPrice) in rows)
            {
                position++;
                var item = new PurchaseOrderItem(order.Id, description, quantity, unitPrice, 22m);
                item.AssignTenant(tenantId);
                item.SetPosition(position);
                item.SetLineTotal(quantity * unitPrice);
                net += quantity * unitPrice;
                ctx.PurchaseOrderItems.Add(item);
                ids.Add(item.Id);
            }

            order.SetTotals(net, net * 0.22m, net * 1.22m);
            await ctx.SaveChangesAsync();
            return new SeededPurchaseOrder(order.Id, [.. ids]);
        });
    }

    public static Task<SeededPassiveInvoice> AddPassiveInvoiceAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, PassiveInvoiceSeed? seed = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var spec = seed ?? new PassiveInvoiceSeed();
        var (number, documentType, net, paid, approvalStatus, hash, lines) = (spec.Number, spec.DocumentType, spec.Net, spec.Paid, spec.ApprovalStatus, spec.Hash, spec.Lines);
        var exchangeRate = spec.ExchangeRate;
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new PassiveInvoice(supplierId, number, new DateOnly(2026, 3, 5));
            invoice.AssignTenant(tenantId);
            invoice.SetKind(documentType, "EUR");
            invoice.SetTerms(new DateOnly(2026, 4, 5), exchangeRate);
            invoice.SetAmounts(net * 1.22m, net, net * 0.22m, 0m, 0m, 0m);
            invoice.SetSource(hash, "seed.xml", null, null);
            if (spec.Posted)
            {
                invoice.LinkJournalEntry(Guid.CreateVersion7());
            }

            if (paid > 0m)
            {
                invoice.ApplyPaid(paid);
            }

            ctx.PassiveInvoices.Add(invoice);
            if (approvalStatus is not null)
            {
                ctx.Entry(invoice).Property(nameof(PassiveInvoice.ApprovalStatus)).CurrentValue = approvalStatus;
            }

            var ids = new List<Guid>();
            for (var index = 1; index <= lines; index++)
            {
                var line = new PassiveInvoiceLine(invoice.Id, index, "Line " + index.ToString(CultureInfo.InvariantCulture), net / lines, net / lines, 22m);
                line.AssignTenant(tenantId);
                line.SetDetails(1m, "pz", null);
                ctx.PassiveInvoiceLines.Add(line);
                ids.Add(line.Id);
            }

            await ctx.SaveChangesAsync();
            return new SeededPassiveInvoice(invoice.Id, [.. ids]);
        });
    }

    public static Task<Guid> AddCostRuleAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string? keyword = "fuel")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var rule = new SupplierCostRule(supplierId, keyword, Guid.CreateVersion7());
            rule.AssignTenant(tenantId);
            ctx.SupplierCostRules.Add(rule);
            await ctx.SaveChangesAsync();
            return rule.Id;
        });
    }

    public static Task<Guid> AddRequestAsync(this ApiFactory factory, Guid tenantId, Guid userId, string number = "PR-SEED-1")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var request = new PurchaseRequest(userId, number, new DateOnly(2026, 3, 2));
            request.AssignTenant(tenantId);
            request.Describe("Operations", "pending", 120m, "Laptops");
            ctx.PurchaseRequests.Add(request);
            await ctx.SaveChangesAsync();
            return request.Id;
        });
    }

    public static Task<Guid> AddCommercialDocumentAsync(
        this ApiFactory factory,
        Guid tenantId,
        string number,
        int fiscalYear,
        string type = CommercialDocument.SaleType,
        bool deleted = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var document = new CommercialDocument(type, fiscalYear, 1, number, new DateOnly(fiscalYear, 3, 1));
            document.AssignTenant(tenantId);
            if (deleted)
            {
                document.MarkDeleted(DateTime.UtcNow, null);
            }

            ctx.CommercialDocuments.Add(document);
            await ctx.SaveChangesAsync();
            return document.Id;
        });
    }

    public static Task<IReadOnlyList<PurchasesEndpoint>> SeedEndpointsAsync(this ApiFactory factory, PurchasesWorld world)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        return SeedEndpointsCoreAsync(factory, world);
    }

    public static Task<JsonElement> GetDataAsync(this HttpClient client, string path)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetDataCoreAsync(client, path);
    }

    /// <summary>
    /// Keeps the books of a tenant in euro: the FatturaPA files of the tests are in euro and a supplier document in a foreign
    /// currency is only registered with an exchange rate, which a file does not carry.
    /// </summary>
    /// <param name="factory">The application factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>A task that completes when the tenant is saved.</returns>
    public static Task UseEuroBooksAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == tenantId);
            ctx.Entry(tenant).Property(t => t.DefaultCurrency).CurrentValue = "EUR";
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    private static async Task<JsonElement> GetDataCoreAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<IReadOnlyList<PurchasesEndpoint>> SeedEndpointsCoreAsync(ApiFactory factory, PurchasesWorld world)
    {
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-ENDPOINTS-" + Guid.NewGuid().ToString("N")[..6]);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-ENDPOINTS-" + Guid.NewGuid().ToString("N")[..6] });
        var rule = await factory.AddCostRuleAsync(world.Tenant, world.Supplier);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var receive = await owner.PostAsJsonAsync($"{OrdersRoot}/{order.Id}/receive", new { lines = new Dictionary<string, decimal> { [order.ItemIds[0].ToString()] = 1m } });
        var receipt = (await receive.ReadJsonAsync()).GetProperty("data").Id();
        return PurchasesEndpoints.All(order.Id, Guid.Parse(receipt), invoice.Id, invoice.LineIds[0], rule);
    }

    private static Task<PurchasesWorld> CreatePurchasesWorldAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var vat = string.Concat(Enumerable.Range(0, 11).Select(_ => RandomNumberGenerator.GetInt32(10).ToString(CultureInfo.InvariantCulture)));
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            tenant.SetFiscalIdentifiers(TenantFiscalCode, "IT" + vat, null);
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var noProcurement = await TestData.AddUserAsync(ctx, $"{label}-noproc-{suffix}@api.test", activeTenantId: tenant.Id);
            var noLedger = await TestData.AddUserAsync(ctx, $"{label}-noledger-{suffix}@api.test", activeTenantId: tenant.Id);
            var noTreasury = await TestData.AddUserAsync(ctx, $"{label}-notreasury-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(ctx, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, noProcurement.Id, TenantRoles.Accountant, "deny:procurement");
            await TestData.AddMembershipAsync(ctx, tenant.Id, noLedger.Id, TenantRoles.Accountant, "deny:ledger");
            await TestData.AddMembershipAsync(ctx, tenant.Id, noTreasury.Id, TenantRoles.Accountant, "deny:treasury");
            await TestData.AddMembershipAsync(ctx, tenant.Id, member.Id, TenantRoles.Member);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            var supplier = new Contact(ContactTypes.Supplier, "IT");
            supplier.SetLegalProfile(LegalTypes.Company, "Seed Supplier " + suffix, null, null);
            supplier.AssignTenant(tenant.Id);
            ctx.Contacts.Add(supplier);
            await ctx.SaveChangesAsync();
            return new PurchasesWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, noProcurement.Email!, noLedger.Email!, noTreasury.Email!, reader.Email!, member.Email!, supplier.Id, vat);
        });
    }

    private static async Task<PurchasesWorld> SeedPurchasesWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await CreatePurchasesWorldAsync(factory, label);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2020, DateTime.UtcNow.Year + 2);
        await factory.SeedParityRateAsync(world.Tenant);
        return world;
    }
}
