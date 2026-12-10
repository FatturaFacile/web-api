// <copyright file="DashboardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The dashboard builder endpoints: widget catalogue, data, personal layout and isolation between users and tenants.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class DashboardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/dashboard";

    [Fact]
    public async Task AvailableWidgets_ListsTheCatalogueWithItsOptions()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashCatalogue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/available-widgets");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ids = (await response.ReadJsonAsync()).Strings("id");
        Assert.Equal(
            ["cash_flow_trend", "ecommerce_sync_status", "low_stock_alert", "overdue_invoices", "revenue_kpi", "top_selling_products"],
            ids.Order(StringComparer.Ordinal));
        using var again = await client.GetAtAsync(Root + "/available-widgets");
        var revenue = (await again.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(w => string.Equals(w.GetProperty("id").GetString(), "revenue_kpi", StringComparison.Ordinal));
        Assert.True(revenue.GetProperty("configurable_options").TryGetProperty("period", out _));
        Assert.False(string.IsNullOrEmpty(revenue.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task Layout_IsTheDefaultUntilSaved_ThenPersonalAndResettable()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashLayout");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var initial = await client.GetAtAsync(Root + "/layout");
        using var saved = await client.PutAsJsonAsync(
            Root + "/layout",
            new
            {
                name = "My board",
                widgets_layout = new object[]
                {
                    new { widget_id = "revenue_kpi", x = 0, y = 0, w = 6, h = 3, settings = new { period = "current_year" } },
                    new { widget_id = "overdue_invoices", x = 6, y = 0, w = 6, h = 3 },
                },
            });
        using var read = await client.GetAtAsync(Root + "/layout");
        using var reset = await client.PostAsync(new Uri(Root + "/layout/reset", UriKind.Relative), null);
        using var afterReset = await client.GetAtAsync(Root + "/layout");

        var first = await DataAsync(initial);
        Assert.True(first.GetProperty("is_default").GetBoolean());
        Assert.False(first.GetProperty("is_customized").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var stored = await DataAsync(read);
        Assert.Equal("My board", stored.GetProperty("name").GetString());
        Assert.True(stored.GetProperty("is_customized").GetBoolean());
        var widgets = stored.GetProperty("widgets_layout");
        Assert.Equal(2, widgets.GetArrayLength());
        Assert.Equal("current_year", widgets[0].GetProperty("settings").GetProperty("period").GetString());
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        Assert.False((await DataAsync(afterReset)).GetProperty("is_customized").GetBoolean());
    }

    [Fact]
    public async Task Layout_IsPerUser_AndPerTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashIsolation");
        var other = await factory.SeedInvoicingWorldAsync("DashIsolationOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var colleague = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var saved = await owner.PutAsJsonAsync(
            Root + "/layout",
            new { name = "Private", widgets_layout = new[] { new { widget_id = "revenue_kpi", x = 0, y = 0, w = 4, h = 3 } } });
        using var colleagueRead = await colleague.GetAtAsync(Root + "/layout");
        using var strangerRead = await stranger.GetAtAsync(Root + "/layout");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.False((await DataAsync(colleagueRead)).GetProperty("is_customized").GetBoolean());
        Assert.False((await DataAsync(strangerRead)).GetProperty("is_customized").GetBoolean());
    }

    [Fact]
    public async Task Layout_ValidatesEveryPlacement()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PutAsJsonAsync(Root + "/layout", new { });
        using var unknown = await client.PutAsJsonAsync(Root + "/layout", new { widgets_layout = new[] { new { widget_id = "nope", x = 0, y = 0, w = 4, h = 3 } } });
        using var overflow = await client.PutAsJsonAsync(Root + "/layout", new { widgets_layout = new[] { new { widget_id = "revenue_kpi", x = 10, y = 0, w = 6, h = 3 } } });
        using var duplicate = await client.PutAsJsonAsync(
            Root + "/layout",
            new { widgets_layout = new[] { new { widget_id = "revenue_kpi", x = 0, y = 0, w = 4, h = 3 }, new { widget_id = "revenue_kpi", x = 4, y = 0, w = 4, h = 3 } } });
        using var option = await client.PutAsJsonAsync(
            Root + "/layout",
            new { widgets_layout = new[] { new { widget_id = "revenue_kpi", x = 0, y = 0, w = 4, h = 3, settings = new { period = "century", colour = "red" } } } });
        using var types = await client.PutAsJsonAsync(
            Root + "/layout",
            new { name = 5, widgets_layout = new object[] { new { widget_id = 1, x = "left", y = 0, w = 4, h = 3 }, "text" } });
        using var notArray = await client.PutAsJsonAsync(Root + "/layout", new { widgets_layout = "all" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("widgets_layout"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("widgets_layout.0.widget_id"));
        Assert.True((await overflow.ReadJsonAsync()).HasError("widgets_layout.0.w"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("widgets_layout.1.widget_id"));
        var options = await option.ReadJsonAsync();
        Assert.True(options.HasError("widgets_layout.0.settings.period") && options.HasError("widgets_layout.0.settings.colour"));
        var typed = await types.ReadJsonAsync();
        Assert.True(typed.HasError("name") && typed.HasError("widgets_layout.0.widget_id") && typed.HasError("widgets_layout.0.x"));
        Assert.True((await notArray.ReadJsonAsync()).HasError("widgets_layout"));
    }

    [Fact]
    public async Task Data_ComputesTheRequestedWidgets_OrTheOnesOfTheLayout()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashData");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var all = await client.GetAtAsync(Root + "/data");
        using var some = await client.GetAtAsync(Root + "/data?widgets=revenue_kpi,overdue_invoices");
        using var unknown = await client.GetAtAsync(Root + "/data?widgets=nope");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        var everything = (await DataAsync(all)).GetProperty("widgets");
        Assert.Equal(6, everything.GetArrayLength());
        Assert.All(everything.EnumerateArray(), w => Assert.True(w.TryGetProperty("data", out _) || w.TryGetProperty("error", out _)));
        Assert.Equal(["revenue_kpi", "overdue_invoices"], (await DataAsync(some)).GetProperty("widgets").EnumerateArray().Select(w => w.GetProperty("id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("widgets"));
    }

    [Fact]
    public async Task Endpoints_RequireAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var responses = new[]
        {
            await anonymous.GetAtAsync(Root + "/available-widgets"),
            await anonymous.GetAtAsync(Root + "/data"),
            await anonymous.GetAtAsync(Root + "/layout"),
            await anonymous.PutAsJsonAsync(Root + "/layout", new { }),
            await anonymous.PostAsync(new Uri(Root + "/layout/reset", UriKind.Relative), null),
        };

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Save_WithAnIdempotencyKey_IsAppliedOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("DashIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "dash-" + Guid.NewGuid().ToString("N");
        var body = new { name = "Once", widgets_layout = new[] { new { widget_id = "revenue_kpi", x = 0, y = 0, w = 4, h = 3 } } };

        using var first = await Send(client, body, key);
        using var replay = await Send(client, body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal((await DataAsync(first)).GetProperty("id").GetString(), (await DataAsync(replay)).GetProperty("id").GetString());
    }

    private static Task<HttpResponseMessage> Send(HttpClient client, object body, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, new Uri(Root + "/layout", UriKind.Relative)) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");
}
