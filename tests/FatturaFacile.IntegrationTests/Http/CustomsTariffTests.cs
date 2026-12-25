// <copyright file="CustomsTariffTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Tariff grids and service discounts of customs, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomsTariffTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Grids = CustomsTestSupport.Root + "/tariff-grids";
    private const string Discounts = CustomsTestSupport.Root + "/service-discounts";

    /// <summary>A grid is created, listed, changed, given rates and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Grid_FollowsItsLifeCycle()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Road");
        var one = $"{Grids}/{id}";

        using var listed = await client.GetAtAsync(Grids + "?sort_by=name");
        using var updated = await client.PutJsonAsync(one, new { name = "Road 2026", is_active = false, valid_to = "2026-12-31" });
        using var inverted = await client.PutJsonAsync(one, new { valid_to = "2025-01-01" });
        using var rate = await client.PostJsonAsync(one + "/rates", new { basis = "per_kg", rate = 1.2345, destination_country = "IT", min_weight_kg = 10, max_weight_kg = 100, minimum_charge = 50 });
        var rateData = await rate.DataAsync(HttpStatusCode.Created);
        using var shown = await client.GetAtAsync(one);
        using var removedRate = await client.DeleteAtAsync($"{one}/rates/{CustomsTestSupport.Id(rateData)}");
        using var removedAgain = await client.DeleteAtAsync($"{one}/rates/{CustomsTestSupport.Id(rateData)}");
        using var second = await client.PostJsonAsync(one + "/rates", new { basis = "flat", rate = 80 });
        using var deleted = await client.DeleteAtAsync(one);
        using var gone = await client.GetAtAsync(one);
        using var after = await client.GetAtAsync(Grids);

        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        var changed = await updated.DataAsync();
        Assert.Equal("Road 2026", changed.GetProperty("name").GetString());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal("2026-01-01", changed.GetProperty("valid_from").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.Equal(1.2345m, rateData.GetProperty("rate").GetDecimal());
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("rates").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, removedRate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(0, (await after.DataAsync()).GetArrayLength());
    }

    /// <summary>Wrong bodies, foreign records and readers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Grid_Routes_AreGuarded()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsGridGuard");
        var other = await factory.SeedSdiWorldAsync("CustomsGridOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "CustomsGridReader", TenantRoles.Member, "customs.read");
        using var reader = await factory.CreateBearerClientAsync(email);
        var id = await CreateAsync(client, "Sea");
        var otherGrid = await CreateAsync(client, "Air");
        var rate = await CustomsRateAsync(client, otherGrid);

        using var empty = await client.PostJsonAsync(Grids, new { });
        using var wrong = await client.PostJsonAsync(Grids, new { name = "x", service_type = "y", currency = "FR", valid_from = "2026-02-01", valid_to = "2026-01-01" });
        using var badRate = await client.PostJsonAsync($"{Grids}/{id}/rates", new { basis = "per_day", rate = -1, min_weight_kg = 10, max_weight_kg = 5 });
        using var foreign = await stranger.GetAtAsync($"{Grids}/{id}");
        using var foreignRate = await client.DeleteAtAsync($"{Grids}/{id}/rates/{rate}");
        using var unknown = await client.PutJsonAsync($"{Grids}/{Guid.NewGuid()}", new { name = "x" });
        using var read = await reader.GetAtAsync($"{Grids}/{id}");
        using var write = await reader.DeleteAtAsync($"{Grids}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    /// <summary>The discount of a customer on a service is created once and then changed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Discount_IsSavedPerCustomerAndService()
    {
        var world = await factory.SeedSdiWorldAsync("CustomsDiscount");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PutJsonAsync(Discounts, new { contact_id = world.Customer, service_type = "forwarding", discount_percent = 5 });
        using var changed = await client.PutJsonAsync(Discounts, new { contact_id = world.Customer, service_type = "forwarding", discount_percent = 7.5 });
        using var foreign = await client.PutJsonAsync(Discounts, new { contact_id = Guid.NewGuid(), service_type = "forwarding", discount_percent = 5 });
        using var tooHigh = await client.PutJsonAsync(Discounts, new { contact_id = world.Customer, service_type = "forwarding", discount_percent = 101 });
        using var empty = await client.PutJsonAsync(Discounts, new { });
        using var listed = await client.GetAtAsync(Discounts);

        Assert.Equal(CustomsTestSupport.Id(await created.DataAsync()), CustomsTestSupport.Id(await changed.DataAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooHigh.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var rows = await listed.DataAsync();
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(7.5m, rows[0].GetProperty("discount_percent").GetDecimal());
    }

    private static async Task<Guid> CreateAsync(HttpClient client, string name)
    {
        using var created = await client.PostJsonAsync(Grids, new { name, service_type = "forwarding", currency = "CHF", valid_from = "2026-01-01" });
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }

    private static async Task<Guid> CustomsRateAsync(HttpClient client, Guid grid)
    {
        using var created = await client.PostJsonAsync($"{Grids}/{grid}/rates", new { basis = "flat", rate = 10 });
        return CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
    }
}
