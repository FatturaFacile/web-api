// <copyright file="WmsPickingWavesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// Picking waves: simulation, generation with stock holds, listing, assignment, routing, pick list, cancellation and deletion.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class WmsPickingWavesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Waves = "/api/v1/wms/picking/waves";

    [Fact]
    public async Task PreviewStoreAndLifeCycle_HoldAndGiveBackTheOrders()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwaveLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);
        var body = new { warehouse_id = seeded.Warehouse, strategy = "batch" };

        using var preview = await client.PostAsJsonAsync($"{Waves}/preview", body);
        using var stored = await client.PostAsJsonAsync(Waves, body);
        var previewed = await preview.ReportDataAsync();
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        var wave = await stored.ReportDataAsync();
        var id = wave.GetProperty("id").GetString();
        Assert.Equal("draft", wave.GetProperty("status").GetString());
        Assert.StartsWith("PW-", wave.GetProperty("wave_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(previewed.GetProperty("totals").GetProperty("orders").GetInt32(), wave.GetProperty("orders").GetArrayLength());
        var lines = wave.GetProperty("tasks")[0].GetProperty("lines").EnumerateArray().ToList();
        Assert.NotEmpty(lines);
        Assert.All(lines, line => Assert.NotEmpty(line.GetProperty("allocations").EnumerateArray()));
        Assert.NotEmpty(wave.GetProperty("locations").EnumerateArray());

        using var again = await client.PostAsJsonAsync(Waves, body);
        using var listed = await client.GetAsync(new Uri($"{Waves}?wave_status=draft&strategy=batch&search=PW&warehouse_id={seeded.Warehouse}", UriKind.Relative));
        using var updated = await client.PutAsJsonAsync($"{Waves}/{id}", new { notes = "Dock 2" });
        using var recalculated = await client.PostAsync(new Uri($"{Waves}/{id}/recalculate-route", UriKind.Relative), content: null);
        using var data = await client.GetAsync(new Uri($"{Waves}/{id}/pick-list", UriKind.Relative));
        using var html = await client.GetAsync(new Uri($"{Waves}/{id}/pick-list?format=html", UriKind.Relative));
        using var pdf = await client.GetAsync(new Uri($"{Waves}/{id}/pick-list?format=pdf", UriKind.Relative));
        using var released = await client.PostAsync(new Uri($"{Waves}/{id}/release", UriKind.Relative), content: null);
        using var deleteReleased = await client.DeleteAsync(new Uri($"{Waves}/{id}", UriKind.Relative));
        using var cancelled = await client.PostAsync(new Uri($"{Waves}/{id}/cancel", UriKind.Relative), content: null);
        using var deleted = await client.DeleteAsync(new Uri($"{Waves}/{id}", UriKind.Relative));
        using var gone = await client.GetAsync(new Uri($"{Waves}/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(1, (await listed.ReportDataAsync()).GetArrayLength());
        Assert.Equal("Dock 2", (await updated.ReportDataAsync()).GetProperty("notes").GetString());
        Assert.Equal(HttpStatusCode.OK, recalculated.StatusCode);
        Assert.Equal(id, (await data.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal("text/html", html.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("released", (await released.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleteReleased.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task ClusterWave_TakesTheCart_AndGivesItBack()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwaveCluster");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);

        using var withoutCart = await client.PostAsJsonAsync(Waves, new { warehouse_id = seeded.Warehouse, strategy = "cluster" });
        using var stored = await client.PostAsJsonAsync(Waves, new { warehouse_id = seeded.Warehouse, strategy = "cluster", cart_id = seeded.Cart, auto_release = true });
        var wave = await stored.ReportDataAsync();
        var id = wave.GetProperty("id").GetString();
        using var sameCart = await client.PostAsJsonAsync($"{Waves}/{id}/assign", new { cart_id = seeded.Cart });
        using var nothing = await client.PostAsJsonAsync($"{Waves}/{id}/assign", new { });
        using var stranger = await client.PostAsJsonAsync($"{Waves}/{id}/assign", new { user_id = Guid.NewGuid() });
        using var cancelled = await client.PostAsync(new Uri($"{Waves}/{id}/cancel", UriKind.Relative), content: null);
        using var second = await client.PostAsJsonAsync(Waves, new { warehouse_id = seeded.Warehouse, strategy = "cluster", cart_id = seeded.Cart });

        (await withoutCart.ReadJsonAsync()).AssertErrors("cart_id");
        Assert.Equal("released", wave.GetProperty("status").GetString());
        Assert.All(wave.GetProperty("orders").EnumerateArray(), order => Assert.Equal(JsonValueKind.String, order.GetProperty("cart_slot_code").ValueKind));
        Assert.Equal(HttpStatusCode.OK, sameCart.StatusCode);
        (await nothing.ReadJsonAsync()).AssertErrors("user_id");
        (await stranger.ReadJsonAsync()).AssertErrors("user_id");
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task InvalidRequests_AreRefused_AndForeignCompaniesSeeNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("PwaveInvalid");
        var other = await factory.SeedInvoicingWorldAsync("PwaveInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var seeded = await factory.SeedPickingWaveWorldAsync(world.Tenant);

        using var empty = await client.PostAsJsonAsync(Waves, new { });
        using var badRule = await client.PostAsJsonAsync($"{Waves}/preview", new { rule_id = Guid.NewGuid() });
        using var badFilter = await client.GetAsync(new Uri($"{Waves}?wave_status=nope", UriKind.Relative));
        using var stored = await client.PostAsJsonAsync(Waves, new { warehouse_id = seeded.Warehouse, strategy = "zone" });
        var id = (await stored.ReportDataAsync()).GetProperty("id").GetString();
        using var cartOnZone = await client.PostAsJsonAsync($"{Waves}/{id}/assign", new { cart_id = seeded.Cart });
        using var badFormat = await client.GetAsync(new Uri($"{Waves}/{id}/pick-list?format=xml", UriKind.Relative));
        using var hidden = await foreign.GetAsync(new Uri($"{Waves}/{id}", UriKind.Relative));

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id");
        (await badRule.ReadJsonAsync()).AssertErrors("rule_id");
        (await badFilter.ReadJsonAsync()).AssertErrors("wave_status");
        (await cartOnZone.ReadJsonAsync()).AssertErrors("cart_id");
        (await badFormat.ReadJsonAsync()).AssertErrors("format");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }
}
