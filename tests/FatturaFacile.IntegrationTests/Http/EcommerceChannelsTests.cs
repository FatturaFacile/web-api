// <copyright file="EcommerceChannelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The e-commerce channel endpoints: CRUD, grid, secrets, access, tenant isolation, connection test and synchronisation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class EcommerceChannelsTests(EcommerceFactory factory) : IClassFixture<EcommerceFactory>
{
    private const string Root = "/api/v1/ecommerce/channels";

    [Fact]
    public async Task Create_ReturnsTheSecretOnceAndNeverTheCredentials()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomCreate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, WooChannel("Main shop"));
        var data = await DataAsync(created);
        using var shown = await client.GetAtAsync($"{Root}/{data.Id()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.True(WebhookSecretLength(data) >= 16);
        Assert.Contains($"/api/v1/webhooks/ecommerce/{data.Id()}", data.GetProperty("webhook_url").GetString(), StringComparison.Ordinal);
        Assert.Equal("woocommerce", data.GetProperty("driver").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Contains("consumer_key", data.GetProperty("credential_keys").EnumerateArray().Select(k => k.GetString()), StringComparer.Ordinal);
        var body = await shown.Content.ReadAsStringAsync();
        Assert.DoesNotContain("ck_secret_value", body, StringComparison.Ordinal);
        Assert.DoesNotContain("webhook_secret", body, StringComparison.Ordinal);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<EcommerceChannel>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.TenantId == world.Tenant));
        Assert.DoesNotContain("ck_secret_value", stored.ProtectedCredentials, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var driver = await client.PostAsJsonAsync(Root, new { name = "X", driver = "magento", credentials = new { } });
        using var missing = await client.PostAsJsonAsync(Root, new { name = "X", driver = "woocommerce", credentials = new { consumer_key = "k" } });
        using var url = await client.PostAsJsonAsync(Root, new { name = "X", driver = "woocommerce", api_url = "http://insecure.test", credentials = new { consumer_key = "k", consumer_secret = "s" } });
        using var types = await client.PostAsJsonAsync(Root, new { name = 5, driver = "woocommerce", is_active = "maybe", credentials = "x", settings = 3 });
        using var settings = await client.PostAsJsonAsync(
            Root,
            new { name = "X", driver = "woocommerce", api_url = "https://shop.test", credentials = new { consumer_key = "k", consumer_secret = "s" }, webhook_secret = "short", settings = new { api_version = "x", currency = "EU", language_id = 0, order_status_map = new { paid = "bogus" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("name") && errors.HasError("driver") && errors.HasError("credentials"));
        Assert.True((await driver.ReadJsonAsync()).HasError("driver"));
        var incomplete = await missing.ReadJsonAsync();
        Assert.True(incomplete.HasError("credentials.consumer_secret") && incomplete.HasError("api_url"));
        Assert.True((await url.ReadJsonAsync()).HasError("api_url"));
        var typed = await types.ReadJsonAsync();
        Assert.True(typed.HasError("name") && typed.HasError("is_active") && typed.HasError("credentials") && typed.HasError("settings"));
        var rules = await settings.ReadJsonAsync();
        Assert.True(rules.HasError("webhook_secret") && rules.HasError("settings.api_version") && rules.HasError("settings.currency"));
        Assert.True(rules.HasError("settings.language_id") && rules.HasError("settings.order_status_map.paid"));
    }

    [Fact]
    public async Task Create_RefusesADuplicateName()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomDuplicate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Root, WooChannel("Twin"));
        using var second = await client.PostAsJsonAsync(Root, WooChannel("Twin"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.True((await second.ReadJsonAsync()).HasError("name"));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_AddsOneChannel()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ecom-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Root, WooChannel("Once"), key);
        using var replay = await client.PostIdempotentAsync(Root, WooChannel("Once"), key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal((await DataAsync(first)).Id(), (await DataAsync(replay)).Id());
        Assert.Equal(1, (await DataAsync(list)).GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsSent_WithPutAndPatch()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Before");

        using var put = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "After", is_active = false, settings = new { currency = "CHF" } });
        using var patch = await client.PatchAsJsonAsync($"{Root}/{id}", new { sync_stock_enabled = false, credentials = new { consumer_key = "rotated" } });
        using var read = await client.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var afterPut = await DataAsync(put);
        Assert.Equal("After", afterPut.GetProperty("name").GetString());
        Assert.False(afterPut.GetProperty("is_active").GetBoolean());
        Assert.Equal("CHF", afterPut.GetProperty("settings").GetProperty("currency").GetString());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        var shown = await DataAsync(read);
        Assert.Equal("After", shown.GetProperty("name").GetString());
        Assert.False(shown.GetProperty("sync_stock_enabled").GetBoolean());
        Assert.Contains("consumer_secret", shown.GetProperty("credential_keys").EnumerateArray().Select(k => k.GetString()), StringComparer.Ordinal);
    }

    [Fact]
    public async Task Update_ValidatesAndFindsTheChannel()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomUpdateErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Existing");
        _ = await CreateAsync(client, "Taken");

        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "Nope" });
        using var invalid = await client.PutAsJsonAsync($"{Root}/{id}", new { name = string.Empty, driver = "x" });
        using var taken = await client.PutAsJsonAsync($"{Root}/{id}", new { name = "Taken" });
        using var broken = await client.PutAsJsonAsync($"{Root}/{id}", new { driver = "shopify", credentials = new { } });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, broken.StatusCode);
    }

    [Fact]
    public async Task Index_PagesFiltersAndSortsTheGrid()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomGrid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var name in new[] { "Gamma", "Alpha", "Beta" })
        {
            _ = await CreateAsync(client, name);
        }

        using var page = await client.GetAtAsync(Root + "?per_page=2&page=2&sort_by=name&sort_dir=asc");
        using var filtered = await client.GetAtAsync(Root + "?filter_like[name]=alp");
        using var values = await client.GetAtAsync(Root + "?grid_values=driver");

        var json = await page.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Equal(["Gamma"], json.Strings("name"));
        Assert.Equal(3, json.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["Alpha"], (await filtered.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesTheChannel()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Doomed");

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Access_IsGuardedByModuleTenantAndAuthentication()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomAccess");
        var other = await factory.SeedInvoicingWorldAsync("EcomAccessOther");
        var (_, blockedEmail) = await factory.AddMemberAsync(world.Tenant, "EcomBlocked", TenantRoles.Member, "deny:integrations");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var blocked = await factory.CreateBearerClientAsync(blockedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(owner, "Private");

        var forbidden = new[]
        {
            await reader.PostAsJsonAsync(Root, WooChannel("Nope")),
            await reader.PutAsJsonAsync($"{Root}/{id}", new { name = "Nope" }),
            await reader.DeleteAtAsync($"{Root}/{id}"),
            await reader.PostAsync(new Uri($"{Root}/{id}/sync", UriKind.Relative), null),
            await reader.PostAsync(new Uri($"{Root}/{id}/test-connection", UriKind.Relative), null),
            await blocked.GetAtAsync(Root),
            await blocked.GetAtAsync($"{Root}/{id}"),
        };
        var hidden = new[]
        {
            await stranger.GetAtAsync($"{Root}/{id}"),
            await stranger.PutAsJsonAsync($"{Root}/{id}", new { name = "Hijack" }),
            await stranger.DeleteAtAsync($"{Root}/{id}"),
            await stranger.PostAsync(new Uri($"{Root}/{id}/sync", UriKind.Relative), null),
            await stranger.PostAsync(new Uri($"{Root}/{id}/test-connection", UriKind.Relative), null),
        };
        using var list = await stranger.GetAtAsync(Root);
        using var unauthenticated = await anonymous.GetAtAsync(Root);

        Assert.All(forbidden, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(hidden, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(0, (await DataAsync(list)).GetArrayLength());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        foreach (var response in forbidden.Concat(hidden))
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task TestConnection_ReportsWhetherTheShopAnswers()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomConnection");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Probe");

        factory.Shop.Connected = true;
        using var ok = await client.PostAsync(new Uri($"{Root}/{id}/test-connection", UriKind.Relative), null);
        factory.Shop.Connected = false;
        using var refused = await client.PostAsync(new Uri($"{Root}/{id}/test-connection", UriKind.Relative), null);
        factory.Shop.Connected = true;

        Assert.True((await DataAsync(ok)).GetProperty("connected").GetBoolean());
        Assert.Equal("woocommerce", (await DataAsync(ok)).GetProperty("driver").GetString());
        Assert.Equal(HttpStatusCode.OK, refused.StatusCode);
        Assert.False((await DataAsync(refused)).GetProperty("connected").GetBoolean());
    }

    [Fact]
    public async Task Sync_ImportsTheOrdersOnce_AndReportsTheDisabledParts()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomSync");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Syncing");
        factory.Shop.Orders.Clear();
        factory.Shop.Orders.Add(ScriptedShop.Order("1001"));

        using var first = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { filters = new[] { "orders" } });
        using var second = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { filters = new[] { "orders", "stock" } });
        using var none = await client.PostAsync(new Uri($"{Root}/{id}/sync", UriKind.Relative), null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var firstRun = (await DataAsync(first)).GetProperty("orders");
        Assert.Equal(1, firstRun.GetProperty("imported").GetInt32());
        var secondRun = await DataAsync(second);
        Assert.Equal(0, secondRun.GetProperty("orders").GetProperty("imported").GetInt32());
        Assert.Equal("queued", secondRun.GetProperty("stock").GetString());
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        factory.Shop.Orders.Clear();
    }

    [Fact]
    public async Task Sync_ValidatesTheFilters_AndRefusesInactiveChannels()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomSyncErrors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Quiet");

        using var unknown = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { filters = new[] { "warp" } });
        using var types = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { filters = "orders" });
        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/sync", new { });
        _ = await client.PutAsJsonAsync($"{Root}/{id}", new { is_active = false });
        using var inactive = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
    }

    [Fact]
    public async Task Sync_AnswersABadGateway_WhenTheShopFails()
    {
        var world = await factory.SeedInvoicingWorldAsync("EcomSyncFailing");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Broken");

        factory.Shop.Failing = true;
        using var response = await client.PostAsJsonAsync($"{Root}/{id}/sync", new { filters = new[] { "orders" } });
        factory.Shop.Failing = false;

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    internal static object WooChannel(string name) => new
    {
        name,
        driver = "woocommerce",
        api_url = "https://shop.example.com",
        credentials = new { consumer_key = "ck_key", consumer_secret = "ck_secret_value" },
    };

    internal static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");

    private static int WebhookSecretLength(JsonElement data) => data.GetProperty("webhook_secret").GetString()!.Length;

    private static async Task<string> CreateAsync(HttpClient client, string name)
    {
        using var response = await client.PostAsJsonAsync(Root, WooChannel(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await DataAsync(response)).Id();
    }
}
