// <copyright file="BusinessIntelligenceSnapshotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Snapshots, their schedule and their cleanup, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BusinessIntelligenceSnapshotTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/business-intelligence";

    private static readonly object Spec = new { dimensions = new[] { "customer" }, measures = new[] { "net_amount" } };

    /// <summary>Snapshots are taken, listed, read, compared and deleted; reading needs the dataset.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Snapshots_AreTakenComparedAndDeleted()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiSnapshots");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantWithoutInvoicingAsync(world));
        var query = await CreateAsync(client, "saved-queries", new { name = "Q", dataset = "sales", spec = Spec, visibility = "company" });
        var board = await CreateAsync(client, "dashboards", new { name = "Board", visibility = "company" });
        _ = await CreateAsync(client, $"dashboards/{board}/widgets", new { title = "W", widget_type = "table", saved_query_id = query });

        var taken = await DataAsync(await client.PostJsonAsync($"{Root}/snapshots", new { source_type = "saved_query", source_id = query }));
        var ofBoard = await DataAsync(await client.PostJsonAsync($"{Root}/snapshots", new { source_type = "dashboard", source_id = board }));
        var id = taken.GetProperty("id").GetString();
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/snapshots?source_type=saved_query&source_id={query}"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/snapshots/{id}"));
        var compared = await DataAsync(await client.GetAtAsync($"{Root}/snapshots/{id}/compare"));
        using var boardCompare = await client.GetAtAsync($"{Root}/snapshots/{ofBoard.GetProperty("id").GetString()}/compare");
        using var hidden = await accountant.GetAtAsync($"{Root}/snapshots/{id}");
        var partly = await DataAsync(await accountant.GetAtAsync($"{Root}/snapshots/{ofBoard.GetProperty("id").GetString()}"));
        using var invalid = await client.GetAtAsync($"{Root}/snapshots?source_type=nope");
        using var unknown = await client.PostJsonAsync($"{Root}/snapshots", new { source_type = "dashboard", source_id = Guid.NewGuid() });
        using var notMine = await accountant.DeleteAtAsync($"{Root}/snapshots/{id}");
        using var deleted = await client.DeleteAtAsync($"{Root}/snapshots/{id}");
        using var gone = await client.GetAtAsync($"{Root}/snapshots/{id}");

        Assert.Equal("manual", taken.GetProperty("trigger").GetString());
        Assert.Equal("ok", taken.GetProperty("status").GetString());
        Assert.Equal(1, taken.GetProperty("row_count").GetInt32());
        Assert.False(listed[0].TryGetProperty("payload", out _));
        Assert.Equal("1000.00", shown.GetProperty("payload").GetProperty("result").GetProperty("rows")[0].GetProperty("net_amount").GetString());
        Assert.False(shown.GetProperty("payload").TryGetProperty("company_ids", out _));
        Assert.Equal("0.00", compared.GetProperty("rows")[0].GetProperty("net_amount").GetProperty("change").GetString());
        Assert.Equal("bi_snapshot_not_comparable", await CodeAsync(boardCompare, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("analytics_dataset_forbidden", await CodeAsync(hidden, HttpStatusCode.Forbidden));
        Assert.Equal("error", partly.GetProperty("payload").GetProperty("widgets")[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("bi_dashboard_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.Forbidden, notMine.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("bi_snapshot_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The schedule takes each due snapshot once; deleting the query removes what pointed to it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Schedule_TakesDueSnapshotsOnce_AndDeletingTheQueryCleansUp()
    {
        var world = await factory.SeedAnalyticsWorldAsync("BiSchedule");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var query = await CreateAsync(client, "saved-queries", new { name = "Q", dataset = "sales", spec = Spec, snapshot_frequency = "daily" });
        var queryId = Guid.Parse(query);
        var board = await CreateAsync(client, "dashboards", new { name = "Board" });
        _ = await CreateAsync(client, $"dashboards/{board}/widgets", new { title = "W", widget_type = "table", saved_query_id = query });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<BiSavedQuery>().IgnoreQueryFilters().SingleAsync(q => q.Id == queryId);
            row.NextSnapshotOn = new DateOnly(2000, 1, 1);
            return await ctx.SaveChangesAsync();
        });
        var runner = factory.Services.GetRequiredService<BiSnapshotRunner>();

        _ = await runner.RunAsync(CancellationToken.None);
        _ = await runner.RunAsync(CancellationToken.None);
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/snapshots?source_type=saved_query&source_id={query}"));
        var after = await DataAsync(await client.GetAtAsync($"{Root}/saved-queries/{query}"));
        using var deleted = await client.DeleteAtAsync($"{Root}/saved-queries/{query}");
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/dashboards/{board}"));
        // Snapshots are soft deleted, as in the original
        var left = await factory.InGlobalScopeAsync(ctx => ctx.Set<BiSnapshot>().IgnoreQueryFilters().CountAsync(s => s.SourceId == queryId && s.DeletedAt == null));

        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("scheduled", listed[0].GetProperty("trigger").GetString());
        Assert.Equal("ok", listed[0].GetProperty("status").GetString());
        Assert.NotEqual("2000-01-01", after.GetProperty("next_snapshot_on").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(0, shown.GetProperty("widgets").GetArrayLength());
        Assert.Equal(0, left);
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
