// <copyright file="KpiDashboardsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Cockpits, drill-down, layouts and alerts, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class KpiDashboardsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/kpi-dashboards";
    private const string Quarter = "from=2026-01-01&to=2026-03-31";

    /// <summary>Every role cockpit computes its indicators from the documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cockpit_ComputesEveryRole()
    {
        var world = await factory.SeedCatalogWorldAsync("KpiCockpit");
        _ = await factory.SeedKpiFiguresAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var ceo = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?{Quarter}&comparison=budget&include_intercompany_eliminations=1"));
        var cfo = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?role=cfo&{Quarter}&currency=EUR"));
        var sales = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?role=sales&{Quarter}"));
        var operations = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?role=operations&{Quarter}&comparison=mom"));
        var hr = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?role=hr&{Quarter}&comparison=ytd"));
        var again = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?dashboard_id={ceo.GetProperty("dashboard").Id()}"));

        Assert.Equal(1000m, Value(ceo, "revenue_ytd_vs_budget"));
        Assert.Equal(500m, Value(ceo, "ebitda"));
        Assert.Equal(1m, Value(ceo, "headcount_fte"));
        Assert.Equal(120m, Value(ceo, "order_backlog"));
        Assert.Equal(6, cfo.GetProperty("widgets").GetArrayLength());
        Assert.False(cfo.GetProperty("fx").GetProperty("average").GetProperty("available").GetBoolean());
        Assert.Equal(500m, Value(sales, "weighted_pipeline"));
        Assert.Equal(50m, Value(sales, "win_rate"));
        Assert.Equal(10m, Value(operations, "scrap_rate"));
        Assert.Equal(5, hr.GetProperty("widgets").GetArrayLength());
        Assert.Equal(2m, Value(hr, "overtime_trend"));
        Assert.Equal(70m, Value(hr, "billable_utilization"));
        Assert.Equal(ceo.GetProperty("dashboard").Id(), again.GetProperty("dashboard").Id());
    }

    /// <summary>Every indicator drills down to its documents and exports them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DrillDown_EveryKpi()
    {
        var world = await factory.SeedCatalogWorldAsync("KpiDrill");
        var customer = await factory.SeedKpiFiguresAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var catalog = await DataAsync(await client.GetAtAsync($"{Root}/catalog"));

        foreach (var entry in catalog.EnumerateArray())
        {
            var code = entry.GetProperty("kpi_code").GetString();
            var page = await DataAsync(await client.GetAtAsync($"{Root}/drill-down/{code}?{Quarter}"));
            Assert.Equal(code, page.GetProperty("kpi_code").GetString());
            Assert.True(page.GetProperty("pagination").GetProperty("total").GetInt32() > 0, code);
        }

        var aging = await DataAsync(await client.GetAtAsync($"{Root}/drill-down/ar_ap_aging?{Quarter}&bucket=61_90&contact_id={customer}&page=1&per_page=1"));
        var payable = await DataAsync(await client.GetAtAsync($"{Root}/drill-down/ar_ap_aging?{Quarter}&side=payable"));
        var won = await DataAsync(await client.GetAtAsync($"{Root}/drill-down/win_rate?{Quarter}&outcome=won"));
        var month = await DataAsync(await client.GetAtAsync($"{Root}/drill-down/ebitda?{Quarter}&period=2026-02"));
        using var export = await client.GetAtAsync($"{Root}/drill-down/overtime_trend?{Quarter}&export=csv&team_id={Guid.NewGuid()}");
        using var unknown = await client.GetAtAsync($"{Root}/drill-down/nothing");
        using var invalid = await client.GetAtAsync($"{Root}/drill-down/dso?period=2026-13&bucket=x&side=y&outcome=z&per_page=500&export=pdf");

        Assert.Equal(1, aging.GetProperty("rows").GetArrayLength());
        Assert.Equal(1, payable.GetProperty("rows").GetArrayLength());
        Assert.Equal(1, won.GetProperty("rows").GetArrayLength());
        Assert.Equal(0, month.GetProperty("rows").GetArrayLength());
        Assert.Equal("text/csv", export.Content.Headers.ContentType?.MediaType);
        Assert.Equal("kpi_unknown", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>Roles limit the cockpits and the alert administration.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Access_IsLimitedByRole()
    {
        var world = await factory.SeedCatalogWorldAsync("KpiAccess");
        using var accountant = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var ceo = await accountant.GetAtAsync($"{Root}/cockpit");
        using var cfo = await accountant.GetAtAsync($"{Root}/cockpit?role=cfo");
        using var drill = await accountant.GetAtAsync($"{Root}/drill-down/ebitda");
        using var write = await accountant.PostJsonAsync($"{Root}/cubes/refresh", new { });
        using var custom = await accountant.GetAtAsync($"{Root}/cockpit?role=custom");
        using var invalid = await accountant.GetAtAsync($"{Root}/cockpit?role=boss&preset=custom&dashboard_id=x");
        using var missing = await accountant.GetAtAsync($"{Root}/cockpit?dashboard_id={Guid.NewGuid()}");

        Assert.Equal("kpi_access_denied", await CodeAsync(ceo, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.OK, cfo.StatusCode);
        Assert.Equal("kpi_access_denied", await CodeAsync(drill, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal("kpi_custom_dashboard_missing", await CodeAsync(custom, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("kpi_dashboard_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
    }

    /// <summary>A layout is copied from the preconfigured cockpit, then updated with a version check.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Layout_CopiesUpdatesAndRefuses()
    {
        var world = await factory.SeedCatalogWorldAsync("KpiLayout");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var system = (await DataAsync(await client.GetAtAsync($"{Root}/cockpit"))).GetProperty("dashboard").Id();
        static object Widget(string code, int x, int w) => new { kpi_code = code, x, y = 0, w, h = 3, threshold_rules = new { warning = 1 } };
        static object Body(string id, int? version, params object[] widgets) =>
            new { dashboard_id = id, custom_title = "Mine", refresh_interval_seconds = 60, expected_version = version, widgets };

        var copy = await DataAsync(await client.PostJsonAsync($"{Root}/layout", Body(system, null, Widget("ebitda", 0, 6))));
        var id = copy.Id();
        var updated = await DataAsync(await client.PostJsonAsync($"{Root}/layout", Body(id, 1, Widget("dso", 0, 12))));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/cockpit"));
        using var stale = await client.PostJsonAsync($"{Root}/layout", Body(id, 1, Widget("dso", 0, 4)));
        using var twice = await client.PostJsonAsync($"{Root}/layout", Body(id, 2, Widget("dso", 0, 4), Widget("dso", 4, 4)));
        using var wide = await client.PostJsonAsync($"{Root}/layout", Body(id, 2, Widget("dso", 8, 6)));
        using var invalid = await client.PostJsonAsync($"{Root}/layout", new { widgets = new[] { new { kpi_code = "x", x = "a" } } });
        using var unknown = await client.PostJsonAsync($"{Root}/layout", Body(Guid.NewGuid().ToString(), null, Widget("dso", 0, 4)));

        Assert.NotEqual(system, id);
        Assert.False(copy.GetProperty("is_system_default").GetBoolean());
        Assert.Equal(2, updated.GetProperty("version").GetInt32());
        Assert.Equal("dso", updated.GetProperty("widgets")[0].GetProperty("kpi_code").GetString());
        Assert.Equal(id, shown.GetProperty("dashboard").Id());
        Assert.Equal(1, shown.GetProperty("widgets").GetArrayLength());
        Assert.Equal("kpi_layout_changed", await CodeAsync(stale, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("kpi_widget_duplicated", await CodeAsync(twice, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("kpi_widget_grid_bounds", await CodeAsync(wide, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("kpi_dashboard_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
    }

    /// <summary>A rule raises one alert within its cooldown, which is then acknowledged.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Alerts_RaiseOnceAndAcknowledge()
    {
        var world = await factory.SeedCatalogWorldAsync("KpiAlerts");
        _ = await factory.SeedKpiFiguresAsync(world);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = await DataAsync(await client.PostJsonAsync(
            $"{Root}/alerts",
            new { kpi_code = "ebitda", @operator = "<", warning_value = 10000, critical_value = 1000, channels = new[] { "in_app", "push" } }));
        var changed = await DataAsync(await client.PostJsonAsync($"{Root}/alerts", new { rule_id = rule.Id(), kpi_code = "ebitda", @operator = "<", critical_value = 2000 }));
        using var order = await client.PostJsonAsync($"{Root}/alerts", new { kpi_code = "ebitda", @operator = "<", warning_value = 1, critical_value = 2 });
        using var invalid = await client.PostJsonAsync($"{Root}/alerts", new { kpi_code = "x", @operator = "=", channels = Array.Empty<string>(), cooldown_minutes = 0 });
        using var unknownRule = await client.PostJsonAsync($"{Root}/alerts", new { rule_id = Guid.NewGuid(), kpi_code = "dso", @operator = ">", warning_value = 1 });

        var first = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?{Quarter}"));
        var second = await DataAsync(await client.GetAtAsync($"{Root}/cockpit?{Quarter}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/alerts"));
        var alert = listed.GetProperty("alerts")[0].Id();
        var acknowledged = await DataAsync(await client.PostJsonAsync($"{Root}/alerts/{alert}/acknowledge", new { }));
        using var gone = await client.PostJsonAsync($"{Root}/alerts/{Guid.NewGuid()}/acknowledge", new { });
        var refreshed = await DataAsync(await client.PostJsonAsync($"{Root}/cubes/refresh", new { }));
        var debounced = await DataAsync(await client.PostJsonAsync($"{Root}/cubes/refresh", new { }));

        Assert.Equal("2000.0000", changed.GetProperty("critical_value").GetString());
        Assert.Equal(1, Widget(first, "ebitda").GetProperty("alerts").GetArrayLength());
        Assert.Equal(0, Widget(second, "ebitda").GetProperty("alerts").GetArrayLength());
        Assert.Equal(1, listed.GetProperty("rules").GetArrayLength());
        Assert.Equal("fatturafacile://kpi/ceo/ebitda?drill=1", listed.GetProperty("alerts")[0].GetProperty("deep_link").GetString());
        Assert.Equal("acknowledged", acknowledged.GetProperty("status").GetString());
        Assert.Equal("kpi_alert_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
        Assert.Equal("kpi_threshold_order", await CodeAsync(order, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("kpi_rule_not_found", await CodeAsync(unknownRule, HttpStatusCode.NotFound));
        Assert.True(refreshed.GetProperty("refreshed").GetBoolean());
        Assert.True(debounced.GetProperty("debounced").GetBoolean());
    }

    private static JsonElement Widget(JsonElement cockpit, string code) =>
        cockpit.GetProperty("widgets").EnumerateArray().Single(w => string.Equals(w.GetProperty("kpi_code").GetString(), code, StringComparison.Ordinal));

    private static decimal Value(JsonElement cockpit, string code) => Widget(cockpit, code).GetProperty("value").AsDecimal();

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, json.ToString());
        return json.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
