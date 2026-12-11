// <copyright file="GoodsReceivingSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.GoodsReceivingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The delivery tolerance settings and the incoming quality-control protocols.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class GoodsReceivingSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Tolerances = Root + "/tolerance-settings";

    private const string Rules = Root + "/qc-rules";

    [Fact]
    public async Task Tolerances_AreSavedReplacedListedAndRemoved()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrTolSettings");
        var (_, lines) = await factory.AddReceivableOrderAsync(world, PurchaseOrderStatus.Sent, (world.PlainCatalog, 10m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var initial = await client.GetAtAsync(Tolerances);
        var initialBody = await initial.ReadJsonAsync();
        using var tenant = await client.PutAsJsonAsync(Tolerances, new { scope_type = "tenant", scope_id = Guid.NewGuid(), over_delivery_tolerance_pct = 2.5m, under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" });
        var tenantData = (await tenant.ReadJsonAsync()).GetProperty("data");
        using var replaced = await client.PutAsJsonAsync(Tolerances, new { scope_type = "tenant", over_delivery_tolerance_pct = 4m, under_delivery_tolerance_pct = 2m, enforcement_mode = "block_require_buyer_approval" });
        using var supplier = await client.PutAsJsonAsync(Tolerances, new { scope_type = "supplier", scope_id = world.Supplier, over_delivery_tolerance_pct = 10m, under_delivery_tolerance_pct = 10m, enforcement_mode = "warn" });
        using var item = await client.PutAsJsonAsync(Tolerances, new { scope_type = "item", scope_id = world.LotItem, over_delivery_tolerance_pct = 1m, under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" });
        using var line = await client.PutAsJsonAsync(Tolerances, new { scope_type = "purchase_order_line", scope_id = lines[0], over_delivery_tolerance_pct = 0m, under_delivery_tolerance_pct = 0m, enforcement_mode = "warn" });
        using var list = await client.GetAtAsync(Tolerances);
        var listBody = await list.ReadJsonAsync();
        var rows = listBody.GetProperty("data").EnumerateArray().ToDictionary(r => r.GetProperty("scope_type").GetString()!);
        var supplierId = rows["supplier"].Id();
        using var removeSupplier = await client.DeleteAtAsync($"{Tolerances}/{supplierId}");
        using var removeAgain = await client.DeleteAtAsync($"{Tolerances}/{supplierId}");
        using var removeDefault = await client.DeleteAtAsync($"{Tolerances}/{rows["tenant"].Id()}");
        using var after = await client.GetAtAsync(Tolerances);

        var effective = initialBody.GetProperty("meta").GetProperty("effective_tenant_default");
        Assert.Equal(("procurement_settings", 0m, 0m, "warn"), (effective.GetProperty("source").GetString(), effective.GetProperty("over_delivery_tolerance_pct").GetDecimal(), effective.GetProperty("under_delivery_tolerance_pct").GetDecimal(), effective.GetProperty("enforcement_mode").GetString()));
        Assert.Empty(initialBody.GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, tenant.StatusCode);
        Assert.Equal(("tenant", JsonValueKind.Null, 2.5m), (tenantData.GetProperty("scope_type").GetString(), tenantData.GetProperty("scope_id").ValueKind, tenantData.GetProperty("over_delivery_tolerance_pct").GetDecimal()));
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK], new[] { replaced.StatusCode, supplier.StatusCode, item.StatusCode, line.StatusCode });
        Assert.Equal(4, rows.Count);
        Assert.Equal((4m, "block_require_buyer_approval"), (rows["tenant"].GetProperty("over_delivery_tolerance_pct").GetDecimal(), rows["tenant"].GetProperty("enforcement_mode").GetString()));
        Assert.Contains("Receiving supplier", rows["supplier"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.Contains("Lot item", rows["item"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.EndsWith(" #1", rows["purchase_order_line"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, rows["tenant"].GetProperty("scope_label").ValueKind);
        var tenantDefault = listBody.GetProperty("meta").GetProperty("effective_tenant_default");
        Assert.Equal(("tenant", 4m), (tenantDefault.GetProperty("source").GetString(), tenantDefault.GetProperty("over_delivery_tolerance_pct").GetDecimal()));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.UnprocessableEntity), (removeSupplier.StatusCode, removeAgain.StatusCode, removeDefault.StatusCode));
        Assert.Equal("tenant_default_not_removable", await removeDefault.ProblemCodeAsync());
        Assert.Equal(3, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Tolerances_ValidateTheirScopeAndValues()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrTolInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<string[]> KeysAsync(object body)
        {
            using var response = await client.PutAsJsonAsync(Tolerances, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ErrorKeysAsync();
        }

        using var unknownRecord = await client.PutAsJsonAsync(Tolerances, new { scope_type = "supplier", scope_id = Guid.NewGuid(), over_delivery_tolerance_pct = 1m, under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" });

        Assert.Equal(["enforcement_mode", "over_delivery_tolerance_pct", "scope_type", "under_delivery_tolerance_pct"], await KeysAsync(new { }));
        Assert.Equal(["scope_id"], await KeysAsync(new { scope_type = "item", over_delivery_tolerance_pct = 1m, under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" }));
        Assert.Equal(["enforcement_mode", "over_delivery_tolerance_pct", "scope_type", "under_delivery_tolerance_pct"], await KeysAsync(new { scope_type = "galaxy", over_delivery_tolerance_pct = 101m, under_delivery_tolerance_pct = -1m, enforcement_mode = "shout" }));
        Assert.Equal(["over_delivery_tolerance_pct", "scope_id"], await KeysAsync(new { scope_type = "item", scope_id = "no", over_delivery_tolerance_pct = "much", under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownRecord.StatusCode);
        Assert.Equal("scope_invalid", await unknownRecord.ProblemCodeAsync());
    }

    [Fact]
    public async Task QcRules_AreSavedReplacedListedAndRemoved()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrQcRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var item = await client.PutAsJsonAsync(Rules, new { scope_type = "item", scope_id = world.LotItem, is_required = true, notes = "Check the seal" });
        var saved = (await item.ReadJsonAsync()).GetProperty("data");
        using var replaced = await client.PutAsJsonAsync(Rules, new { scope_type = "item", scope_id = world.LotItem, is_required = false });
        using var category = await client.PutAsJsonAsync(Rules, new { scope_type = "item_category", scope_id = world.Category, is_required = true });
        using var supplier = await client.PutAsJsonAsync(Rules, new { scope_type = "supplier", scope_id = world.Supplier, is_required = true, notes = "New supplier" });
        using var list = await client.GetAtAsync(Rules);
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(r => r.GetProperty("scope_type").GetString()!);
        var itemId = rows["item"].Id();
        using var remove = await client.DeleteAtAsync($"{Rules}/{itemId}");
        using var removeAgain = await client.DeleteAtAsync($"{Rules}/{itemId}");
        using var after = await client.GetAtAsync(Rules);
        using var again = await client.PutAsJsonAsync(Rules, new { scope_type = "item", scope_id = world.LotItem, is_required = true });

        Assert.Equal(HttpStatusCode.OK, item.StatusCode);
        Assert.Equal((true, "Check the seal", "item"), (saved.GetProperty("is_required").GetBoolean(), saved.GetProperty("notes").GetString(), saved.GetProperty("scope_type").GetString()));
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(3, rows.Count);
        Assert.Equal((false, JsonValueKind.Null), (rows["item"].GetProperty("is_required").GetBoolean(), rows["item"].GetProperty("notes").ValueKind));
        Assert.Contains("Lot item", rows["item"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.Contains("Goods", rows["item_category"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.Contains("Receiving supplier", rows["supplier"].GetProperty("scope_label").GetString(), StringComparison.Ordinal);
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.NotFound), (remove.StatusCode, removeAgain.StatusCode));
        Assert.Equal("qc_rule_not_found", await removeAgain.ProblemCodeAsync());
        Assert.Equal(2, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    [Fact]
    public async Task QcRules_ValidateTheirScope()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrQcInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PutAsJsonAsync(Rules, new { });
        using var tenantScope = await client.PutAsJsonAsync(Rules, new { scope_type = "tenant", scope_id = Guid.NewGuid(), is_required = true, notes = new string('n', 2001) });
        using var unknown = await client.PutAsJsonAsync(Rules, new { scope_type = "item_category", scope_id = Guid.NewGuid(), is_required = true });
        using var wrongType = await client.PutAsJsonAsync(Rules, new { scope_type = "item", scope_id = world.LotItem, is_required = "yes" });

        Assert.Equal(["is_required", "scope_id", "scope_type"], await empty.ErrorKeysAsync());
        Assert.Equal(["notes", "scope_type"], await tenantScope.ErrorKeysAsync());
        Assert.Equal("scope_invalid", await unknown.ProblemCodeAsync());
        Assert.Equal(["is_required"], await wrongType.ErrorKeysAsync());
    }

    [Fact]
    public async Task Settings_AreReadByAnyoneWithAccessAndWrittenByBuyersOnly()
    {
        var world = await factory.SeedGoodsReceivingWorldAsync("GrSettingsAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(world.AccountantEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var tolerance = new { scope_type = "tenant", over_delivery_tolerance_pct = 1m, under_delivery_tolerance_pct = 1m, enforcement_mode = "warn" };
        var rule = new { scope_type = "item", scope_id = world.LotItem, is_required = true };
        using var savedTolerance = await owner.PutAsJsonAsync(Tolerances, tolerance);
        using var savedRule = await owner.PutAsJsonAsync(Rules, rule);
        var toleranceId = (await (await owner.GetAtAsync(Tolerances)).ReadJsonAsync()).GetProperty("data")[0].Id();
        var ruleId = (await (await owner.GetAtAsync(Rules)).ReadJsonAsync()).GetProperty("data")[0].Id();

        async Task<HttpStatusCode[]> TryAsync(HttpClient client) =>
        [
            (await client.GetAtAsync(Tolerances)).StatusCode,
            (await client.GetAtAsync(Rules)).StatusCode,
            (await client.PutAsJsonAsync(Tolerances, tolerance)).StatusCode,
            (await client.PutAsJsonAsync(Rules, rule)).StatusCode,
            (await client.DeleteAtAsync($"{Tolerances}/{Guid.NewGuid()}")).StatusCode,
            (await client.DeleteAtAsync($"{Rules}/{Guid.NewGuid()}")).StatusCode,
        ];

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (savedTolerance.StatusCode, savedRule.StatusCode));
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], await TryAsync(accountant));
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], await TryAsync(reader));
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], await TryAsync(denied));
        Assert.Equal([HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized], await TryAsync(anonymous));
        using var accountantRemove = await accountant.DeleteAtAsync($"{Tolerances}/{toleranceId}");
        using var accountantRemoveRule = await accountant.DeleteAtAsync($"{Rules}/{ruleId}");
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (accountantRemove.StatusCode, accountantRemoveRule.StatusCode));
    }
}
