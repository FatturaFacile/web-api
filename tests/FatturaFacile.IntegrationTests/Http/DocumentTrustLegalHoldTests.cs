// <copyright file="DocumentTrustLegalHoldTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Placing and releasing the legal hold of a preservation package over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustLegalHoldTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation-packages";
    private const string Proposals = DocumentTrustTestSupport.Root + "/preservation-disposal-proposals";

    /// <summary>An owner holds a package, the hold keeps it from being disposed of, and releasing it frees the package.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Hold_BlocksTheDisposalUntilItIsReleased()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustHold");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Due", DocumentTrustTestSupport.Today.AddDays(-1));

        using var placed = await owner.PostAsJsonAsync($"{Route}/{package}/legal-hold", new { reason = "  Tax audit  " });
        using var blocked = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var shown = (await (await owner.GetAtAsync($"{Route}/{package}")).ReadJsonAsync()).GetProperty("data");
        using var released = await owner.DeleteAtAsync($"{Route}/{package}/legal-hold");
        using var again = await owner.DeleteAtAsync($"{Route}/{package}/legal-hold");
        using var allowed = await owner.PostAsJsonAsync(Proposals, new { package_id = package });
        var hold = (await placed.ReadJsonAsync()).GetProperty("data");
        var stored = Assert.Single(await factory.StoredHoldsAsync(package));

        Assert.Equal(HttpStatusCode.Created, placed.StatusCode);
        Assert.Equal("Tax audit", hold.GetProperty("reason").GetString());
        Assert.Equal(package, hold.GetProperty("package_id").GetGuid());
        Assert.Equal(world.Owner, hold.GetProperty("placed_by").GetGuid());
        Assert.Equal(JsonValueKind.String, hold.GetProperty("placed_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, hold.GetProperty("released_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal("preservation_disposal_legal_hold", (await blocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True(shown.GetProperty("on_legal_hold").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.True((await released.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetBoolean());
        Assert.False((await again.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
        Assert.NotNull(stored.ReleasedAt);
        Assert.Equal(world.Owner, stored.ReleasedBy);
    }

    /// <summary>A hold needs a reason, a package that was not disposed of and is not held, and an owner or an administrator.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Place_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustHoldRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (_, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "hold");
        using var administrator = await factory.CreateBearerClientAsync(adminEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Package", DocumentTrustTestSupport.Today.AddYears(1));
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        var disposed = await factory.SeedPackageAsync(world.Tenant, "Disposed", DocumentTrustTestSupport.Today.AddYears(-1), PreservationPackageStatuses.Disposed);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        var bad = new object[]
        {
            new { },
            new { reason = " " },
            new { reason = new string('r', 501) },
            new { reason = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync($"{Route}/{package}/legal-hold", body);
            statuses.Add(response.StatusCode);
        }

        using var byAdmin = await administrator.PostAsJsonAsync($"{Route}/{package}/legal-hold", new { reason = new string('r', 500) });
        using var twice = await owner.PostAsJsonAsync($"{Route}/{package}/legal-hold", new { reason = "Again" });
        using var onOpen = await owner.PostAsJsonAsync($"{Route}/{open}/legal-hold", new { reason = "Draft" });
        using var onDisposed = await owner.PostAsJsonAsync($"{Route}/{disposed}/legal-hold", new { reason = "Late" });
        using var other = await owner.PostAsJsonAsync($"{Route}/{foreign}/legal-hold", new { reason = "Nope" });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/legal-hold", new { reason = "Nope" });
        using var readOnly = await reader.PostAsJsonAsync($"{Route}/{open}/legal-hold", new { reason = "Nope" });
        using var denied = await member.PostAsJsonAsync($"{Route}/{open}/legal-hold", new { reason = "Nope" });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Route}/{open}/legal-hold", new { reason = "Nope" });

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.Created, byAdmin.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal("preservation_hold_active", (await twice.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, onOpen.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, onDisposed.StatusCode);
        Assert.Equal("preservation_package_disposed", (await onDisposed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>Releasing needs an owner or an administrator and a package of the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Release_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustHoldRelease");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var (adminId, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "release");
        using var administrator = await factory.CreateBearerClientAsync(adminEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Held", DocumentTrustTestSupport.Today.AddYears(1));
        var plain = await factory.SeedPackageAsync(world.Tenant, "Plain", DocumentTrustTestSupport.Today.AddYears(1));
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        await factory.SeedHoldAsync(world.Tenant, package);

        using var readOnly = await reader.DeleteAtAsync($"{Route}/{package}/legal-hold");
        using var denied = await member.DeleteAtAsync($"{Route}/{package}/legal-hold");
        using var other = await owner.DeleteAtAsync($"{Route}/{foreign}/legal-hold");
        using var missing = await owner.DeleteAtAsync($"{Route}/{Guid.NewGuid()}/legal-hold");
        using var notHeld = await owner.DeleteAtAsync($"{Route}/{plain}/legal-hold");
        using var released = await administrator.DeleteAtAsync($"{Route}/{package}/legal-hold");
        var stored = Assert.Single(await factory.StoredHoldsAsync(package));

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.False((await notHeld.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetBoolean());
        Assert.True((await released.ReadJsonAsync()).GetProperty("data").GetProperty("released").GetBoolean());
        Assert.Equal(adminId, stored.ReleasedBy);
    }
}
