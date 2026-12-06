// <copyright file="PrivacyRetentionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyRetentionTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    [Fact]
    public async Task Index_IsEmptyUntilTheDefaultsAreSeeded()
    {
        var world = await factory.SeedPrivacyWorldAsync("retention-index");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var before = await client.GetAtAsync(PrivacyTestSupport.Retention);
        var seeded = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");
        using var after = await client.GetAtAsync(PrivacyTestSupport.Retention);
        var afterBody = await after.ReadJsonAsync();

        Assert.Empty((await before.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True(seeded.GetProperty("rules_created").GetInt32() > 0);
        Assert.Equal(seeded.GetProperty("rules_created").GetInt32(), afterBody.GetProperty("data").GetArrayLength());
        Assert.Equal(0, afterBody.GetProperty("meta").GetProperty("recent_runs").GetArrayLength());
    }

    [Fact]
    public async Task RunNow_LogsADryRun_AndTheRunsAreListed()
    {
        var world = await factory.SeedPrivacyWorldAsync("retention-run");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");

        using var dry = await client.PostAsJsonAsync($"{PrivacyTestSupport.Retention}/run-now?dry_run=true", new { });
        using var real = await client.PostAsJsonAsync($"{PrivacyTestSupport.Retention}/run-now", new { });
        using var runs = await client.GetAtAsync($"{PrivacyTestSupport.Retention}/runs?per_page=1");
        using var overview = await client.GetAtAsync(PrivacyTestSupport.Retention);
        var runsBody = await runs.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, dry.StatusCode);
        Assert.True((await dry.ReadJsonAsync()).GetProperty("data").GetProperty("dry_run").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, real.StatusCode);
        Assert.False((await real.ReadJsonAsync()).GetProperty("data").GetProperty("dry_run").GetBoolean());
        Assert.Equal(2, runsBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, runsBody.GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await overview.ReadJsonAsync()).GetProperty("meta").GetProperty("recent_runs").GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesAnEditableRule_AndRefusesALockedOne()
    {
        var world = await factory.SeedPrivacyWorldAsync("retention-update");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");
        var rules = (await (await client.GetAtAsync(PrivacyTestSupport.Retention)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var locked = rules.First(r => r.GetProperty("is_statutory_locked").GetBoolean()).Id();
        var editable = rules.First(r => !r.GetProperty("is_statutory_locked").GetBoolean()).Id();

        using var updated = await client.PutJsonAsync($"{PrivacyTestSupport.Retention}/{editable}", new { retention_days = 999, is_enabled = false, legal_basis_note = "Reviewed" });
        using var lockedChange = await client.PutJsonAsync($"{PrivacyTestSupport.Retention}/{locked}", new { retention_days = 5 });
        using var lockedToggle = await client.PutJsonAsync($"{PrivacyTestSupport.Retention}/{locked}", new { is_enabled = false });
        var data = (await updated.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal((999, false, "Reviewed"), (data.GetProperty("retention_days").GetInt32(), data.GetProperty("is_enabled").GetBoolean(), data.GetProperty("legal_basis_note").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedChange.StatusCode);
        Assert.Equal("retention_rule_locked", (await lockedChange.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, lockedToggle.StatusCode);
    }

    [Fact]
    public async Task Update_WithInvalidValues_OrAnUnknownRule_IsRejected()
    {
        var world = await factory.SeedPrivacyWorldAsync("retention-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");
        var editable = (await (await client.GetAtAsync(PrivacyTestSupport.Retention)).ReadJsonAsync()).GetProperty("data").EnumerateArray().First(r => !r.GetProperty("is_statutory_locked").GetBoolean()).Id();

        using var invalid = await client.PutJsonAsync($"{PrivacyTestSupport.Retention}/{editable}", new { retention_days = 0, action_on_expiry = "burn" });
        using var unknown = await client.PutJsonAsync($"{PrivacyTestSupport.Retention}/{Guid.CreateVersion7()}", new { retention_days = 10 });
        var body = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(body.HasError("retention_days"));
        Assert.True(body.HasError("action_on_expiry"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Rules_AndRuns_OfAnotherTenant_AreInvisible()
    {
        var world = await factory.SeedPrivacyWorldAsync("retention-tenancy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await stranger.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");
        using var strangerRun = await stranger.PostAsJsonAsync($"{PrivacyTestSupport.Retention}/run-now", new { });
        var foreignRule = (await (await stranger.GetAtAsync(PrivacyTestSupport.Retention)).ReadJsonAsync()).GetProperty("data")[0].Id();

        using var index = await owner.GetAtAsync(PrivacyTestSupport.Retention);
        using var runs = await owner.GetAtAsync($"{PrivacyTestSupport.Retention}/runs");
        using var update = await owner.PutJsonAsync($"{PrivacyTestSupport.Retention}/{foreignRule}", new { is_enabled = false });

        Assert.Empty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await runs.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
    }
}
