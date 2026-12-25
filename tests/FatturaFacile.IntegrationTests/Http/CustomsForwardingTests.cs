// <copyright file="CustomsForwardingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Forwarding quotes and consolidations of customs, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsForwardingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Dossiers = CustomsTestSupport.Root + "/dossiers";
    private const string Grids = CustomsTestSupport.Root + "/tariff-grids";
    private const string Consolidations = CustomsTestSupport.Root + "/consolidations";

    /// <summary>A quote from the grid applies the discount; a sent quote marks the dossier; an answered one is final.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GridQuote_PricesWithDiscount_AndFollowsItsStatus()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsQuote");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var dossier = await OpenAsync(client, world.Customer, 120.5m, "CHF");
        var quotes = $"{Dossiers}/{dossier}/quotes";

        using var noGrid = await client.PostAtAsync(quotes + "/from-grid");
        using var grid = await client.PostJsonAsync(Grids, new { name = "Road", service_type = "forwarding", currency = "CHF", valid_from = "2020-01-01" });
        var gridId = CustomsTestSupport.Id(await grid.DataAsync(HttpStatusCode.Created));
        using var noRate = await client.PostAtAsync(quotes + "/from-grid");
        using var rate = await client.PostJsonAsync($"{Grids}/{gridId}/rates", new { basis = "flat", rate = 100 });
        _ = await rate.DataAsync(HttpStatusCode.Created);
        using var discount = await client.PutJsonAsync(CustomsTestSupport.Root + "/service-discounts", new { contact_id = world.Customer, service_type = "forwarding", discount_percent = 10 });
        using var unknownGrid = await client.PostJsonAsync(quotes + "/from-grid", new { tariff_grid_id = Guid.NewGuid() });
        using var created = await client.PostJsonAsync(quotes + "/from-grid", new { tariff_grid_id = gridId });
        var quote = await created.DataAsync(HttpStatusCode.Created);
        var status = $"{CustomsTestSupport.Root}/quotes/{CustomsTestSupport.Id(quote)}/status";
        using var bad = await client.PostJsonAsync(status, new { status = "draft" });
        using var sent = await client.PostJsonAsync(status, new { status = "sent" });
        using var accepted = await client.PostJsonAsync(status, new { status = "accepted" });
        using var again = await client.PostJsonAsync(status, new { status = "rejected" });
        using var shown = await client.GetAtAsync($"{Dossiers}/{dossier}");
        using var listed = await client.GetAtAsync(quotes);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noGrid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownGrid.StatusCode);
        Assert.Equal(90m, quote.GetProperty("total_amount").GetDecimal());
        Assert.Equal("draft", quote.GetProperty("status").GetString());
        Assert.StartsWith("FRE-", quote.GetProperty("quote_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Road (flat)", quote.GetProperty("lines")[0].GetProperty("description").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal("sent", (await sent.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("accepted", (await accepted.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        var record = await shown.DataAsync();
        Assert.Equal("quoted", record.GetProperty("status").GetString());
        Assert.Equal(1, record.GetProperty("quotes").GetArrayLength());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
    }

    /// <summary>A spot quote totals its lines and checks them; readers and strangers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SpotQuote_TotalsItsLines_AndIsGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsSpot");
        var other = await factory.SeedSdiWorldAsync("CustomsSpotOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "CustomsSpotReader", TenantRoles.Member, "customs.read");
        using var reader = await factory.CreateBearerClientAsync(email);
        var dossier = await OpenAsync(client, world.Customer, 10m, "CHF");
        var quotes = $"{Dossiers}/{dossier}/quotes";
        var body = new { valid_until = "2027-01-31", lines = new[] { new { description = "Pickup", quantity = 2, unit_price = 12.5 }, new { description = "Fee", quantity = 1, unit_price = 0.0 } } };

        using var created = await client.PostJsonAsync(quotes + "/spot", body);
        using var empty = await client.PostJsonAsync(quotes + "/spot", new { });
        using var wrong = await client.PostJsonAsync(quotes + "/spot", new { lines = new[] { new { description = string.Empty, quantity = 0, unit_price = -1 } } });
        using var foreign = await stranger.GetAtAsync(quotes);
        using var read = await reader.GetAtAsync(quotes);
        using var write = await reader.PostJsonAsync(quotes + "/spot", body);
        using var unknown = await client.PostJsonAsync($"{CustomsTestSupport.Root}/quotes/{Guid.NewGuid()}/status", new { status = "sent" });

        var quote = await created.DataAsync(HttpStatusCode.Created);
        Assert.True(quote.GetProperty("is_spot").GetBoolean());
        Assert.Equal(25m, quote.GetProperty("total_amount").GetDecimal());
        Assert.Equal("2027-01-31", quote.GetProperty("valid_until").GetString());
        Assert.Equal(2, quote.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The freight is shared by weight once, as direct costs of the dossiers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consolidation_SharesTheFreightOnce()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsGroupage");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await OpenAsync(client, world.Customer, 100m, "CHF");
        var second = await OpenAsync(client, world.Customer, 300m, "CHF");
        var euro = await OpenAsync(client, world.Customer, 5m, "EUR");
        var body = new { reference = "GRP-1", carrier_name = "Carrier", departure_on = "2027-01-10", freight_cost = 100, currency = "CHF" };

        using var created = await client.PostJsonAsync(Consolidations, body);
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
        using var duplicate = await client.PostJsonAsync(Consolidations, body);
        using var invalid = await client.PostJsonAsync(Consolidations, new { });
        using var weightless = await client.PostAtAsync($"{Consolidations}/{id}/allocate");
        using var attached = await client.PostAtAsync($"{Consolidations}/{id}/dossiers/{first}");
        using var attachedSecond = await client.PostAtAsync($"{Consolidations}/{id}/dossiers/{second}");
        using var attachedEuro = await client.PostAtAsync($"{Consolidations}/{id}/dossiers/{euro}");
        using var mixed = await client.PostAtAsync($"{Consolidations}/{id}/allocate");
        using var other = await client.PostJsonAsync(Consolidations, new { reference = "GRP-2", freight_cost = 1, currency = "CHF" });
        var otherId = CustomsTestSupport.Id(await other.DataAsync(HttpStatusCode.Created));
        using var moved = await client.PostAtAsync($"{Consolidations}/{otherId}/dossiers/{euro}");
        using var allocated = await client.PostAtAsync($"{Consolidations}/{id}/allocate");
        var shares = await allocated.DataAsync();
        using var twice = await client.PostAtAsync($"{Consolidations}/{id}/allocate");
        using var late = await client.PostAtAsync($"{Consolidations}/{id}/dossiers/{euro}");
        using var leaving = await client.PostAtAsync($"{Consolidations}/{otherId}/dossiers/{first}");
        using var unknown = await client.PostAtAsync($"{Consolidations}/{Guid.NewGuid()}/allocate");
        using var shown = await client.GetAtAsync($"{Dossiers}/{second}");
        using var listed = await client.GetAtAsync(Consolidations + "?sort_by=reference");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weightless.StatusCode);
        Assert.Equal(first, CustomsTestSupport.Id(await attached.DataAsync()));
        Assert.Equal(HttpStatusCode.OK, attachedSecond.StatusCode);
        Assert.Equal(HttpStatusCode.OK, attachedEuro.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mixed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal([25m, 75m], shares.EnumerateArray().Select(s => s.GetProperty("share").GetDecimal()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, leaving.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(75m, (await shown.DataAsync()).GetProperty("charges")[0].GetProperty("amount").GetDecimal());
        var rows = await listed.DataAsync();
        Assert.Equal("allocated", rows[0].GetProperty("status").GetString());
        Assert.Equal(2, rows[0].GetProperty("dossiers").GetArrayLength());
    }

    private static async Task<Guid> OpenAsync(HttpClient client, Guid customer, decimal weight, string currency)
    {
        using var created = await client.PostJsonAsync(Dossiers, new { customer_contact_id = customer, service_type = "forwarding", direction = "import", currency, gross_weight_kg = weight });
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }
}
