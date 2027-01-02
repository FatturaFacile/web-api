// <copyright file="SalesKpisTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesKpisTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/sales/kpis";
    private const string Period = "from=2026-01-01&to=2026-12-31";

    [Fact]
    public async Task EmptyTenant_ReportsZeroes()
    {
        var world = await factory.SeedCatalogWorldAsync("KpisEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Path}?{Period}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("2026-01-01", "2026-12-31"), (data.GetProperty("period").GetProperty("from").GetString(), data.GetProperty("period").GetProperty("to").GetString()));
        Assert.Equal(0, data.GetProperty("order_backlog").GetProperty("open_orders").GetInt32());
        Assert.Equal(0, data.GetProperty("quote_conversion").GetProperty("quotes").GetInt32());
        Assert.Equal(0, data.GetProperty("returns").GetProperty("opened").GetInt32());
    }

    [Fact]
    public async Task QuotesOrdersAndDeliveries_AreCounted()
    {
        var world = await factory.SeedCatalogWorldAsync("KpisFlow");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateQuoteAsync(contact);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);

        var before = await KpisAsync(client);
        _ = await client.ShipOkAsync(order.Id());
        var after = await KpisAsync(client);

        Assert.Equal(1, before.GetProperty("quote_conversion").GetProperty("quotes").GetInt32());
        Assert.Equal((1, 1), (before.GetProperty("order_backlog").GetProperty("open_orders").GetInt32(), before.GetProperty("order_backlog").GetProperty("open_lines").GetInt32()));
        Assert.Equal(100m, before.GetProperty("order_backlog").GetProperty("open_net_value").AsDecimal());
        Assert.Equal(0m, before.GetProperty("fill_rate").GetProperty("quantity_delivered").AsDecimal());
        Assert.Equal(0, after.GetProperty("order_backlog").GetProperty("open_orders").GetInt32());
        Assert.Equal((1, 2m), (after.GetProperty("fill_rate").GetProperty("lines_fully_delivered").GetInt32(), after.GetProperty("fill_rate").GetProperty("quantity_delivered").AsDecimal()));
    }

    [Fact]
    public async Task ReturnsOpenedInThePeriod_AreCounted()
    {
        var world = await factory.SeedCatalogWorldAsync("KpisReturns");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.RequestFromInvoiceAsync(contact);

        // The return opens today: the period reaches the end of the current year.
        var data = await KpisAsync(client, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"from=2026-01-01&to={DateTime.UtcNow.Year}-12-31"));

        Assert.Equal(1, data.GetProperty("returns").GetProperty("opened").GetInt32());
        Assert.Equal(0, data.GetProperty("returns").GetProperty("credited").GetInt32());
    }

    [Fact]
    public async Task InvalidPeriod_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("KpisInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync(Path);
        using var reversed = await client.GetAtAsync($"{Path}?from=2026-05-01&to=2026-04-01");
        using var malformed = await client.GetAtAsync($"{Path}?from=yesterday&to=2026-04-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        var body = await missing.ReadJsonAsync();
        Assert.True(body.HasError("from") && body.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("from"));
    }

    [Fact]
    public async Task Access_IsEnforced()
    {
        var world = await factory.SeedCatalogWorldAsync("KpisAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousResponse = await anonymous.GetAtAsync($"{Path}?{Period}");
        using var deniedResponse = await denied.GetAtAsync($"{Path}?{Period}");
        using var readerResponse = await reader.GetAtAsync($"{Path}?{Period}");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerResponse.StatusCode);
    }

    private static async Task<JsonElement> KpisAsync(HttpClient client, string period = Period)
    {
        using var response = await client.GetAtAsync($"{Path}?{period}");
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
