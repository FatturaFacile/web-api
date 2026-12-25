// <copyright file="BusinessIntelligenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Dashboards, layout, sharing and overview, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BusinessIntelligenceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/business-intelligence";

    /// <summary>Dashboards are created, listed, searched, changed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboards_Crud()
    {
        var world = await factory.SeedCatalogWorldAsync("BiCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await client.PostJsonAsync($"{Root}/dashboards", new { name = "Sales board", visibility = "private", filters = new { period = new { preset = "last_month" } } });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var invalid = await client.PostJsonAsync($"{Root}/dashboards", new { description = 5, filters = new { period = new { from = "2026-01-01" } } });
        using var readOnly = await reader.PostJsonAsync($"{Root}/dashboards", new { name = "No" });
        var found = await DataAsync(await client.GetAtAsync($"{Root}/dashboards?search=SALES"));
        var none = await DataAsync(await client.GetAtAsync($"{Root}/dashboards?search=nothing"));
        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/dashboards/{id}", new { description = "Figures", filters = (object?)null }));
        using var badUpdate = await client.PutJsonAsync($"{Root}/dashboards/{id}", new { name = string.Empty });
        using var hidden = await reader.GetAtAsync($"{Root}/dashboards/{id}");
        using var deleted = await client.DeleteAtAsync($"{Root}/dashboards/{id}");
        using var gone = await client.GetAtAsync($"{Root}/dashboards/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(1, found.GetArrayLength());
        Assert.Equal(0, none.GetArrayLength());
        Assert.Equal("Sales board", updated.GetProperty("name").GetString());
        Assert.Equal("Figures", updated.GetProperty("description").GetString());
        Assert.Empty(updated.GetProperty("filters").EnumerateObject());
        Assert.True(updated.GetProperty("is_owner").GetBoolean());
        Assert.True(updated.GetProperty("can_edit").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badUpdate.StatusCode);
        Assert.Equal("bi_access_denied", await CodeAsync(hidden, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("bi_dashboard_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The layout is checked as a whole and widgets can be removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Layout_SwapsWidgetsAndRefusesOverlaps()
    {
        var world = await factory.SeedCatalogWorldAsync("BiLayout");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "Board", "private");
        var (left, right) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var first = Widget(world.Tenant, id, "Left", 0);
            var second = Widget(world.Tenant, id, "Right", 6);
            ctx.Set<BiDashboardWidget>().AddRange(first, second);
            _ = await ctx.SaveChangesAsync();
            return (first.Id, second.Id);
        });

        var swapped = await DataAsync(await client.PutJsonAsync($"{Root}/dashboards/{id}/layout", new { layout = new[] { new { id = left, x = 6, y = 0, w = 6, h = 4 }, new { id = right, x = 0, y = 0, w = 6, h = 4 } } }));
        using var overlap = await client.PutJsonAsync($"{Root}/dashboards/{id}/layout", new { layout = new[] { new { id = left, x = 1, y = 0, w = 6, h = 4 } } });
        using var outside = await client.PutJsonAsync($"{Root}/dashboards/{id}/layout", new { layout = new[] { new { id = left, x = 8, y = 10, w = 6, h = 4 } } });
        using var stranger = await client.PutJsonAsync($"{Root}/dashboards/{id}/layout", new { layout = new[] { new { id = Guid.NewGuid(), x = 0, y = 20, w = 6, h = 4 } } });
        using var empty = await client.PutJsonAsync($"{Root}/dashboards/{id}/layout", new { layout = Array.Empty<object>() });
        using var removed = await client.DeleteAtAsync($"{Root}/widgets/{left}");
        using var again = await client.DeleteAtAsync($"{Root}/widgets/{left}");
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/dashboards/{id}"));

        Assert.Equal("Right", swapped.GetProperty("widgets")[0].GetProperty("title").GetString());
        Assert.Equal(6, swapped.GetProperty("widgets")[1].GetProperty("layout").GetProperty("x").GetInt32());
        Assert.Equal("bi_widget_overlap", await CodeAsync(overlap, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_widget_grid_bounds", await CodeAsync(outside, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_widget_not_in_dashboard", await CodeAsync(stranger, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal("bi_widget_not_found", await CodeAsync(again, HttpStatusCode.NotFound));
        Assert.Equal(1, shown.GetProperty("widgets").GetArrayLength());
    }

    /// <summary>Sharing opens a dashboard to a member, for viewing then for editing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Shares_OpenAndCloseADashboard()
    {
        var world = await factory.SeedCatalogWorldAsync("BiShares");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var memberId = await factory.InGlobalScopeAsync(async ctx => (await ctx.Users.SingleAsync(u => u.Email == world.DeniedEmail)).Id);
        var id = await CreateAsync(client, "Board", "private");
        object Share(Guid user, string permission) => new { resource_type = "dashboard", resource_id = id, user_id = user, permission };

        var members = await DataAsync(await client.GetAtAsync($"{Root}/members"));
        using var toOwner = await client.PostJsonAsync($"{Root}/shares", Share(world.Owner, "view"));
        using var toStranger = await client.PostJsonAsync($"{Root}/shares", Share(Guid.NewGuid(), "view"));
        using var created = await client.PostJsonAsync($"{Root}/shares", Share(memberId, "view"));
        var shareId = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var seen = await DataAsync(await member.GetAtAsync($"{Root}/dashboards/{id}"));
        using var viewOnly = await member.PutJsonAsync($"{Root}/dashboards/{id}", new { name = "Mine" });
        using var notAllowed = await member.GetAtAsync($"{Root}/shares?resource_type=dashboard&resource_id={id}");
        using var upgraded = await client.PostJsonAsync($"{Root}/shares", Share(memberId, "edit"));
        var edited = await DataAsync(await member.PutJsonAsync($"{Root}/dashboards/{id}", new { name = "Ours" }));
        using var cannotDelete = await member.DeleteAtAsync($"{Root}/dashboards/{id}");
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/shares?resource_type=dashboard&resource_id={id}"));
        using var removed = await client.DeleteAtAsync($"{Root}/shares/{shareId}");
        using var gone = await client.DeleteAtAsync($"{Root}/shares/{shareId}");
        using var closed = await member.GetAtAsync($"{Root}/dashboards/{id}");
        var after = await DataAsync(await client.GetAtAsync($"{Root}/dashboards/{id}"));
        using var unknown = await client.GetAtAsync($"{Root}/shares?resource_type=saved_query&resource_id={Guid.NewGuid()}");

        Assert.Equal(3, members.GetArrayLength());
        Assert.Equal("bi_share_owner", await CodeAsync(toOwner, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("bi_share_not_member", await CodeAsync(toStranger, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("shared", seen.GetProperty("visibility").GetString());
        Assert.False(seen.GetProperty("can_edit").GetBoolean());
        Assert.Equal("bi_access_denied", await CodeAsync(viewOnly, HttpStatusCode.Forbidden));
        Assert.Equal("bi_access_denied", await CodeAsync(notAllowed, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.Created, upgraded.StatusCode);
        Assert.Equal("Ours", edited.GetProperty("name").GetString());
        Assert.Equal("bi_access_denied", await CodeAsync(cannotDelete, HttpStatusCode.Forbidden));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("edit", listed[0].GetProperty("permission").GetString());
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal("bi_share_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.Forbidden, closed.StatusCode);
        Assert.Equal("private", after.GetProperty("visibility").GetString());
        Assert.Equal("bi_saved_query_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
    }

    /// <summary>The overview counts what the caller can open, and nothing of another company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Overview_CountsTheCompanyOnly()
    {
        var world = await factory.SeedCatalogWorldAsync("BiOverview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await CreateAsync(client, "Open", "company");
        _ = await CreateAsync(client, "Mine", "private");
        var foreign = await factory.InGlobalScopeAsync(async ctx =>
        {
            var query = new BiSavedQuery { OwnerId = world.Owner, Name = "Weekly", Dataset = "sales", Visibility = "company", SnapshotFrequency = "weekly" };
            query.AssignTenant(world.Tenant);
            _ = ctx.Set<BiSavedQuery>().Add(query);
            var failure = new BiSnapshot { SourceType = "saved_query", SourceId = query.Id, TakenOn = new DateOnly(2026, 3, 1), Status = "failed", Trigger = "scheduled", Error = "Boom" };
            failure.AssignTenant(world.Tenant);
            _ = ctx.Set<BiSnapshot>().Add(failure);
            var other = new BiDashboard { OwnerId = world.Owner, Name = "Foreign", Visibility = "company" };
            other.AssignTenant(world.Foreign);
            _ = ctx.Set<BiDashboard>().Add(other);
            _ = await ctx.SaveChangesAsync();
            return other.Id;
        });

        var mine = await DataAsync(await client.GetAtAsync($"{Root}/overview"));
        var theirs = await DataAsync(await reader.GetAtAsync($"{Root}/overview"));
        using var isolated = await client.GetAtAsync($"{Root}/dashboards/{foreign}");

        Assert.Equal(2, mine.GetProperty("dashboards").GetInt32());
        Assert.Equal(2, mine.GetProperty("recent_dashboards").GetArrayLength());
        Assert.Equal(1, theirs.GetProperty("dashboards").GetInt32());
        Assert.Equal(1, theirs.GetProperty("saved_queries").GetInt32());
        Assert.Equal(1, theirs.GetProperty("scheduled_queries").GetInt32());
        Assert.Equal(0, theirs.GetProperty("calculated_measures").GetInt32());
        Assert.Equal("Boom", theirs.GetProperty("failed_snapshots")[0].GetProperty("error").GetString());
        Assert.Equal(HttpStatusCode.NotFound, isolated.StatusCode);
    }

    private static BiDashboardWidget Widget(Guid tenant, Guid dashboard, string title, int column)
    {
        var widget = new BiDashboardWidget { DashboardId = dashboard, Title = title, WidgetType = "kpi", LayoutX = column, LayoutW = 6, LayoutH = 4 };
        widget.AssignTenant(tenant);
        return widget;
    }

    private static async Task<Guid> CreateAsync(HttpClient client, string name, string visibility)
    {
        var data = await DataAsync(await client.PostJsonAsync($"{Root}/dashboards", new { name, visibility }));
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
