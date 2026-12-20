// <copyright file="ArubaInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The list of the invoices sent and received through Aruba, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaInvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Incoming = ArubaTestSupport.Root + "/invoices-in";
    private const string Outgoing = ArubaTestSupport.Root + "/invoices-out";

    /// <summary>The list shows the invoices of one direction of the company, newest invoice first, without notifications.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_ShowsTheInvoicesOfOneDirection()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaInvoices");
        var older = await factory.AddTransmissionAsync(world.Tenant, configure: Configure("Alpha Srl", "A-1", new DateOnly(2026, 1, 10), ArubaInvoiceStatuses.Delivered));
        var newer = await factory.AddTransmissionAsync(world.Tenant, configure: Configure("Beta Spa", "B-2", new DateOnly(2026, 2, 10), ArubaInvoiceStatuses.Received));
        _ = await factory.AddTransmissionAsync(world.Tenant, ArubaDirections.Out, Configure("Gamma", "C-3", new DateOnly(2026, 2, 11), ArubaInvoiceStatuses.Sent));
        _ = await factory.AddTransmissionAsync(world.Foreign, configure: Configure("Delta", "D-4", new DateOnly(2026, 2, 12), ArubaInvoiceStatuses.Received));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var incoming = await client.GetAtAsync(Incoming);
        using var outgoing = await client.GetAtAsync(Outgoing);

        var rows = (await incoming.ReadJsonAsync()).GetProperty("data");
        Assert.Equal([newer.Id, older.Id], rows.EnumerateArray().Select(r => r.GetProperty("id").GetGuid()));
        var first = rows[0];
        Assert.Equal("in", first.GetProperty("direction").GetString());
        Assert.Equal("Beta Spa", first.GetProperty("sender").GetProperty("description").GetString());
        Assert.Equal("B-2", first.GetProperty("invoice_number").GetString());
        Assert.Equal("2026-02-10", first.GetProperty("invoice_date").GetString());
        Assert.True(first.GetProperty("is_final").GetBoolean());
        Assert.False(rows[1].GetProperty("is_final").GetBoolean());
        Assert.False(first.GetProperty("has_xml").GetBoolean());
        Assert.False(first.GetProperty("signed").GetBoolean());
        Assert.Empty(first.GetProperty("async_errors").EnumerateArray());
        Assert.False(first.TryGetProperty("notifications", out _));
        Assert.False(first.TryGetProperty("esiti", out _));
        Assert.Equal(1, (await outgoing.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>The filters narrow the list by state, text, date and import.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_AppliesTheFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaInvoicesFilters");
        var january = await factory.AddTransmissionAsync(world.Tenant, configure: Configure("Alpha Srl", "A-1", new DateOnly(2026, 1, 10), ArubaInvoiceStatuses.Delivered));
        var february = await factory.AddTransmissionAsync(world.Tenant, configure: t =>
        {
            Configure("Beta Spa", "B-2", new DateOnly(2026, 2, 10), ArubaInvoiceStatuses.Received)(t);
            t.ImportedAt = DateTime.UtcNow;
            t.PassiveInvoiceId = Guid.NewGuid();
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        Assert.Equal([january.Id], await IdsAsync(client, "?status=delivered"));
        Assert.Equal([february.Id], await IdsAsync(client, "?search=BETA"));
        Assert.Equal([january.Id], await IdsAsync(client, "?search=a-1"));
        Assert.Equal([february.Id], await IdsAsync(client, "?from=2026-02-01"));
        Assert.Equal([january.Id], await IdsAsync(client, "?to=2026-01-31"));
        Assert.Equal([february.Id], await IdsAsync(client, "?imported=1"));
        Assert.Equal([january.Id], await IdsAsync(client, "?imported=false"));
        Assert.Empty(await IdsAsync(client, "?status=delivered&imported=true"));
        Assert.Equal(2, (await IdsAsync(client, "?per_page=100")).Count);
    }

    /// <summary>The filters are checked, and a direction that is neither in nor out is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_ValidatesTheFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaInvoicesInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var status = await client.GetAtAsync(Incoming + "?status=lost");
        using var page = await client.GetAtAsync(Incoming + "?per_page=101");
        using var date = await client.GetAtAsync(Incoming + "?from=yesterday");
        using var flag = await client.GetAtAsync(Incoming + "?imported=maybe");
        using var search = await client.GetAtAsync(Incoming + "?search=" + new string('s', 101));
        using var direction = await client.GetAtAsync(ArubaTestSupport.Root + "/invoices-sideways");

        Assert.True((await status.ReadJsonAsync()).HasError("status"));
        Assert.True((await page.ReadJsonAsync()).HasError("per_page"));
        Assert.True((await date.ReadJsonAsync()).HasError("from"));
        Assert.True((await flag.ReadJsonAsync()).HasError("imported"));
        Assert.True((await search.ReadJsonAsync()).HasError("search"));
        Assert.Equal(HttpStatusCode.NotFound, direction.StatusCode);
    }

    /// <summary>The list needs a session and the invoicing module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task List_IsProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaInvoicesAccess");
        var deniedEmail = await factory.AddInvoicingDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Incoming);
        using var forbidden = await denied.GetAtAsync(Outgoing);
        using var read = await reader.GetAtAsync(Incoming);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }

    private static Action<ArubaTransmission> Configure(string sender, string number, DateOnly date, string status) => t =>
    {
        t.SenderDescription = sender;
        t.InvoiceNumber = number;
        t.InvoiceDate = date;
        t.Status = status;
    };

    private static async Task<List<Guid>> IdsAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Incoming + query);
        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. body.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("id").GetGuid())];
    }
}
