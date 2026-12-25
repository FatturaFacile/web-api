// <copyright file="AnalyticsDesignerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Semantic layer, report designer and designed reports, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AnalyticsDesignerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytics";

    /// <summary>The catalog lists every dataset and hides what the role cannot read.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_FollowsTheModuleAccess()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaCatalog");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddAccountantWithoutInvoicingAsync(world));

        var catalog = await DataAsync(await client.GetAtAsync($"{Root}/semantic/catalog"));
        var datasets = await DataAsync(await client.GetAtAsync($"{Root}/semantic/datasets"));
        var sales = await DataAsync(await client.GetAtAsync($"{Root}/semantic/datasets/sales"));
        var restricted = await DataAsync(await denied.GetAtAsync($"{Root}/semantic/datasets"));
        using var forbidden = await denied.GetAtAsync($"{Root}/semantic/datasets/sales");
        using var unknown = await client.GetAtAsync($"{Root}/semantic/datasets/users");

        Assert.Equal(10, catalog.GetProperty("datasets").GetArrayLength());
        Assert.Equal(4, catalog.GetProperty("options").GetProperty("max_dimensions").GetInt32());
        Assert.Equal(10, datasets.GetArrayLength());
        Assert.True(sales.GetProperty("supports_period").GetBoolean());
        Assert.DoesNotContain(restricted.EnumerateArray(), d => string.Equals(d.GetProperty("key").GetString(), "sales", StringComparison.Ordinal));
        Assert.Equal("analytics_dataset_forbidden", await CodeAsync(forbidden, HttpStatusCode.Forbidden));
        Assert.Equal("analytics_unknown_dataset", await CodeAsync(unknown, HttpStatusCode.NotFound));
    }

    /// <summary>Every dataset runs on the database.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="measure">A measure of it.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("sales", "net_amount")]
    [InlineData("sales_lines", "line_total")]
    [InlineData("purchases", "net_amount")]
    [InlineData("purchase_lines", "line_total")]
    [InlineData("inventory", "stock_value")]
    [InlineData("inventory_moves", "total_valuation")]
    [InlineData("ledger", "balance")]
    [InlineData("projects", "contract_value")]
    [InlineData("hr_headcount", "active_headcount")]
    [InlineData("timesheets", "total_cost")]
    public async Task Run_WorksForEveryDataset(string dataset, string measure)
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaSet" + dataset.Replace("_", string.Empty, StringComparison.Ordinal));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var result = await DataAsync(await client.PostJsonAsync($"{Root}/designer/run", new { dataset, spec = new { measures = new[] { measure } } }));

        Assert.Equal(dataset, result.GetProperty("meta").GetProperty("dataset").GetString());
    }

    /// <summary>A report is run, pivoted and exported without saving it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Designer_RunsPivotsAndExports()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaDesigner");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var spec = new { dimensions = new[] { "customer", "date:month" }, measures = new[] { "net_amount" }, period = new { from = "2026-03-01", to = "2026-03-31" }, compare = "previous_year" };

        var run = await DataAsync(await client.PostJsonAsync($"{Root}/designer/run", new { dataset = "sales", spec, per_page = 10 }));
        var pivot = await DataAsync(await client.PostJsonAsync($"{Root}/designer/pivot", new
        {
            dataset = "sales",
            spec = new { measures = new[] { "net_amount" } },
            pivot = new { rows = new[] { "customer" }, columns = new[] { "date:month" } },
            calculated_fields = new[] { new { key = "doubled", label = "Doubled", formula = "net_amount * 2", format = "currency" } },
            conditional_formatting = new[] { new { target = "doubled", @operator = "gt", value = 1, background = "green" } },
            chart_config = new { enabled = true, chartType = "bar", xAxis = "customer", series = Array.Empty<string>() },
        }));
        using var csv = await client.PostJsonAsync($"{Root}/designer/export", new { dataset = "sales", spec, format = "excel_csv", locale = "it-IT" });
        using var pdf = await client.PostJsonAsync($"{Root}/designer/export", new { dataset = "sales", spec, format = "pdf" });
        using var xlsx = await client.PostJsonAsync($"{Root}/designer/export", new { dataset = "sales", spec, format = "xlsx" });
        using var badFormat = await client.PostJsonAsync($"{Root}/designer/export", new { dataset = "sales", spec, format = "exe" });
        using var badDataset = await client.PostJsonAsync($"{Root}/designer/run", new { dataset = "users", spec });
        using var badField = await client.PostJsonAsync($"{Root}/designer/run", new { dataset = "sales", spec = new { measures = new[] { "password" } } });

        Assert.Equal("1000.00", run.GetProperty("rows")[0].GetProperty("net_amount").GetString());
        Assert.Equal("2000.000000", pivot.GetProperty("rows")[0].GetProperty("total").GetProperty("values").GetProperty("doubled").GetString());
        Assert.Equal("green", pivot.GetProperty("rows")[0].GetProperty("total").GetProperty("styles").GetProperty("doubled").GetProperty("background").GetString());
        Assert.Equal("bar", pivot.GetProperty("chart").GetProperty("type").GetString());
        Assert.Contains("'=Acme", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
        Assert.Equal("false", xlsx.Headers.GetValues("X-Report-Truncated").Single());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDataset.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badField.StatusCode);
    }

    /// <summary>A designed report is saved, shared, run, pivoted, exported and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DesignedReports_FollowSharingRules()
    {
        var world = await factory.SeedAnalyticsWorldAsync("AnaDesigned");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } };
        var body = new { name = "By customer", dataset = "sales", spec };

        using var created = await client.PostJsonAsync($"{Root}/designed-reports", body);
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var address = $"{Root}/designed-reports/{id}";
        using var duplicate = await client.PostJsonAsync($"{Root}/designed-reports", body);
        using var hidden = await reader.GetAtAsync(address);
        var updated = await DataAsync(await client.PutJsonAsync(address, new
        {
            name = "By customer",
            dataset = "sales",
            spec,
            visibility = "tenant_public",
            pivot = new { rows = new[] { "customer" }, columns = Array.Empty<string>() },
        }));
        var shared = await DataAsync(await reader.GetAtAsync(address));
        var listed = await DataAsync(await reader.GetAtAsync($"{Root}/designed-reports"));
        var run = await DataAsync(await reader.GetAtAsync($"{address}/run?page=1&per_page=5"));
        var runPost = await DataAsync(await reader.PostJsonAsync($"{address}/run", new { per_page = 5 }));
        var pivot = await DataAsync(await reader.GetAtAsync($"{address}/pivot"));
        var pivotPost = await DataAsync(await reader.PostJsonAsync($"{address}/pivot", new { }));
        using var export = await reader.GetAtAsync($"{address}/export?format=json");
        using var exportPost = await reader.PostJsonAsync($"{address}/export", new { format = "csv", locale = "en" });
        using var badPage = await reader.GetAtAsync($"{address}/run?per_page=abc");
        using var readOnly = await reader.DeleteAtAsync(address);
        using var deleted = await client.DeleteAtAsync(address);
        using var gone = await client.GetAtAsync(address);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("analytics_designed_report_name_taken", await CodeAsync(duplicate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("analytics_designed_report_not_found", await CodeAsync(hidden, HttpStatusCode.NotFound));
        Assert.True(updated.GetProperty("is_shared").GetBoolean());
        Assert.False(shared.GetProperty("is_owner").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(1, run.GetProperty("rows").GetArrayLength());
        Assert.Equal(1, runPost.GetProperty("rows").GetArrayLength());
        Assert.Equal("customer", pivot.GetProperty("row_dimensions")[0].GetProperty("key").GetString());
        Assert.Equal("sales", pivotPost.GetProperty("meta").GetProperty("dataset").GetString());
        Assert.Equal("application/json", export.Content.Headers.ContentType!.MediaType);
        Assert.Equal("text/csv", exportPost.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var json = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, json.ToString());
        return json.GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
