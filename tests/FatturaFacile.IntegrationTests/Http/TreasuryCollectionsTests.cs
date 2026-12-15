// <copyright file="TreasuryCollectionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The expected collections: list, aging, dunning, receipts and the guards.</summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryCollectionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/treasury/collections";

    [Fact]
    public async Task Collections_AreListedAgedAndDunned()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrCollect");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var late = await AddAsync(world.Tenant, 100m, today.AddDays(-45));
        _ = await AddAsync(world.Tenant, 50m, today.AddDays(20));

        using var aging = await client.GetAtAsync($"{Root}/aging");
        var buckets = (await aging.ReadJsonAsync()).GetProperty("data");
        using var dunning = await client.GetAtAsync($"{Root}/dunning-readiness");
        var raised = (await dunning.ReadJsonAsync()).GetProperty("data");
        using var again = await client.GetAtAsync($"{Root}/dunning-readiness");
        using var list = await client.GetAtAsync($"{Root}?status=overdue&customer_id={Guid.Empty}");
        using var all = await client.GetAtAsync(Root);

        Assert.Equal(150m, buckets.GetProperty("total_open_receivables").GetDecimal());
        Assert.Equal(100m, buckets.GetProperty("buckets").GetProperty("31_60").GetDecimal());
        Assert.Equal(1, raised.GetProperty("evaluated_count").GetInt32());
        Assert.Equal(late.ToString(), raised.GetProperty("overdue_items")[0].Id());
        Assert.Equal(2, raised.GetProperty("overdue_items")[0].GetProperty("dunning_level").GetInt32());
        Assert.Equal(0, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("evaluated_count").GetInt32());
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Record_AddsReceiptsUpToTheExpectedAmount_AndPaysTheInvoice()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrCollectRecord");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Verdi", iban: null);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-C1", new DateOnly(2026, 3, 1), null, 100m);
        var linked = await AddAsync(world.Tenant, 100m, new DateOnly(2026, 4, 1), invoice);
        var tooLarge = await AddAsync(world.Tenant, 500m, new DateOnly(2026, 4, 1), invoice);

        using var partial = await client.PostAsJsonAsync($"{Root}/{linked}/record", new { amount = 40m, collection_date = "2026-03-20" });
        using var rest = await client.PostAsJsonAsync($"{Root}/{linked}/record", new { amount = 60m });
        using var over = await client.PostAsJsonAsync($"{Root}/{linked}/record", new { amount = 1m });
        using var invoiceOver = await client.PostAsJsonAsync($"{Root}/{tooLarge}/record", new { amount = 200m });
        using var empty = await client.PostAsJsonAsync($"{Root}/{linked}/record", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/record", new { amount = 1m });
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/{linked}/record", new { amount = 1m });

        Assert.Equal("partial", (await partial.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("collected", (await rest.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, over.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoiceOver.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("amount");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private Task<Guid> AddAsync(Guid tenant, decimal amount, DateOnly due, Guid? invoice = null) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var collection = new ReceivableCollection { CustomerId = Guid.NewGuid(), InvoiceId = invoice, ExpectedAmount = amount, DueDate = due };
            collection.AssignTenant(tenant);
            _ = ctx.Set<ReceivableCollection>().Add(collection);
            _ = await ctx.SaveChangesAsync();
            return collection.Id;
        });
}
