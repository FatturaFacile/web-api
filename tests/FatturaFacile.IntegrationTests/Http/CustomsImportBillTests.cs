// <copyright file="CustomsImportBillTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Import customs bills, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsImportBillTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Bills = CustomsTestSupport.Root + "/import-bills";

    /// <summary>A bill is recorded with its VAT computed, listed, shown and reconciled with the broker invoice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bill_IsRecordedAndReconciled()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsBill");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await SeedBrokerInvoiceAsync(world, 200m);

        using var created = await client.PostJsonAsync(Bills, Body("B-1", "chf"));
        var bill = await created.DataAsync(HttpStatusCode.Created);
        using var duplicate = await client.PostJsonAsync(Bills, Body("B-1", "CHF"));
        using var linked = await client.PostJsonAsync(Bills, new { bill_number = "B-2", bill_date = "2026-03-02", currency = "CHF", customs_value = 1000, duty_amount = 100, vat_rate = 8.1, import_vat_amount = 90, passive_invoice_id = invoice });
        var second = CustomsTestSupport.Id(await linked.DataAsync(HttpStatusCode.Created));
        using var listed = await client.GetAtAsync(Bills + "?per_page=10");
        using var shown = await client.GetAtAsync($"{Bills}/{CustomsTestSupport.Id(bill)}");
        using var alone = await client.GetAtAsync($"{Bills}/{CustomsTestSupport.Id(bill)}/reconciliation");
        using var compared = await client.GetAtAsync($"{Bills}/{second}/reconciliation");

        Assert.Equal("CHF", bill.GetProperty("currency").GetString());
        Assert.Equal("draft", bill.GetProperty("status").GetString());
        Assert.NotEqual(default, bill.GetProperty("created_at").GetDateTime());
        Assert.Equal(93.15m, bill.GetProperty("import_vat_amount").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("B-2", (await listed.DataAsync())[0].GetProperty("bill_number").GetString());
        Assert.Equal("B-1", (await shown.DataAsync()).GetProperty("bill_number").GetString());
        Assert.False((await alone.DataAsync()).GetProperty("matches").GetBoolean());
        var result = await compared.DataAsync();
        Assert.Equal(190m, result.GetProperty("bill_total").GetDecimal());
        Assert.Equal(10m, result.GetProperty("remainder").GetDecimal());
    }

    /// <summary>Posting writes one balanced entry, once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Post_WritesTheLedgerOnce()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsBillPost");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync(Bills, Body("P-1", "CHF"));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
        using var nothing = await client.PostJsonAsync(Bills, new { bill_number = "P-0", bill_date = "2026-03-02", currency = "CHF", customs_value = 0, duty_amount = 0, vat_rate = 0 });
        var zero = CustomsTestSupport.Id(await nothing.DataAsync(HttpStatusCode.Created));
        using var euro = await client.PostJsonAsync(Bills, Body("P-2", "USD"));
        var foreign = CustomsTestSupport.Id(await euro.DataAsync(HttpStatusCode.Created));

        using var notSetUp = await client.PostAtAsync($"{Bills}/{id}/post");
        await SetUpLedgerAsync(world.Tenant, "CH");
        using var posted = await client.PostAtAsync($"{Bills}/{id}/post");
        using var twice = await client.PostAtAsync($"{Bills}/{id}/post");
        using var empty = await client.PostAtAsync($"{Bills}/{zero}/post");
        using var otherCurrency = await client.PostAtAsync($"{Bills}/{foreign}/post");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSetUp.StatusCode);
        var first = await posted.DataAsync();
        Assert.Equal("posted", first.GetProperty("status").GetString());
        var entry = first.GetProperty("journal_entry_id").GetGuid();
        Assert.Equal(entry, (await twice.DataAsync()).GetProperty("journal_entry_id").GetGuid());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherCurrency.StatusCode);
        var lines = await factory.InGlobalScopeAsync(async context =>
            await context.Set<JournalLine>().IgnoreQueryFilters().Where(l => l.JournalEntryId == entry).ToListAsync());
        Assert.Equal(3, lines.Count);
        Assert.Equal(lines.Sum(l => l.DebitAmount), lines.Sum(l => l.CreditAmount));
        Assert.Equal(1150m, lines.Sum(l => l.VatBaseAmount));
    }

    /// <summary>The input VAT account must be one the VAT return of the company country reads.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Post_NeedsAnInputVatAccount()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsBillVat");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SetUpLedgerAsync(world.Tenant, "IT");
        using var created = await client.PostJsonAsync(Bills, Body("V-1", "CHF"));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));

        using var posted = await client.PostAtAsync($"{Bills}/{id}/post");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, posted.StatusCode);
    }

    /// <summary>Wrong bodies, foreign records, readers and clerks are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Bill_Routes_AreGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsBillGuard");
        var other = await factory.SeedSdiWorldAsync("CustomsBillOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (_, clerkEmail) = await factory.AddMemberAsync(world.Tenant, "CustomsBillClerk", TenantRoles.Member, "customs.read", "customs.write");
        using var clerk = await factory.CreateBearerClientAsync(clerkEmail);
        using var created = await client.PostJsonAsync(Bills, Body("G-1", "CHF"));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));

        using var empty = await client.PostJsonAsync(Bills, new { });
        using var badCurrency = await client.PostJsonAsync(Bills, Body("G-2", "C1F"));
        using var badDeclaration = await client.PostJsonAsync(Bills, new { bill_number = "G-3", bill_date = "2026-03-02", currency = "CHF", customs_value = 1, duty_amount = 1, vat_rate = 1, declaration_id = Guid.NewGuid() });
        using var badInvoice = await client.PostJsonAsync(Bills, new { bill_number = "G-4", bill_date = "2026-03-02", currency = "CHF", customs_value = 1, duty_amount = 1, vat_rate = 1, passive_invoice_id = Guid.NewGuid() });
        using var foreign = await stranger.GetAtAsync($"{Bills}/{id}");
        using var unknown = await client.PostAtAsync($"{Bills}/{Guid.NewGuid()}/post");
        using var forbidden = await clerk.PostAtAsync($"{Bills}/{id}/post");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCurrency.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDeclaration.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static object Body(string number, string currency) => new
    {
        bill_number = number,
        bill_date = "2026-03-02",
        currency,
        customs_value = 1000,
        duty_amount = 100,
        ancillary_costs = 50,
        vat_rate = 8.1,
    };

    private async Task<Guid> SeedBrokerInvoiceAsync(SdiWorld world, decimal total) =>
        await factory.InGlobalScopeAsync(async context =>
        {
            var invoice = new PassiveInvoice(world.Customer, "BRK-1", new DateOnly(2026, 3, 2));
            invoice.AssignTenant(world.Tenant);
            invoice.SetAmounts(total, total, 0m, 0m, 0m, 0m);
            _ = context.Add(invoice);
            _ = await context.SaveChangesAsync();
            return invoice.Id;
        });

    private async Task SetUpLedgerAsync(Guid tenant, string country)
    {
        var accounts = await factory.SeedPostingLedgerAsync(tenant);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var company = await context.Tenants.SingleAsync(t => t.Id == tenant);
            context.Entry(company).Property(t => t.DefaultCurrency).CurrentValue = "CHF";
            context.Entry(company).Property(t => t.Country).CurrentValue = country;
            var settings = new CustomsSettings
            {
                DutyExpenseAccountId = accounts[PostingAccountRoles.PurchaseExpense],
                CustomsPayableAccountId = accounts[PostingAccountRoles.Payables],
            };
            settings.AssignTenant(tenant);
            _ = context.Add(settings);
            return await context.SaveChangesAsync();
        });
    }
}
