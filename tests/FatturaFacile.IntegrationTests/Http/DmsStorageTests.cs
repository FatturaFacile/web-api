// <copyright file="DmsStorageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The storage quota of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsStorageTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/storage";

    /// <summary>The quota starts at 5 GiB, follows what owners set, counts the vault and goes back to the default with null.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Quota_IsReadAndSet()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsStorageQuota");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        const long GiB5 = 5L * 1024 * 1024 * 1024;

        var initial = (await (await reader.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data");
        _ = await owner.UploadedAsync("Stored", "storage-one");
        using var set = await owner.PutAsJsonAsync(Route, new { quota_bytes = 1000 });
        var custom = (await set.ReadJsonAsync()).GetProperty("data");
        using var again = await owner.PutAsJsonAsync(Route, new { quota_bytes = 2000 });
        var zero = (await (await owner.PutAsJsonAsync(Route, new { quota_bytes = 0 })).ReadJsonAsync()).GetProperty("data");
        using var reset = await owner.PutAsJsonAsync(Route, new { quota_bytes = (long?)null });
        var back = (await reset.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(GiB5, initial.GetProperty("quota_bytes").GetInt64());
        Assert.Equal(0, initial.GetProperty("used_bytes").GetInt64());
        Assert.Equal(GiB5, initial.GetProperty("available_bytes").GetInt64());
        Assert.Equal(0m, initial.GetProperty("used_percent").GetDecimal());
        Assert.True(initial.GetProperty("is_default_quota").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.Equal(1000, custom.GetProperty("quota_bytes").GetInt64());
        Assert.False(custom.GetProperty("is_default_quota").GetBoolean());
        Assert.True(custom.GetProperty("used_bytes").GetInt64() > 0);
        Assert.Equal(1000 - custom.GetProperty("used_bytes").GetInt64(), custom.GetProperty("available_bytes").GetInt64());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(0, zero.GetProperty("quota_bytes").GetInt64());
        Assert.Equal(0, zero.GetProperty("available_bytes").GetInt64());
        Assert.Equal(100m, zero.GetProperty("used_percent").GetDecimal());
        Assert.Equal(GiB5, back.GetProperty("quota_bytes").GetInt64());
        Assert.True(back.GetProperty("is_default_quota").GetBoolean());
    }

    /// <summary>The quota must be sent, whole and not negative; only owners and administrators set it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsStorageRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var missing = await owner.PutAsJsonAsync(Route, new { });
        using var negative = await owner.PutAsJsonAsync(Route, new { quota_bytes = -1 });
        using var fraction = await owner.PutAsJsonAsync(Route, new { quota_bytes = 1.5 });
        using var text = await owner.PutAsJsonAsync(Route, new { quota_bytes = "lots" });
        using var huge = await owner.PutAsJsonAsync(Route, new { quota_bytes = 99_999_999_999_999_999_999m });
        using var asMember = await member.PutAsJsonAsync(Route, new { quota_bytes = 10 });
        using var asReader = await reader.PutAsJsonAsync(Route, new { quota_bytes = 10 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fraction.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, huge.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
    }
}
