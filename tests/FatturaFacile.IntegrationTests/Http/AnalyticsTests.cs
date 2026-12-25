// <copyright file="AnalyticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Analytics;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Due calendar, revenue, KPIs, snapshots and saved reports, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AnalyticsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytics";

    private const string Period = "from=2026-03-01&to=2026-03-31";

    /// <summary>The due calendar, the revenue comparison and the breakdowns read the posted documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Insights_ReadTheDocuments()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaInsights");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var calendar = await DataAsync(await client.GetAtAsync($"{Root}/due-calendar?{Period}"));
        var incoming = await DataAsync(await client.GetAtAsync($"{Root}/due-calendar?{Period}&direction=in&overdue_only=1"));
        var revenue = await DataAsync(await client.GetAtAsync($"{Root}/revenue-comparison?year=2026"));
        var types = await DataAsync(await client.GetAtAsync($"{Root}/breakdown/customer-type?year=2026"));
        var products = await DataAsync(await client.GetAtAsync($"{Root}/breakdown/product?year=2026"));
        var suppliers = await DataAsync(await client.GetAtAsync($"{Root}/breakdown/purchases?year=2026"));
        using var unknown = await client.GetAtAsync($"{Root}/breakdown/region");
        using var tooLong = await client.GetAtAsync($"{Root}/due-calendar?from=2025-01-01&to=2026-03-31");
        using var badYear = await client.GetAtAsync($"{Root}/revenue-comparison?year=1900");
        using var badDirection = await client.GetAtAsync($"{Root}/due-calendar?direction=inflow");

        Assert.Equal(2, calendar.GetProperty("entries").GetArrayLength());
        Assert.Equal("1220.00", calendar.GetProperty("totals").GetProperty("to_collect").GetString());
        Assert.Equal("488.00", calendar.GetProperty("totals").GetProperty("to_pay").GetString());
        Assert.Equal(1, incoming.GetProperty("entries").GetArrayLength());
        Assert.Equal("1000.00", revenue.GetProperty("months")[2].GetProperty("current").GetString());
        Assert.Equal("1000.00", revenue.GetProperty("totals").GetProperty("current").GetString());
        Assert.Equal("business", types.GetProperty("rows")[0].GetProperty("key").GetString());
        Assert.Equal("Consulting", products.GetProperty("rows")[0].GetProperty("label").GetString());
        Assert.Equal("400.00", suppliers.GetProperty("rows")[0].GetProperty("current").GetString());
        Assert.Equal("analytics_unknown_dimension", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal("analytics_calendar_range_too_long", await CodeAsync(tooLong, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDirection.StatusCode);
    }

    /// <summary>KPIs are calculated, exported, snapshotted and hidden from who cannot read their module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Kpis_AreCalculatedExportedAndSnapshotted()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaKpis");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddAccountantWithoutInvoicingAsync(world));

        var report = await DataAsync(await client.GetAtAsync($"{Root}/kpis?{Period}&compare=previous_year"));
        var sales = await DataAsync(await client.GetAtAsync($"{Root}/kpis/sales?{Period}"));
        using var summary = await client.GetAtAsync($"{Root}/kpis-export?{Period}&kpis[]=sales");
        using var detail = await client.GetAtAsync($"{Root}/kpis/sales/export?{Period}");
        var runner = factory.Services.GetRequiredService<KpiSnapshotRunner>();
        var stored = await runner.RunAsync(new DateOnly(2026, 3, 31), CancellationToken.None);
        _ = await runner.RunAsync(new DateOnly(2026, 3, 31), CancellationToken.None);
        var snapshots = await DataAsync(await client.GetAtAsync($"{Root}/kpi-snapshots?kpi=sales&{Period}"));
        var fromSnapshot = await DataAsync(await client.GetAtAsync($"{Root}/kpis/sales?{Period}&source=snapshot&compare=previous_year"));
        var hidden = await DataAsync(await denied.GetAtAsync($"{Root}/kpis/sales?{Period}"));
        using var forbidden = await denied.GetAtAsync($"{Root}/kpis/sales/export");
        using var forbiddenSeries = await denied.GetAtAsync($"{Root}/kpi-snapshots?kpi=sales");
        using var unknown = await client.GetAtAsync($"{Root}/kpis/nope");
        using var invalid = await client.GetAtAsync($"{Root}/kpis?compare=other&kpis[]=nope");
        using var wide = await client.GetAtAsync($"{Root}/kpi-snapshots?from=2024-01-01&to=2026-03-31");

        Assert.Equal(8, report.GetProperty("kpis").GetArrayLength());
        Assert.Equal("1000.00", sales.GetProperty("value").GetString());
        Assert.Equal("text/csv", summary.Content.Headers.ContentType!.MediaType);
        Assert.Equal("false", summary.Headers.GetValues("X-Export-Truncated").Single());
        Assert.Contains("sales;Net sales;currency;period;1000.00", await summary.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("'=Acme", await detail.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(6, stored[world.Tenant]);
        Assert.Equal(1, snapshots.GetArrayLength());
        Assert.Equal("snapshot", fromSnapshot.GetProperty("source").GetString());
        Assert.Equal("1000.00", fromSnapshot.GetProperty("value").GetString());
        Assert.False(hidden.GetProperty("available").GetBoolean());
        Assert.Equal("forbidden", hidden.GetProperty("reason").GetString());
        Assert.Equal("analytics_indicator_forbidden", await CodeAsync(forbidden, HttpStatusCode.Forbidden));
        Assert.Equal("analytics_indicator_forbidden", await CodeAsync(forbiddenSeries, HttpStatusCode.Forbidden));
        Assert.Equal("analytics_unknown_indicator", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("analytics_snapshot_range_too_long", await CodeAsync(wide, HttpStatusCode.UnprocessableEntity));
    }

    /// <summary>Saved reports are private until shared and run as of today.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SavedReports_FollowOwnershipAndSharing()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaReports");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { name = "Monthly", kpis = new[] { "sales", "purchases" }, period_preset = "custom", from_date = "2026-03-01", to_date = "2026-03-31" };

        using var created = await client.PostJsonAsync($"{Root}/report-definitions", body);
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync($"{Root}/report-definitions", body);
        using var invalid = await client.PostJsonAsync($"{Root}/report-definitions", new { name = "Bad", kpis = new[] { "sales", "sales" }, period_preset = "custom" });
        using var readOnly = await reader.PostJsonAsync($"{Root}/report-definitions", body);
        using var hidden = await reader.GetAtAsync($"{Root}/report-definitions/{id}");
        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/report-definitions/{id}", new { name = "Monthly", kpis = new[] { "sales" }, period_preset = "custom", from_date = "2026-03-01", to_date = "2026-03-31", is_shared = true }));
        var shared = await DataAsync(await reader.GetAtAsync($"{Root}/report-definitions/{id}"));
        var listed = await DataAsync(await reader.GetAtAsync($"{Root}/report-definitions?filter[sharing_state]=shared"));
        var run = await DataAsync(await reader.GetAtAsync($"{Root}/report-definitions/{id}/run"));
        using var export = await client.GetAtAsync($"{Root}/report-definitions/{id}/export");
        using var deleted = await client.DeleteAtAsync($"{Root}/report-definitions/{id}");
        using var gone = await client.GetAtAsync($"{Root}/report-definitions/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("analytics_report_name_taken", await CodeAsync(duplicate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("analytics_report_not_found", await CodeAsync(hidden, HttpStatusCode.NotFound));
        Assert.True(updated.GetProperty("is_owner").GetBoolean());
        Assert.False(shared.GetProperty("is_owner").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("1000.00", run.GetProperty("kpis")[0].GetProperty("value").GetString());
        Assert.Contains($"report-{id}.csv", export.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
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
