// <copyright file="InventoryShelfLifeRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryShelfLifeRuleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/sales/shelf-life-rules";

    [Fact]
    public async Task Create_StoresACustomerRule_WithTheDefaultsAndTheNames()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var category = await factory.AddItemCategoryAsync(world.Tenant, "Dairy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(Root, new { customer_id = customer, stock_item_id = stock.ItemA, min_residual_days = 90, enforcement_mode = "hard_block", reference_date_type = "delivery_date" });
        using var narrowed = await owner.PostAsJsonAsync(Root, new { customer_id = customer, stock_item_category_id = category, min_residual_percent = 33.33, enforcement_mode = "warn_with_override", reference_date_type = "order_date", priority = 5, is_active = false, notes = "Dairy only" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal((customer.ToString(), "Customer SA", stock.ItemA.ToString(), "Item A"), (data.GetProperty("customer_id").GetString(), data.GetProperty("customer_name").GetString(), data.GetProperty("stock_item_id").GetString(), data.GetProperty("stock_item_name").GetString()));
        Assert.Equal((90, "hard_block", "delivery_date", 0, true, 1), (data.GetProperty("min_residual_days").GetInt32(), data.GetProperty("enforcement_mode").GetString(), data.GetProperty("reference_date_type").GetString(), data.GetProperty("priority").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("specificity_tier").GetInt32()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("min_residual_percent").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("sales_channel").ValueKind);
        var second = await narrowed.DataAsync();
        Assert.Equal((33.33m, 5, false, "Dairy only", 2, "Dairy"), (second.GetProperty("min_residual_percent").GetDecimal(), second.GetProperty("priority").GetInt32(), second.GetProperty("is_active").GetBoolean(), second.GetProperty("notes").GetString(), second.GetProperty("specificity_tier").GetInt32(), second.GetProperty("stock_item_category_name").GetString()));
    }

    [Fact]
    public async Task Create_StoresAChannelRule_ByAnAdministrator()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);

        using var response = await admin.PostAsJsonAsync(Root, new { sales_channel = "GDO", min_residual_days = 0, min_residual_percent = 50, enforcement_mode = "warn_with_override", reference_date_type = "shipment_date" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal(("GDO", 0, 50m, 6), (data.GetProperty("sales_channel").GetString(), data.GetProperty("min_residual_days").GetInt32(), data.GetProperty("min_residual_percent").GetDecimal(), data.GetProperty("specificity_tier").GetInt32()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("customer_name").ValueKind);
    }

    [Fact]
    public async Task Create_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { customer_id = Guid.NewGuid(), sales_channel = "MARKET", stock_item_id = Guid.NewGuid(), stock_item_category_id = Guid.NewGuid(), min_residual_days = 36501, min_residual_percent = 100.5, enforcement_mode = "never", reference_date_type = "someday", priority = 1001, notes = new string('n', 2001) });
        using var negative = await owner.PostAsJsonAsync(Root, new { sales_channel = "B2B", min_residual_days = -1, min_residual_percent = -0.5, enforcement_mode = "hard_block", reference_date_type = "order_date", priority = -1001 });
        using var decimals = await owner.PostAsJsonAsync(Root, new { sales_channel = "B2B", min_residual_percent = 10.123, enforcement_mode = "hard_block", reference_date_type = "order_date" });
        using var typed = await owner.PostAsJsonAsync(Root, new { customer_id = "x", sales_channel = 3, stock_item_id = 4, stock_item_category_id = 5, min_residual_days = "soon", min_residual_percent = "half", enforcement_mode = 6, reference_date_type = 7, priority = "high", is_active = "maybe", notes = 8 });

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "customer_id", "sales_channel", "min_residual_days", "min_residual_percent", "enforcement_mode", "reference_date_type" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "customer_id", "sales_channel", "stock_item_id", "stock_item_category_id", "min_residual_days", "min_residual_percent", "enforcement_mode", "reference_date_type", "priority", "notes" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        var negativeErrors = (await negative.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "min_residual_days", "min_residual_percent", "priority" })
        {
            Assert.True(negativeErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, decimals.StatusCode);
        Assert.True((await decimals.ReadJsonAsync()).GetProperty("errors").TryGetProperty("min_residual_percent", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "customer_id", "sales_channel", "stock_item_id", "stock_item_category_id", "min_residual_days", "min_residual_percent", "enforcement_mode", "reference_date_type", "priority", "is_active", "notes" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }
    }

    [Fact]
    public async Task Writes_NeedAnOwnerOrAdministrator_AndTheWriteAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var writer = await factory.AddWriterAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var created = await owner.PostAsJsonAsync(Root, new { sales_channel = "B2B", min_residual_days = 10, enforcement_mode = "hard_block", reference_date_type = "order_date" });
        var id = (await created.DataAsync()).GetProperty("id").GetString();

        using var memberCreate = await member.PostAsJsonAsync(Root, new { sales_channel = "B2B", min_residual_days = 10, enforcement_mode = "hard_block", reference_date_type = "order_date" });
        using var memberUpdate = await member.PatchAsJsonAsync($"{Root}/{id}", new { priority = 3 });
        using var memberDelete = await member.DeleteAtAsync($"{Root}/{id}");
        using var readerCreate = await reader.PostAsJsonAsync(Root, new { sales_channel = "B2B", min_residual_days = 10, enforcement_mode = "hard_block", reference_date_type = "order_date" });
        using var memberShow = await member.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, memberCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberShow.StatusCode);
    }

    [Fact]
    public async Task List_ShowsTheHighestPriorityFirst_AndFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var low = await CreateAsync(owner, new { sales_channel = "GDO", min_residual_days = 10, priority = 1 });
        var high = await CreateAsync(owner, new { customer_id = customer, min_residual_days = 20, priority = 9 });
        var inactive = await CreateAsync(owner, new { sales_channel = "HORECA", stock_item_id = stock.ItemA, min_residual_days = 5, priority = 5, is_active = false });

        using var all = await reader.GetAtAsync(Root);
        using var byCustomer = await reader.GetAtAsync($"{Root}?customer_id={customer}");
        using var byChannel = await reader.GetAtAsync($"{Root}?sales_channel=GDO");
        using var byItem = await reader.GetAtAsync($"{Root}?stock_item_id={stock.ItemA}");
        using var active = await reader.GetAtAsync($"{Root}?is_active=true");
        using var notActive = await reader.GetAtAsync($"{Root}?is_active=false");
        using var badFilter = await reader.GetAtAsync($"{Root}?customer_id=nope");

        Assert.Equal([high, inactive, low], IdsOf(await all.ReadJsonAsync()));
        Assert.Equal([high], IdsOf(await byCustomer.ReadJsonAsync()));
        Assert.Equal([low], IdsOf(await byChannel.ReadJsonAsync()));
        Assert.Equal([inactive], IdsOf(await byItem.ReadJsonAsync()));
        Assert.Equal([high, low], IdsOf(await active.ReadJsonAsync()));
        Assert.Equal([inactive], IdsOf(await notActive.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task List_IsLimitedToTheTenantAndTheModule()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var other = await factory.SeedInventoryWorldAsync("ShelfLifeOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var own = await CreateAsync(owner, new { sales_channel = "B2B", min_residual_days = 10 });
        _ = await CreateAsync(stranger, new { sales_channel = "B2B", min_residual_days = 10 });

        using var mine = await owner.GetAtAsync(Root);
        using var byDenied = await denied.GetAtAsync(Root);
        using var foreignShow = await stranger.GetAtAsync($"{Root}/{own}");

        Assert.Equal([own], IdsOf(await mine.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheRule_Or404()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { sales_channel = "RETAIL", min_residual_percent = 25, notes = "Shop" });

        using var found = await owner.GetAtAsync($"{Root}/{id}");
        using var missing = await owner.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        var data = await found.DataAsync();
        Assert.Equal((id.ToString(), "RETAIL", 25m, "Shop"), (data.GetProperty("id").GetString(), data.GetProperty("sales_channel").GetString(), data.GetProperty("min_residual_percent").GetDecimal(), data.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheGivenFieldsOnly_ByPutOrPatch()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { sales_channel = "GDO", min_residual_days = 30, min_residual_percent = 40, notes = "first" });

        using var priority = await owner.PatchAsJsonAsync($"{Root}/{id}", new { priority = 7, is_active = false });
        using var scoped = await owner.PutAsJsonAsync($"{Root}/{id}", new { customer_id = customer, sales_channel = (string?)null, stock_item_id = stock.ItemA, enforcement_mode = "hard_block", reference_date_type = "order_date", notes = (string?)null });
        using var percentCleared = await owner.PatchAsJsonAsync($"{Root}/{id}", new { min_residual_percent = (decimal?)null, min_residual_days = 45 });
        using var untouched = await owner.PatchAsJsonAsync($"{Root}/{id}", new { });
        using var keptModes = await owner.PatchAsJsonAsync($"{Root}/{id}", new { enforcement_mode = "warn_with_override" });

        var first = await priority.DataAsync();
        Assert.Equal((7, false, "GDO", 30, 40m, "first"), (first.GetProperty("priority").GetInt32(), first.GetProperty("is_active").GetBoolean(), first.GetProperty("sales_channel").GetString(), first.GetProperty("min_residual_days").GetInt32(), first.GetProperty("min_residual_percent").GetDecimal(), first.GetProperty("notes").GetString()));
        var second = await scoped.DataAsync();
        Assert.Equal((customer.ToString(), "Customer SA", "Item A", "hard_block", "order_date", 1), (second.GetProperty("customer_id").GetString(), second.GetProperty("customer_name").GetString(), second.GetProperty("stock_item_name").GetString(), second.GetProperty("enforcement_mode").GetString(), second.GetProperty("reference_date_type").GetString(), second.GetProperty("specificity_tier").GetInt32()));
        Assert.Equal(JsonValueKind.Null, second.GetProperty("sales_channel").ValueKind);
        Assert.Equal(JsonValueKind.Null, second.GetProperty("notes").ValueKind);
        var third = await percentCleared.DataAsync();
        Assert.Equal((45, JsonValueKind.Null), (third.GetProperty("min_residual_days").GetInt32(), third.GetProperty("min_residual_percent").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(("warn_with_override", "order_date", 7), ((await keptModes.DataAsync()).GetProperty("enforcement_mode").GetString(), (await untouched.DataAsync()).GetProperty("reference_date_type").GetString(), (await untouched.DataAsync()).GetProperty("priority").GetInt32()));
    }

    [Fact]
    public async Task Update_KeepsAScopeAndAMinimum_AndValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { sales_channel = "GDO", min_residual_days = 30 });

        using var noScope = await owner.PatchAsJsonAsync($"{Root}/{id}", new { sales_channel = (string?)null });
        using var noMinimum = await owner.PatchAsJsonAsync($"{Root}/{id}", new { min_residual_days = (int?)null });
        using var nulledModes = await owner.PatchAsJsonAsync($"{Root}/{id}", new { enforcement_mode = (string?)null, reference_date_type = (string?)null });
        using var invalid = await owner.PatchAsJsonAsync($"{Root}/{id}", new { sales_channel = "MARKET", min_residual_percent = 101, priority = 5000 });
        using var missing = await owner.PatchAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { priority = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noScope.StatusCode);
        Assert.True((await noScope.ReadJsonAsync()).GetProperty("errors").TryGetProperty("customer_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMinimum.StatusCode);
        Assert.True((await noMinimum.ReadJsonAsync()).GetProperty("errors").TryGetProperty("min_residual_days", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulledModes.StatusCode);
        var modeErrors = (await nulledModes.ReadJsonAsync()).GetProperty("errors");
        Assert.True(modeErrors.TryGetProperty("enforcement_mode", out _));
        Assert.True(modeErrors.TryGetProperty("reference_date_type", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        using var after = await owner.GetAtAsync($"{Root}/{id}");
        Assert.Equal("GDO", (await after.DataAsync()).GetProperty("sales_channel").GetString());
    }

    [Fact]
    public async Task Delete_RemovesTheRule_ButKeepsTheRowForTheAudit()
    {
        var world = await factory.SeedInventoryWorldAsync("ShelfLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(owner, new { sales_channel = "GDO", min_residual_days = 30 });

        using var deleted = await owner.DeleteAtAsync($"{Root}/{id}");
        using var again = await owner.DeleteAtAsync($"{Root}/{id}");
        using var shown = await owner.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(1, await factory.ShelfLifeRuleRowsAsync(world.Tenant));
    }

    private static async Task<Guid> CreateAsync(HttpClient client, object body)
    {
        var fields = JsonSerializer.SerializeToElement(body).EnumerateObject().ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
        fields.TryAdd("enforcement_mode", JsonSerializer.SerializeToElement("warn_with_override"));
        fields.TryAdd("reference_date_type", JsonSerializer.SerializeToElement("shipment_date"));
        using var response = await client.PostAsJsonAsync(Root, fields);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.DataAsync()).GetProperty("id").GetString()!);
    }

    private static List<Guid> IdsOf(JsonElement envelope) =>
        [.. envelope.GetProperty("data").EnumerateArray().Select(r => Guid.Parse(r.GetProperty("id").GetString()!))];
}
