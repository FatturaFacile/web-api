// <copyright file="SalesLedgerPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The journal entries of issued sales documents and approved purchase orders, read back from the database.
/// </summary>
/// <param name="factory">The application factory.</param>
public sealed class SalesLedgerPostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Invoice_BooksABalancedEntryAndFeedsTheSalesRegister()
    {
        var world = await factory.SeedInvoicingWorldAsync("SalesPosting");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(
            InvoicingTestSupport.InvoicesRoot,
            new
            {
                contact_id = contact,
                invoice_type = "standard",
                jurisdiction = "IT",
                date = "2026-03-10",
                currency = "EUR",
                items = new[] { new { description = "Work", quantity = 1, unit_price = 100, tax_rate = 22 } },
            });
        using var register = await client.GetAsync(new Uri("/api/v1/invoicing/reports/sales-register?from=2026-03-01&to=2026-03-31", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var row = Assert.Single((await register.ReadJsonAsync()).GetProperty("data").GetProperty("documents").EnumerateArray());
        var vat = Assert.Single(row.GetProperty("vat").EnumerateArray());
        Assert.Equal(("22.00", "100.00", "22.00"), (vat.GetProperty("rate").GetString(), vat.GetProperty("taxable").GetString(), vat.GetProperty("tax").GetString()));
        var lines = await LinesAsync(world.Tenant, JournalTypes.SalesInvoiceSource);
        Assert.Equal(3, lines.Count);
        Assert.Equal(0m, lines.Sum(l => l.DebitAmount - l.CreditAmount));
    }

    [Fact]
    public async Task PurchaseOrder_CommitsOnApprovalAndReleasesOnCancel()
    {
        var world = await factory.SeedInvoicingWorldAsync("OrderEncumbrance");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-ENC");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Draft);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var submitted = await client.PostAsJsonAsync($"{OrdersRoot}/{order}/submit-approval", new { });
        var committed = await LinesAsync(world.Tenant, JournalTypes.PurchaseOrderSource);
        using var cancelled = await client.PostAsJsonAsync($"{OrdersRoot}/{order}/cancel", new { reason = "Not needed" });
        var released = await LinesAsync(world.Tenant, JournalTypes.PurchaseOrderSource);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (submitted.StatusCode, cancelled.StatusCode));
        Assert.Equal(2, committed.Count);
        Assert.Equal(4, released.Count);
        Assert.Equal(0m, released.Sum(l => l.DebitAmount - l.CreditAmount));
    }

    private Task<List<JournalLine>> LinesAsync(Guid tenant, string source) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var entries = await ctx.Set<JournalEntry>().IgnoreQueryFilters()
                .Where(e => e.TenantId == tenant && e.SourceDocumentType == source)
                .Select(e => e.Id)
                .ToListAsync();
            return await ctx.Set<JournalLine>().IgnoreQueryFilters().Where(l => entries.Contains(l.JournalEntryId)).ToListAsync();
        });
}
