// <copyright file="LiquidityManualItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The manual forecast items of the liquidity planning.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityManualItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/liquidity-planning/manual-items";

    [Fact]
    public async Task Item_IsAddedListedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpItems");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await reader.GetAtAsync(Root);
        using var rent = await client.PostAsJsonAsync(Root, new { label = "Rent", tier = "certain", category = "lease", direction = "outflow", amount = 1200.5, currency = "chf", first_date = "2027-02-01", frequency = "monthly", end_date = "2027-12-01", is_active = false, notes = "Office" });
        using var grant = await client.PostAsJsonAsync(Root, new { label = "Grant", tier = "probable", category = "other", direction = "inflow", amount = 5000, currency = "EUR", first_date = "2027-01-15", frequency = "once" });
        var item = (await rent.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{item.Id()}";
        using var changed = await client.PutAsJsonAsync(path, new { label = "Rent 2", tier = "estimated", category = "lease", direction = "outflow", amount = 99, currency = "EUR", first_date = "2027-03-01", frequency = "yearly" });
        using var listed = await reader.GetAtAsync(Root);
        using var deleted = await client.DeleteAtAsync(path);
        using var afterDelete = await reader.GetAtAsync(Root);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var changeMissing = await client.PutAsJsonAsync(path, new { label = "Gone", tier = "certain", category = "other", direction = "inflow", amount = 1, currency = "EUR", first_date = "2027-03-01", frequency = "once" });

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, rent.StatusCode);
        Assert.Equal(("Rent", "certain", "lease", "outflow", "1200.50", "CHF", "2027-02-01", "monthly", "2027-12-01", "Office", false), (Text(item, "label"), Text(item, "tier"), Text(item, "category"), Text(item, "direction"), Text(item, "amount"), Text(item, "currency"), Text(item, "first_date"), Text(item, "frequency"), Text(item, "end_date"), Text(item, "notes"), item.GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.Created, grant.StatusCode);
        var granted = (await grant.ReadJsonAsync()).GetProperty("data");
        Assert.True(granted.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, granted.GetProperty("end_date").ValueKind);
        Assert.Equal(JsonValueKind.Null, granted.GetProperty("notes").ValueKind);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Grant", "Rent 2"], rows.Select(r => Text(r, "label")));
        Assert.Equal(("99.00", "yearly", true), (Text(rows[1], "amount"), Text(rows[1], "frequency"), rows[1].GetProperty("is_active").GetBoolean()));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Single((await afterDelete.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeMissing.StatusCode);
    }

    [Fact]
    public async Task Item_OfAnotherTenant_StaysInvisible()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpItemsTenant");
        var other = await factory.SeedPurchasesWorldAsync("LpItemsOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, ItemBody());
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var strangerList = await stranger.GetAtAsync(Root);
        using var strangerDelete = await stranger.DeleteAtAsync($"{Root}/{id}");

        Assert.Empty((await strangerList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, strangerDelete.StatusCode);
    }

    [Fact]
    public async Task Item_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpItemRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new { label = new string('l', 151), tier = "sure", category = "misc", direction = "sideways", amount = 0, currency = "EU", first_date = "2027-05-01", frequency = "daily", end_date = "2027-04-01", notes = new string('n', 2001) });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { label = 5, amount = "lots", first_date = "01/05/2027", is_active = "perhaps" });
        using var readerWrites = await reader.PostAsJsonAsync(Root, ItemBody());
        using var memberReads = await member.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("label", "tier", "category", "direction", "amount", "currency", "first_date", "frequency");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("label", "tier", "category", "direction", "amount", "currency", "frequency", "end_date", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("label", "amount", "first_date", "is_active");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    private static object ItemBody() => new { label = "Tax", tier = "certain", category = "tax", direction = "outflow", amount = 10, currency = "EUR", first_date = "2027-06-30", frequency = "quarterly" };

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
