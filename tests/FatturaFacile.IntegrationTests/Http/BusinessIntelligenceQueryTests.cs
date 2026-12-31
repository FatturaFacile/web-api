// <copyright file="BusinessIntelligenceQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Datasets, calculated measures, saved queries and the explorer, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BusinessIntelligenceQueryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/business-intelligence";

    /// <summary>The datasets list the calculated measures and follow the module access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Datasets_FollowTheModuleAccess()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiDatasets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddAccountantWithoutInvoicingAsync(world));
        _ = await MeasureAsync(client, "double_net", "net_amount * 2");

        var all = await DataAsync(await client.GetAtAsync($"{Root}/datasets"));
        var sales = await DataAsync(await client.GetAtAsync($"{Root}/datasets/sales"));
        var restricted = await DataAsync(await denied.GetAtAsync($"{Root}/datasets"));
        using var forbidden = await denied.GetAtAsync($"{Root}/datasets/sales");
        using var unknown = await client.GetAtAsync($"{Root}/datasets/users");
        var hidden = await DataAsync(await denied.GetAtAsync($"{Root}/calculated-measures"));

        Assert.Equal(10, all.GetArrayLength());
        Assert.True(sales.GetProperty("supports_period").GetBoolean());
        Assert.Equal("double_net", sales.GetProperty("calculated_measures")[0].GetProperty("key").GetString());
        Assert.DoesNotContain(restricted.EnumerateArray(), d => string.Equals(d.GetProperty("key").GetString(), "sales", StringComparison.Ordinal));
        Assert.Equal("analytics_dataset_forbidden", await CodeAsync(forbidden, HttpStatusCode.Forbidden));
        Assert.Equal("analytics_unknown_dataset", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal(0, hidden.GetArrayLength());
    }

    /// <summary>Calculated measures are checked against the catalog, listed, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CalculatedMeasures_Crud()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiMeasures");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        static object Body(string key, string formula, string dataset = "sales") => new { dataset, key, label = "Ratio", formula };

        var id = await MeasureAsync(client, "tax_share", "tax_amount / net_amount * 100");
        using var duplicate = await client.PostJsonAsync($"{Root}/calculated-measures", Body("tax_share", "net_amount"));
        using var shadowing = await client.PostJsonAsync($"{Root}/calculated-measures", Body("net_amount", "tax_amount"));
        using var injection = await client.PostJsonAsync($"{Root}/calculated-measures", Body("evil", "net_amount; DROP TABLE users"));
        using var stranger = await client.PostJsonAsync($"{Root}/calculated-measures", Body("other", "password * 2"));
        using var constant = await client.PostJsonAsync($"{Root}/calculated-measures", Body("one", "1 + 1"));
        using var dataset = await client.PostJsonAsync($"{Root}/calculated-measures", Body("x", "net_amount", "users"));
        using var empty = await client.PostJsonAsync($"{Root}/calculated-measures", new { unit = "litres", scale = 9 });
        using var readOnly = await reader.PostJsonAsync($"{Root}/calculated-measures", Body("y", "net_amount"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/calculated-measures/{id}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/calculated-measures?dataset=sales&per_page=100"));
        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/calculated-measures/{id}", new { label = "VAT share", unit = "percent", scale = 1, formula = "tax_amount / gross_amount * 100" }));
        using var badUpdate = await client.PutJsonAsync($"{Root}/calculated-measures/{id}", new { formula = "(net_amount" });
        using var deleted = await client.DeleteAtAsync($"{Root}/calculated-measures/{id}");
        using var gone = await client.GetAtAsync($"{Root}/calculated-measures/{id}");

        Assert.Equal("number", shown.GetProperty("unit").GetString());
        Assert.Equal(2, shown.GetProperty("scale").GetInt32());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("bi_measure_key_taken", await CodeAsync(duplicate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_measure_key_taken", await CodeAsync(shadowing, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_formula_invalid", await CodeAsync(injection, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_formula_unknown_measure", await CodeAsync(stranger, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_formula_invalid", await CodeAsync(constant, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, dataset.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("VAT share", updated.GetProperty("label").GetString());
        Assert.Equal("percent", updated.GetProperty("unit").GetString());
        Assert.Equal("bi_formula_invalid", await CodeAsync(badUpdate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("bi_calculated_measure_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The explorer adds up, calculates, compares and pivots.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Explorer_RunsCalculatesAndPivots()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiExplorer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await MeasureAsync(client, "tax_share", "tax_amount / net_amount * 100");
        var period = new { from = "2026-03-01", to = "2026-03-31" };

        var run = await DataAsync(await client.PostJsonAsync($"{Root}/explorer/run", new
        {
            dataset = "sales",
            spec = new { dimensions = new[] { "customer", "date:month" }, measures = new[] { "net_amount" }, sort = new[] { new { field = "tax_share", direction = "desc" } }, period, compare = "previous_year" },
            calculated_measures = new[] { "tax_share" },
            pivot = new { rows = new[] { "customer" }, columns = new[] { "date" }, values = Array.Empty<string>() },
        }));
        var only = await DataAsync(await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = Array.Empty<string>() }, calculated_measures = new[] { "tax_share" } }));
        using var nothing = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = Array.Empty<string>() } });
        using var unknownMeasure = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = new[] { "password" } } });
        using var unknownCalculated = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = new[] { "net_amount" } }, calculated_measures = new[] { "nope" } });
        using var badPivot = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = new[] { "net_amount" } }, pivot = new { rows = new[] { "customer" } } });
        using var badSort = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = new[] { "net_amount" }, sort = new[] { new { field = "secret" } } } });
        using var badDataset = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "users", spec = new { measures = new[] { "net_amount" } } });
        using var noSpec = await client.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales" });
        using var readOnly = await reader.PostJsonAsync($"{Root}/explorer/run", new { dataset = "sales", spec = new { measures = new[] { "net_amount" } } });

        var row = run.GetProperty("result").GetProperty("rows")[0];
        Assert.Equal("1000.00", row.GetProperty("net_amount").GetString());
        Assert.Equal("22.00", row.GetProperty("tax_share").GetString());
        Assert.Equal("2026-03-01", row.GetProperty("date").GetString());
        Assert.Equal(1, run.GetProperty("result").GetProperty("meta").GetProperty("row_count").GetInt32());
        var pivot = run.GetProperty("pivot");
        Assert.Equal("2026-03-01", pivot.GetProperty("columns")[0].GetProperty("members")[0].GetString());
        Assert.Equal("22.00", pivot.GetProperty("rows")[0].GetProperty("cells").GetProperty("0").GetProperty("tax_share").GetString());
        Assert.Equal(JsonValueKind.Null, pivot.GetProperty("rows")[0].GetProperty("totals").GetProperty("tax_share").ValueKind);
        Assert.Equal("1000.00", pivot.GetProperty("grand_totals").GetProperty("net_amount").GetString());
        Assert.Equal("22.00", only.GetProperty("result").GetProperty("rows")[0].GetProperty("tax_share").GetString());
        Assert.False(only.GetProperty("result").GetProperty("rows")[0].TryGetProperty("net_amount", out _));
        foreach (var response in new[] { nothing, unknownMeasure, unknownCalculated, badSort, badDataset, noSpec })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        // A pivot may only place dimensions the query groups by.
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPivot.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>A saved query is stored, run, shared, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SavedQueries_FollowSharingRules()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiQueries");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var readerId = await factory.InGlobalScopeAsync(async ctx => (await ctx.Users.SingleAsync(u => u.Email == world.ReaderEmail)).Id);
        var spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } };

        using var created = await client.PostJsonAsync($"{Root}/saved-queries", new { name = "By customer", dataset = "sales", spec, snapshot_frequency = "weekly" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var address = $"{Root}/saved-queries/{data.GetProperty("id").GetString()}";
        using var invalid = await client.PostJsonAsync($"{Root}/saved-queries", new { dataset = "sales", visibility = "shared", snapshot_frequency = "hourly" });
        using var hidden = await reader.GetAtAsync(address);
        using var shared = await client.PostJsonAsync($"{Root}/shares", new { resource_type = "saved_query", resource_id = data.GetProperty("id").GetString(), user_id = readerId, permission = "view" });
        var seen = await DataAsync(await reader.GetAtAsync(address));
        var outcome = await DataAsync(await reader.GetAtAsync($"{address}/run"));
        using var viewOnly = await reader.PutJsonAsync(address, new { name = "Mine" });
        var renamed = await DataAsync(await client.PutJsonAsync(address, new { name = "Customers", snapshot_frequency = (string?)null, visibility = "company" }));
        var changed = await DataAsync(await client.PutJsonAsync(address, new { spec = new { dimensions = new[] { "currency" }, measures = new[] { "gross_amount" } } }));
        using var badChange = await client.PutJsonAsync(address, new { dataset = "ledger" });
        var found = await DataAsync(await client.GetAtAsync($"{Root}/saved-queries?search=CUSTOM&dataset=sales"));
        var none = await DataAsync(await client.GetAtAsync($"{Root}/saved-queries?dataset=ledger"));
        using var deleted = await client.DeleteAtAsync(address);
        using var gone = await client.GetAtAsync($"{address}/run");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("private", data.GetProperty("visibility").GetString());
        Assert.NotNull(data.GetProperty("next_snapshot_on").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("pivot").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("bi_access_denied", await CodeAsync(hidden, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.Created, shared.StatusCode);
        Assert.False(seen.GetProperty("can_edit").GetBoolean());
        Assert.Equal("1000.00", outcome.GetProperty("result").GetProperty("rows")[0].GetProperty("net_amount").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, viewOnly.StatusCode);
        Assert.Equal("Customers", renamed.GetProperty("name").GetString());
        Assert.Equal("company", renamed.GetProperty("visibility").GetString());
        Assert.Equal(JsonValueKind.Null, renamed.GetProperty("next_snapshot_on").ValueKind);
        Assert.Equal("gross_amount", changed.GetProperty("spec").GetProperty("measures")[0].GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChange.StatusCode);
        Assert.Equal(1, found.GetArrayLength());
        Assert.Equal(0, none.GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("bi_saved_query_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    private static async Task<Guid> MeasureAsync(HttpClient client, string key, string formula)
    {
        var data = await DataAsync(await client.PostJsonAsync($"{Root}/calculated-measures", new { dataset = "sales", key, label = key, formula }));
        return data.GetProperty("id").GetGuid();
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
