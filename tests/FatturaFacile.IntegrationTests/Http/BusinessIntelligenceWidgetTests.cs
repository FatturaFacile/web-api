// <copyright file="BusinessIntelligenceWidgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Adding and changing widgets and reading their figures, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BusinessIntelligenceWidgetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/business-intelligence";

    private const string March = "period[from]=2026-03-01&period[to]=2026-03-31";

    /// <summary>Widgets take the free slots of the grid and their source is checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Widgets_AreAddedAndChanged()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiWidgets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var board = await CreateAsync(client, "dashboards", new { name = "Board" });
        var widgets = $"{Root}/dashboards/{board}/widgets";
        var spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } };
        var query = await CreateAsync(client, "saved-queries", new { name = "Q", dataset = "sales", spec });
        object Own(object layout) => new { title = "Own", widget_type = "table", dataset = "sales", spec, config = new { drill_path = new[] { "customer", "currency" } }, layout };

        var first = await DataAsync(await client.PostJsonAsync(widgets, Own(new { w = 6, h = 4 })));
        var second = await DataAsync(await client.PostJsonAsync(widgets, new { title = "Saved", widget_type = "bar", saved_query_id = query, dataset = (string?)null, spec = (object?)null }));
        using var both = await client.PostJsonAsync(widgets, new { title = "X", widget_type = "table", saved_query_id = query, dataset = "sales", spec });
        using var none = await client.PostJsonAsync(widgets, new { title = "X", widget_type = "table" });
        using var unknownQuery = await client.PostJsonAsync(widgets, new { title = "X", widget_type = "table", saved_query_id = Guid.NewGuid() });
        using var overlap = await client.PostJsonAsync(widgets, Own(new { x = 0, y = 0 }));
        using var outside = await client.PostJsonAsync(widgets, Own(new { x = 8, y = 20 }));
        using var badDrill = await client.PostJsonAsync(widgets, new { title = "X", widget_type = "table", dataset = "sales", spec, config = new { drill_path = new[] { "date" } } });
        using var badType = await client.PostJsonAsync(widgets, new { title = 1, widget_type = "gauge", layout = new { w = "a" } });
        using var forbidden = await reader.PostJsonAsync(widgets, Own(new { }));
        using var noBoard = await client.PostJsonAsync($"{Root}/dashboards/{Guid.NewGuid()}/widgets", Own(new { }));
        var address = $"{Root}/widgets/{first.GetProperty("id").GetString()}";
        var renamed = await DataAsync(await client.PutJsonAsync(address, new { title = "Renamed" }));
        var switched = await DataAsync(await client.PutJsonAsync(address, new { saved_query_id = query, dataset = (string?)null, spec = (object?)null, config = new { drill_path = Array.Empty<string>() } }));
        using var moveOnto = await client.PutJsonAsync(address, new { layout = new { x = 6 } });
        using var missing = await client.PutJsonAsync($"{Root}/widgets/{Guid.NewGuid()}", new { title = "X" });

        Assert.Equal(0, first.GetProperty("layout").GetProperty("x").GetInt32());
        Assert.Equal(6, second.GetProperty("layout").GetProperty("x").GetInt32());
        Assert.Equal("bi_widget_source_conflict", await CodeAsync(both, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_widget_source_required", await CodeAsync(none, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownQuery.StatusCode);
        Assert.Equal("bi_widget_overlap", await CodeAsync(overlap, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_widget_grid_bounds", await CodeAsync(outside, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_drill_invalid", await CodeAsync(badDrill, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("bi_dashboard_not_found", await CodeAsync(noBoard, HttpStatusCode.NotFound));
        Assert.Equal("Renamed", renamed.GetProperty("title").GetString());
        Assert.Equal("sales", renamed.GetProperty("dataset").GetString());
        Assert.Equal(query, switched.GetProperty("saved_query_id").GetString());
        Assert.Equal(JsonValueKind.Null, switched.GetProperty("spec").ValueKind);
        Assert.Equal("bi_widget_overlap", await CodeAsync(moveOnto, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_widget_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
    }

    /// <summary>Figures follow the viewer's period, filters and drill-down; a broken widget does not break the dashboard.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Data_FollowsTheViewerAndTheRights()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiData");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accountantEmail = await factory.AddAccountantWithoutInvoicingAsync(world);
        using var accountant = await factory.CreateBearerClientAsync(accountantEmail);
        var board = await CreateAsync(client, "dashboards", new { name = "Board", visibility = "company" });
        var widget = await CreateAsync(client, $"dashboards/{board}/widgets", new
        {
            title = "Sales",
            widget_type = "table",
            dataset = "sales",
            spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } },
            config = new { drill_path = new[] { "customer", "currency" } },
        });
        var data = $"{Root}/widgets/{widget}/data";

        var top = await DataAsync(await client.GetAtAsync($"{data}?{March}"));
        var member = Uri.EscapeDataString(top.GetProperty("result").GetProperty("rows")[0].GetProperty("customer").GetString()!);
        var drilled = await DataAsync(await client.GetAtAsync($"{data}?{March}&drill[0][dimension]=customer&drill[0][value]={member}"));
        var filtered = await DataAsync(await client.GetAtAsync($"{data}?filters[0][field]=currency&filters[0][operator]=in&filters[0][value]=CHF,USD"));
        var all = await DataAsync(await client.GetAtAsync($"{Root}/dashboards/{board}/data?{March}"));
        var denied = await DataAsync(await accountant.GetAtAsync($"{Root}/dashboards/{board}/data"));
        using var deniedOne = await accountant.GetAtAsync(data);
        using var wrongStep = await client.GetAtAsync($"{data}?drill[0][dimension]=currency");
        using var badPeriod = await client.GetAtAsync($"{data}?period[preset]=never");
        using var missing = await client.GetAtAsync($"{Root}/widgets/{Guid.NewGuid()}/data");
        using var noBoard = await client.GetAtAsync($"{Root}/dashboards/{Guid.NewGuid()}/data");

        Assert.Equal("ok", top.GetProperty("status").GetString());
        Assert.Equal("1000.00", top.GetProperty("result").GetProperty("rows")[0].GetProperty("net_amount").GetString());
        Assert.Equal("currency", top.GetProperty("drill").GetProperty("next_dimension").GetString());
        Assert.Equal("EUR", drilled.GetProperty("result").GetProperty("rows")[0].GetProperty("currency").GetString());
        Assert.Equal(JsonValueKind.Null, drilled.GetProperty("drill").GetProperty("next_dimension").ValueKind);
        Assert.Equal(0, filtered.GetProperty("result").GetProperty("rows").GetArrayLength());
        Assert.Equal(widget, all[0].GetProperty("widget_id").GetString());
        Assert.Equal("error", denied[0].GetProperty("status").GetString());
        Assert.Equal("analytics_dataset_forbidden", await CodeAsync(deniedOne, HttpStatusCode.Forbidden));
        Assert.Equal("bi_drill_invalid", await CodeAsync(wrongStep, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal("bi_widget_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
        Assert.Equal("bi_dashboard_not_found", await CodeAsync(noBoard, HttpStatusCode.NotFound));
    }

    private static async Task<string> CreateAsync(HttpClient client, string route, object body)
    {
        var data = await DataAsync(await client.PostJsonAsync($"{Root}/{route}", body));
        return data.GetProperty("id").GetString()!;
    }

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
