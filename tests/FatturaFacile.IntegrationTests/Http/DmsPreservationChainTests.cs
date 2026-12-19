// <copyright file="DmsPreservationChainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The preservation chain of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsPreservationChainTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/preservation-chain";

    /// <summary>With no preservation module the chain is empty, readers see it, and anchoring finds nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EmptyChain_HasNothingToAnchor()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsChainEmpty");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var list = (await (await reader.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data");
        var status = (await (await reader.GetAtAsync(Route + "/status")).ReadJsonAsync()).GetProperty("data");
        var verify = (await (await reader.GetAtAsync(Route + "/verify")).ReadJsonAsync()).GetProperty("data");
        using var anchor = await owner.PostAsJsonAsync(Route + "/anchor", new { });

        Assert.Empty(list.EnumerateArray());
        Assert.Equal(0, status.GetProperty("links").GetInt32());
        Assert.Equal(0, status.GetProperty("head_sequence").GetInt32());
        Assert.Equal(new string('0', 64), status.GetProperty("head_hash").GetString());
        Assert.Equal(JsonValueKind.Null, status.GetProperty("last_anchored_at").ValueKind);
        Assert.Equal(0, status.GetProperty("pending_packages").GetInt32());
        Assert.True(status.GetProperty("is_intact").GetBoolean());
        Assert.True(verify.GetProperty("valid").GetBoolean());
        Assert.Equal(0, verify.GetProperty("links_checked").GetInt32());
        Assert.Equal(HttpStatusCode.OK, anchor.StatusCode);
        Assert.Empty((await anchor.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    /// <summary>Closed packages are anchored oldest first, each link sealing the one before, and are not anchored twice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Anchor_ChainsTheClosedPackages()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsChainAnchor");
        var source = new StubPreservationPackageSource();
        var older = new DmsClosedPackage(Guid.NewGuid(), "hash-older", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var newer = new DmsClosedPackage(Guid.NewGuid(), "hash-newer", new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        source.Packages.Add(newer);
        source.Packages.Add(older);
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<IDmsPreservationPackageSource>(source)));
        using var owner = await host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }).AuthorizeAsync(world.OwnerEmail);
        using var member = await host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }).AuthorizeAsync(world.MemberEmail);

        var before = (await (await owner.GetAtAsync(Route + "/status")).ReadJsonAsync()).GetProperty("data");
        using var denied = await member.PostAsJsonAsync(Route + "/anchor", new { });
        using var anchor = await owner.PostAsJsonAsync(Route + "/anchor", new { });
        var added = (await anchor.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var second = await owner.PostAsJsonAsync(Route + "/anchor", new { });
        var extra = new DmsClosedPackage(Guid.NewGuid(), "hash-extra", new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        source.Packages.Add(extra);
        var waiting = (await (await owner.GetAtAsync(Route + "/status")).ReadJsonAsync()).GetProperty("data");
        using var third = await owner.PostAsJsonAsync(Route + "/anchor", new { });
        var list = (await (await owner.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var status = (await (await owner.GetAtAsync(Route + "/status")).ReadJsonAsync()).GetProperty("data");
        var verify = (await (await owner.GetAtAsync(Route + "/verify")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(2, before.GetProperty("pending_packages").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal([older.Id, newer.Id], added.Select(l => l.GetProperty("package_id").GetGuid()));
        Assert.Equal([1, 2], added.Select(l => l.GetProperty("sequence").GetInt32()));
        Assert.Equal(new string('0', 64), added[0].GetProperty("previous_link_hash").GetString());
        Assert.Equal(added[0].GetProperty("link_hash").GetString(), added[1].GetProperty("previous_link_hash").GetString());
        Assert.Equal("hash-older", added[0].GetProperty("package_hash").GetString());
        Assert.Equal(DmsPreservationChain.ComputeHash(1, older.Id, "hash-older", new string('0', 64)), added[0].GetProperty("link_hash").GetString());
        Assert.Equal(world.Owner, added[0].GetProperty("anchored_by").GetGuid());
        Assert.NotEqual(JsonValueKind.Null, added[0].GetProperty("created_at").ValueKind);
        Assert.Empty((await second.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(1, waiting.GetProperty("pending_packages").GetInt32());
        Assert.Equal(extra.Id, (await third.ReadJsonAsync()).GetProperty("data")[0].GetProperty("package_id").GetGuid());
        Assert.Equal([1, 2, 3], list.Select(l => l.GetProperty("sequence").GetInt32()));
        Assert.Equal(3, status.GetProperty("links").GetInt32());
        Assert.Equal(3, status.GetProperty("head_sequence").GetInt32());
        Assert.Equal(list[2].GetProperty("link_hash").GetString(), status.GetProperty("head_hash").GetString());
        Assert.Equal(0, status.GetProperty("pending_packages").GetInt32());
        Assert.True(status.GetProperty("is_intact").GetBoolean());
        Assert.True(verify.GetProperty("valid").GetBoolean());
        Assert.Equal(3, verify.GetProperty("links_checked").GetInt32());
        Assert.Equal(JsonValueKind.Null, verify.GetProperty("broken_at_sequence").ValueKind);
    }

    /// <summary>Verification stops at the first link that was forged, reordered or whose package changed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Verify_FindsTheBrokenLink()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsChainVerify");
        var source = new StubPreservationPackageSource();
        await using var host = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<IDmsPreservationPackageSource>(source)));
        using var owner = await host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }).AuthorizeAsync(world.OwnerEmail);
        var genesis = new string('0', 64);
        var first = await factory.SeedLinkAsync(world.Tenant, 1, genesis);
        var second = await factory.SeedLinkAsync(world.Tenant, 2, first);
        _ = await factory.SeedLinkAsync(world.Tenant, 3, second);

        var intact = await VerifyAsync(owner);
        await factory.TamperAsync(world.Tenant, 3, l => l.PackageHash = "forged");
        var linkHash = await VerifyAsync(owner);
        await factory.TamperAsync(world.Tenant, 3, l => l.PackageHash = "abc");
        await factory.TamperAsync(world.Tenant, 2, l => l.PreviousLinkHash = "f".PadRight(64, 'f'));
        var previous = await VerifyAsync(owner);
        await factory.TamperAsync(world.Tenant, 2, l => l.PreviousLinkHash = first);
        await factory.TamperAsync(world.Tenant, 2, l => l.Sequence = 5);
        var gap = await VerifyAsync(owner);
        await factory.TamperAsync(world.Tenant, 5, l => l.Sequence = 2);
        var packageId = await factory.InGlobalScopeAsync(async db =>
            (await db.Set<DmsPreservationChainLink>().IgnoreQueryFilters().SingleAsync(l => EF.Property<Guid?>(l, "TenantId") == world.Tenant && l.Sequence == 1)).PackageId);
        source.Packages.Add(new DmsClosedPackage(packageId, "changed-after-the-fact", DateTime.UtcNow));
        var changed = await VerifyAsync(owner);
        var status = (await (await owner.GetAtAsync(Route + "/status")).ReadJsonAsync()).GetProperty("data");

        Assert.True(intact.GetProperty("valid").GetBoolean());
        Assert.Equal(3, intact.GetProperty("links_checked").GetInt32());
        Assert.False(linkHash.GetProperty("valid").GetBoolean());
        Assert.Equal(3, linkHash.GetProperty("broken_at_sequence").GetInt32());
        Assert.Equal("link_hash_mismatch", linkHash.GetProperty("reason").GetString());
        Assert.Equal(3, linkHash.GetProperty("links_checked").GetInt32());
        Assert.Equal("previous_hash_mismatch", previous.GetProperty("reason").GetString());
        Assert.Equal(2, previous.GetProperty("broken_at_sequence").GetInt32());
        Assert.Equal("sequence_gap", gap.GetProperty("reason").GetString());
        Assert.Equal("package_changed", changed.GetProperty("reason").GetString());
        Assert.Equal(1, changed.GetProperty("broken_at_sequence").GetInt32());
        Assert.False(status.GetProperty("is_intact").GetBoolean());
    }

    private static async Task<JsonElement> VerifyAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(Route + "/verify");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
