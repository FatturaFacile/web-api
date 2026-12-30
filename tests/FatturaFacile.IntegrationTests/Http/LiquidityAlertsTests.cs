// <copyright file="LiquidityAlertsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The early-warning alerts of the liquidity planning.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityAlertsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/liquidity-planning/alerts";

    [Fact]
    public async Task Alerts_AreListedNewestFirst_AndFilteredByStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpAlertList");
        var oldest = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Resolved, daysAgo: 5);
        var middle = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Acknowledged, daysAgo: 3);
        var newest = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Open, daysAgo: 1, paramsJson: /*lang=json,strict*/ """{"amount":"-120.00","currency":"EUR","days":4}""");
        _ = await SeedAlertAsync(world.Foreign, LiquidityAlertStatuses.Open, daysAgo: 0);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var all = await reader.GetAtAsync(Root);
        using var open = await reader.GetAtAsync(Root + "?status=open");
        using var acknowledged = await reader.GetAtAsync(Root + "?status=acknowledged");
        using var blank = await reader.GetAtAsync(Root + "?status=");
        using var invalid = await reader.GetAtAsync(Root + "?status=closed");
        using var memberReads = await member.GetAtAsync(Root);

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([newest, middle, oldest], rows.Select(r => Guid.Parse(r.Id())));
        var first = rows[0];
        Assert.Equal(("negative_balance", "critical", "open", "lpApi.alert.negative_balance.title", "lpApi.alert.negative_balance.message"), (Text(first, "type"), Text(first, "severity"), Text(first, "status"), Text(first, "title_key"), Text(first, "message_key")));
        Assert.Equal(("-120.00", "EUR", 4), (Text(first.GetProperty("params"), "amount"), Text(first.GetProperty("params"), "currency"), first.GetProperty("params").GetProperty("days").GetInt32()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("acknowledged_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, first.GetProperty("resolved_at").ValueKind);
        Assert.Equal(JsonValueKind.String, first.GetProperty("detected_at").ValueKind);
        Assert.Equal(JsonValueKind.Object, rows[1].GetProperty("params").ValueKind);
        Assert.Equal([newest], (await open.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => Guid.Parse(r.Id())));
        Assert.Equal([middle], (await acknowledged.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => Guid.Parse(r.Id())));
        Assert.Equal(3, (await blank.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    [Fact]
    public async Task Alert_IsAcknowledged_ThenResolved()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpAlertFlow");
        var id = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Open, daysAgo: 1);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var acknowledged = await client.PostAsJsonAsync($"{Root}/{id}/acknowledge", new { });
        using var again = await client.PostAsJsonAsync($"{Root}/{id}/acknowledge", new { });
        using var resolved = await client.PostAsJsonAsync($"{Root}/{id}/resolve", new { });
        using var resolvedAgain = await client.PostAsJsonAsync($"{Root}/{id}/resolve", new { });
        using var acknowledgeResolved = await client.PostAsJsonAsync($"{Root}/{id}/acknowledge", new { });

        Assert.Equal(HttpStatusCode.OK, acknowledged.StatusCode);
        var ack = (await acknowledged.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("acknowledged", Text(ack, "status"));
        Assert.Equal(JsonValueKind.String, ack.GetProperty("acknowledged_at").ValueKind);
        var stamp = Text(ack, "acknowledged_at");
        Assert.Equal(stamp, Text((await again.ReadJsonAsync()).GetProperty("data"), "acknowledged_at"));
        var done = (await resolved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("resolved", Text(done, "status"));
        Assert.Equal(JsonValueKind.String, done.GetProperty("resolved_at").ValueKind);
        var resolvedAt = Text(done, "resolved_at");
        Assert.Equal(resolvedAt, Text((await resolvedAgain.ReadJsonAsync()).GetProperty("data"), "resolved_at"));
        Assert.Equal("resolved", Text((await acknowledgeResolved.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resolvedAgain.StatusCode);
    }

    [Fact]
    public async Task Alert_CanBeResolvedWithoutAcknowledging()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpAlertDirect");
        var id = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Open, daysAgo: 0);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var resolved = await client.PostAsJsonAsync($"{Root}/{id}/resolve", new { });
        using var listed = await client.GetAtAsync(Root + "?status=resolved");

        Assert.Equal("resolved", Text((await resolved.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Alert_IsRefused_ForAnUnknownOrForeignAlert_AndForAReader()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpAlertDenied");
        var foreign = await SeedAlertAsync(world.Foreign, LiquidityAlertStatuses.Open, daysAgo: 0);
        var own = await SeedAlertAsync(world.Tenant, LiquidityAlertStatuses.Open, daysAgo: 0);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/acknowledge", new { });
        using var unknownResolve = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/resolve", new { });
        using var foreignAck = await client.PostAsJsonAsync($"{Root}/{foreign}/acknowledge", new { });
        using var foreignResolve = await client.PostAsJsonAsync($"{Root}/{foreign}/resolve", new { });
        using var readerAck = await reader.PostAsJsonAsync($"{Root}/{own}/acknowledge", new { });
        using var readerResolve = await reader.PostAsJsonAsync($"{Root}/{own}/resolve", new { });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownResolve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAck.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignResolve.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerAck.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerResolve.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private Task<Guid> SeedAlertAsync(Guid tenantId, string status, int daysAgo, string? paramsJson = null) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = new LiquidityAlert
            {
                Type = "negative_balance",
                Severity = "critical",
                Status = status,
                Fingerprint = Guid.NewGuid().ToString("N"),
                TitleKey = "lpApi.alert.negative_balance.title",
                MessageKey = "lpApi.alert.negative_balance.message",
                ParamsJson = paramsJson,
                DetectedAt = DateTime.UtcNow.AddDays(-daysAgo),
            };
            alert.AssignTenant(tenantId);
            _ = ctx.Set<LiquidityAlert>().Add(alert);
            _ = await ctx.SaveChangesAsync();
            return alert.Id;
        });
}
