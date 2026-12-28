// <copyright file="AnalyticsDssTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The executive decision support routes, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AnalyticsDssTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytics/dss";
    private const string Year = "?as_of=2026-12-31";

    /// <summary>The overview, matrix, bridge, drill-down and legal entities agree with the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Views_ReadTheLedgerAndTheInvoices()
    {
        var (client, customer) = await factory.SeedDssWorldAsync("DssViews");
        using var http = client;

        var overview = await DataAsync(await client.GetAtAsync($"{Root}/overview{Year}"));
        var budget = await DataAsync(await client.GetAtAsync($"{Root}/overview{Year}&comparison_baseline=BUDGET"));
        var matrix = await DataAsync(await client.GetAtAsync($"{Root}/profitability-matrix{Year}"));
        var bridge = await DataAsync(await client.GetAtAsync($"{Root}/variance-bridge{Year}"));
        var drill = await DataAsync(await client.GetAtAsync($"{Root}/drill-down{Year}&metric=revenue&per_page=1"));
        var entities = await DataAsync(await client.GetAtAsync($"{Root}/legal-entities"));

        var revenue = overview.GetProperty("scorecard").GetProperty("financial")[0];
        Assert.Equal("revenue", revenue.GetProperty("key").GetString());
        Assert.Equal(1000.60m, revenue.GetProperty("value").GetDecimal());
        Assert.Equal(1m, overview.GetProperty("meta").GetProperty("fx").GetProperty("CHF_EUR").GetDecimal());
        Assert.False(budget.GetProperty("meta").GetProperty("comparison").GetProperty("budget_found").GetBoolean());
        var row = Assert.Single(matrix.GetProperty("rows").EnumerateArray());
        Assert.Equal(customer.ToString(), row.GetProperty("key").GetString());
        Assert.Equal("Rossi SA", row.GetProperty("label").GetString());
        Assert.True(row.TryGetProperty("contribution_margin_1", out _));
        Assert.Equal("unit_fallback", bridge.GetProperty("volume_basis").GetString());
        Assert.Equal(600.60m, bridge.GetProperty("summary").GetProperty("actual_ebitda").GetDecimal());
        Assert.Equal(1000.60m, drill.GetProperty("total_amount").GetDecimal());
        Assert.Equal(1, drill.GetProperty("pagination").GetProperty("total").GetInt32());
        Assert.StartsWith("/api/v1/general-ledger/journals/", drill.GetProperty("data")[0].GetProperty("links").GetProperty("source").GetString(), StringComparison.Ordinal);
        Assert.Single(entities.EnumerateArray());
    }

    /// <summary>Every dimension of the matrix answers.</summary>
    /// <param name="dimension">The dimension.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("product")]
    [InlineData("channel")]
    [InlineData("cost_center")]
    [InlineData("legal_entity")]
    public async Task Matrix_AnswersForEveryDimension(string dimension)
    {
        var (client, _) = await factory.SeedDssWorldAsync("Dss" + dimension.Replace("_", string.Empty, StringComparison.Ordinal));
        using var http = client;

        var matrix = await DataAsync(await client.GetAtAsync($"{Root}/profitability-matrix{Year}&dimension={dimension}&limit=5"));

        Assert.Equal(dimension, matrix.GetProperty("dimension").GetString());
        Assert.NotEmpty(matrix.GetProperty("rows").EnumerateArray());
    }

    /// <summary>A scenario is applied to the actuals, and the board pack downloads in both formats.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SimulateAndExport_Work()
    {
        var (client, _) = await factory.SeedDssWorldAsync("DssExport");
        using var http = client;

        var simulated = await DataAsync(await client.PostJsonAsync($"{Root}/simulate", new { as_of = "2026-12-31", scenario = new { price_pct = 10 } }));
        using var pdf = await client.PostJsonAsync($"{Root}/export-board-pack", new { as_of = "2026-12-31" });
        using var xlsx = await client.PostJsonAsync($"{Root}/export-board-pack", new { as_of = "2026-12-31", format = "xlsx", locale = "de-CH" });

        Assert.Equal(10m, simulated.GetProperty("scenario").GetProperty("price_pct").GetDecimal());
        Assert.Equal(1000.60m, simulated.GetProperty("inputs").GetProperty("revenue").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("%PDF", Encoding.ASCII.GetString((await pdf.Content.ReadAsByteArrayAsync())[..4]));
        Assert.Equal("board-pack-2026-12-31-chf.pdf", pdf.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal("PK", Encoding.ASCII.GetString((await xlsx.Content.ReadAsByteArrayAsync())[..2]));
        Assert.Equal("nosniff", xlsx.Headers.GetValues("X-Content-Type-Options").Single());
    }

    /// <summary>The analytical figures reconcile with the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Admin_ReconcilesWithoutVariance()
    {
        var (client, _) = await factory.SeedDssWorldAsync("DssAdmin");
        using var http = client;

        var reconciliation = await DataAsync(await client.GetAtAsync($"{Root}/admin/reconciliation"));
        var consolidation = await DataAsync(await client.PostJsonAsync($"{Root}/admin/consolidate", new { }));

        Assert.Equal(0m, reconciliation.GetProperty("variance").GetDecimal());
        Assert.Equal(5, reconciliation.GetProperty("accounts_checked").GetInt32());
        Assert.Empty(reconciliation.GetProperty("mismatches").EnumerateArray());
        Assert.Equal(4, consolidation.GetProperty("documents_projected").GetInt32());
    }

    /// <summary>Invalid input is answered with the offending field.</summary>
    /// <param name="path">The path.</param>
    /// <param name="field">The field.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("overview?currency=USD", "currency")]
    [InlineData("overview?period_preset=CUSTOM", "date_from")]
    [InlineData("overview?period_preset=CUSTOM&date_from=2026-02-01&date_to=2026-01-01", "date_to")]
    [InlineData("overview?legal_entity_ids[]=8f7c1f0e-3b2a-4f57-9a4e-000000000001", "legal_entity_ids")]
    [InlineData("variance-bridge?cost_center_ids[]=nope", "cost_center_ids")]
    [InlineData("profitability-matrix?dimension=region", "dimension")]
    [InlineData("profitability-matrix?limit=501", "limit")]
    [InlineData("drill-down", "metric")]
    [InlineData("drill-down?metric=cash&entity_type=customer", "entity_id")]
    [InlineData("drill-down?metric=cash&per_page=500", "per_page")]
    public async Task Get_InvalidInput_IsUnprocessable(string path, string field)
    {
        var (client, _) = await factory.SeedDssWorldAsync("DssInvalid" + Guid.NewGuid().ToString("N")[..8]);
        using var http = client;

        using var response = await client.GetAtAsync($"{Root}/{path}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    /// <summary>The simulation requires a scenario within range, and the export a known format.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Post_InvalidInput_IsUnprocessable()
    {
        var (client, _) = await factory.SeedDssWorldAsync("DssPost");
        using var http = client;

        using var missing = await client.PostJsonAsync($"{Root}/simulate", new { });
        using var range = await client.PostJsonAsync($"{Root}/simulate", new { scenario = new { fx_shift_pct = 90 } });
        using var type = await client.PostJsonAsync($"{Root}/simulate", new { scenario = new { price_pct = "a lot" } });
        using var format = await client.PostJsonAsync($"{Root}/export-board-pack", new { format = "docx" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Contains("scenario.fx_shift_pct", await range.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("scenario.price_pct", await type.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, format.StatusCode);
    }

    /// <summary>Without signing in nothing is served.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overview_Anonymous_IsRejected()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAtAsync($"{Root}/overview");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, body.ToString());
        return body.GetProperty("data");
    }
}
