// <copyright file="PaymentLedgerPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The ledger entries of the customer receipts over HTTP.
/// </summary>
/// <param name="factory">The application factory.</param>
public sealed class PaymentLedgerPostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>
    /// A receipt of a draft waits for the issue of the invoice and is posted with it.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Receipt_OfADraft_IsPostedWhenTheInvoiceIsIssued()
    {
        var world = await factory.SeedInvoicingWorldAsync("PayWaiting");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();

        using var paid = await client.PayAsync(draft, 22m);
        var before = await factory.CountEntriesAsync(world.Tenant, JournalTypes.CustomerPaymentSource);
        using var issued = await client.PostInvoiceAsync(draft);

        Assert.Equal(HttpStatusCode.Created, paid.StatusCode);
        Assert.Equal(0, before);
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.CustomerPaymentSource));
    }

    /// <summary>
    /// A date without a fiscal period refuses the receipt and stores nothing.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Receipt_WithoutAFiscalPeriod_IsRefusedAndStoresNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("PayNoPeriod");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var invoiceId = Guid.Parse(invoice.Id());

        using var response = await client.PayAsync(invoice.Id(), 10m, "2090-01-10");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<InvoicePayment>().IgnoreQueryFilters().CountAsync(p => p.InvoiceId == invoiceId));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, stored);
    }

    /// <summary>
    /// A replayed receipt with the same key is posted once.
    /// </summary>
    /// <returns>The task of the test.</returns>
    [Fact]
    public async Task Receipt_ReplayedWithTheSameKey_IsPostedOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("PayReplay");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var path = $"{InvoicesTestSupport.Root}/{invoice.Id()}/payments";
        var body = new { amount = 10, paid_at = "2026-03-10" };

        using var first = await client.PostIdempotentAsync(path, body, "pay-once");
        using var replay = await client.PostIdempotentAsync(path, body, "pay-once");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await first.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.CustomerPaymentSource));
    }
}
