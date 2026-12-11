// <copyright file="InventoryWarrantyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryWarrantyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/warranties/lookup";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Lookup_ShowsThePurchaseTheWarrantyAndTheOpenRepairs()
    {
        var world = await factory.SeedInventoryWorldAsync("Warranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var number = $"SN-{Guid.NewGuid():N}";
        var serial = await factory.AddSerialAsync(world.Tenant, stock.ItemA, number, s =>
        {
            s.RecordSale(customer, Today.AddDays(-30), 99.9m, "CHF", "Two years");
            s.SetWarranty(Today.AddDays(-30), Today.AddDays(45));
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var opened = await owner.PostAsJsonAsync(InventoryTestSupport.Root + "/repair-orders", new { stock_serial_number_id = serial, fault_description = "Does not start" });
        Assert.Equal(HttpStatusCode.Created, opened.StatusCode);

        using var response = await owner.GetAtAsync($"{Root}?serial_number={number}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(serial.ToString(), data.GetProperty("stock_serial_number_id").GetString());
        Assert.Equal(number, data.GetProperty("serial_number").GetString());
        Assert.Equal(stock.ItemA.ToString(), data.GetProperty("stock_item_id").GetString());
        Assert.Equal("Item A", data.GetProperty("item_name").GetString());
        Assert.Equal(customer.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal(99.9m, data.GetProperty("purchase_value").GetDecimal());
        Assert.Equal("CHF", data.GetProperty("purchase_currency").GetString());
        Assert.Equal("Two years", data.GetProperty("warranty_terms").GetString());
        Assert.Equal(Today.AddDays(-30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("purchase_date").GetString());
        Assert.Equal(Today.AddDays(45).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("warranty_end_date").GetString());
        Assert.Equal("active", data.GetProperty("warranty").GetProperty("status").GetString());
        Assert.Equal(45, data.GetProperty("warranty").GetProperty("days_left").GetInt32());
        Assert.Equal(1, data.GetProperty("open_repairs").GetInt32());
    }

    [Fact]
    public async Task Lookup_ReportsExpiredNotStartedAndMissingWarranties_AndIgnoresFinishedRepairs()
    {
        var world = await factory.SeedInventoryWorldAsync("Warranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var expired = $"SN-{Guid.NewGuid():N}";
        var later = $"SN-{Guid.NewGuid():N}";
        var bare = $"SN-{Guid.NewGuid():N}";
        var expiredId = await factory.AddSerialAsync(world.Tenant, stock.ItemA, expired, s =>
        {
            s.RecordSale(customer, null, null, null, null);
            s.SetWarranty(Today.AddDays(-400), Today.AddDays(-5));
        });
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, later, s => s.SetWarranty(Today.AddDays(5), Today.AddDays(100)));
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, bare);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var opened = await owner.PostAsJsonAsync(InventoryTestSupport.Root + "/repair-orders", new { stock_serial_number_id = expiredId, fault_description = "Cracked" });
        var repair = (await opened.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var cancelled = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/repair-orders/{repair}/status", new { status = "cancelled" });
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);

        using var expiredResponse = await owner.GetAtAsync($"{Root}?serial_number={expired}");
        using var laterResponse = await owner.GetAtAsync($"{Root}?serial_number={later}");
        using var bareResponse = await owner.GetAtAsync($"{Root}?serial_number={bare}");

        var expiredData = (await expiredResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("expired", expiredData.GetProperty("warranty").GetProperty("status").GetString());
        Assert.Equal(0, expiredData.GetProperty("warranty").GetProperty("days_left").GetInt32());
        Assert.Equal(0, expiredData.GetProperty("open_repairs").GetInt32());
        var laterData = (await laterResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("not_started", laterData.GetProperty("warranty").GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, laterData.GetProperty("warranty").GetProperty("days_left").ValueKind);
        var bareData = (await bareResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("none", bareData.GetProperty("warranty").GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, bareData.GetProperty("contact_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, bareData.GetProperty("purchase_value").ValueKind);
    }

    [Fact]
    public async Task Lookup_ValidatesTheQuery_AndFindsOnlyOwnSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("Warranty");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var number = $"SN-{Guid.NewGuid():N}";
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, number);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var empty = await owner.GetAtAsync(Root);
        using var tooLong = await owner.GetAtAsync($"{Root}?serial_number={new string('x', 101)}");
        using var unknown = await owner.GetAtAsync($"{Root}?serial_number=NOPE");
        using var read = await reader.GetAtAsync($"{Root}?serial_number={number}");
        using var byDenied = await denied.GetAtAsync($"{Root}?serial_number={number}");
        using var byStranger = await stranger.GetAtAsync($"{Root}?serial_number={number}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("serial_number", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byStranger.StatusCode);
    }
}
