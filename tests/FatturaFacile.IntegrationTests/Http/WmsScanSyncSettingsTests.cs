// <copyright file="WmsScanSyncSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsScanSyncSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/wms/sync/settings";

    [Fact]
    public async Task Show_ReportsTheManualPolicyUntilItIsSaved_AndUpdateStoresEachPolicy()
    {
        var world = await factory.SeedInvoicingWorldAsync("WssFlow");
        var other = await factory.SeedInvoicingWorldAsync("WssFlowOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var initial = await client.GetAtAsync(Settings);
        var before = await initial.ReportDataAsync();
        var seen = new List<string>();
        foreach (var policy in new[] { "server_wins", "last_write_wins", "merge_quantities", "manual", "server_wins" })
        {
            using var saved = await client.PutAsJsonAsync(Settings, new { conflict_policy = policy });
            Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
            seen.Add((await saved.ReportDataAsync()).GetProperty("conflict_policy").GetString()!);
        }

        using var reloaded = await client.GetAtAsync(Settings);
        using var elsewhere = await foreign.GetAtAsync(Settings);

        Assert.Equal(("manual", 4, System.Text.Json.JsonValueKind.Null), (before.GetProperty("conflict_policy").GetString(), before.GetProperty("policies").GetArrayLength(), before.GetProperty("updated_at").ValueKind));
        Assert.Equal(["server_wins", "last_write_wins", "merge_quantities", "manual", "server_wins"], seen);
        var after = await reloaded.ReportDataAsync();
        Assert.Equal("server_wins", after.GetProperty("conflict_policy").GetString());
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, after.GetProperty("updated_at").ValueKind);
        Assert.Equal("manual", (await elsewhere.ReportDataAsync()).GetProperty("conflict_policy").GetString());
    }

    [Fact]
    public async Task Update_RefusesMissingUnknownAndMistypedPolicies()
    {
        var world = await factory.SeedInvoicingWorldAsync("WssInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PutAsJsonAsync(Settings, new { });
        using var unknown = await client.PutAsJsonAsync(Settings, new { conflict_policy = "chaos" });
        using var typed = await client.PutAsJsonAsync(Settings, new { conflict_policy = 5 });
        using var nothing = await client.PutAsJsonAsync(Settings, new { conflict_policy = (string?)null });

        foreach (var response in new[] { empty, unknown, typed, nothing })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            (await response.ReadJsonAsync()).AssertErrors("conflict_policy");
        }
    }

    [Fact]
    public async Task TheSettings_AreGuardedByTheModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WssAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WssDenied", TenantRoles.Member, "deny:wms");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedShow = await denied.GetAtAsync(Settings);
        using var readerShow = await reader.GetAtAsync(Settings);
        using var readerUpdate = await reader.PutAsJsonAsync(Settings, new { conflict_policy = "manual" });
        using var anonymousShow = await anonymous.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousShow.StatusCode);
    }
}
