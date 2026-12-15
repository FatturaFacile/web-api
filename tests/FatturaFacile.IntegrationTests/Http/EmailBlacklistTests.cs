// <copyright file="EmailBlacklistTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The e-mail suppression list endpoints: add, list, remove, validation, global entries, access and tenant isolation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class EmailBlacklistTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ReportsTestSupport.BlacklistRoute;

    [Fact]
    public async Task Store_CreatesTheEntry_AndReplacesTheReasonForTheSameAddress()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Root, new { email = "  Mario.Rossi@Example.COM ", reason = "manual", notes = "asked by phone" });
        using var replaced = await client.PostAsJsonAsync(Root, new { email = "mario.rossi@example.com", reason = "spam_complaint" });
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var first = await created.ReportDataAsync();
        Assert.Equal("mario.rossi@example.com", first.GetProperty("email").GetString());
        Assert.Equal("manual", first.GetProperty("reason").GetString());
        Assert.Equal("asked by phone", first.GetProperty("notes").GetString());
        Assert.Equal(world.Tenant, first.GetProperty("tenant_id").GetGuid());
        Assert.False(first.GetProperty("is_global").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, replaced.StatusCode);
        var second = await replaced.ReportDataAsync();
        Assert.Equal(first.Id(), second.Id());
        Assert.Equal("spam_complaint", second.GetProperty("reason").GetString());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("notes").ValueKind);
        Assert.Equal(1, (await list.ReportDataAsync()).EnumerateArray().Count(r => !r.GetProperty("is_global").GetBoolean()));
    }

    [Fact]
    public async Task Store_ValidatesItsFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var rules = await client.PostAsJsonAsync(Root, new { email = "not-an-address", reason = "other", notes = new string('n', 1001) });
        using var types = await client.PostAsJsonAsync(Root, new { email = 5, reason = true });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = await empty.ReadJsonAsync();
        required.AssertErrors("email", "reason");
        var errors = await rules.ReadJsonAsync();
        errors.AssertErrors("email", "reason", "notes");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_StoresOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "bl-" + Guid.NewGuid().ToString("N");
        var body = new { email = "once@example.com", reason = "manual" };

        using var first = await client.PostIdempotentAsync(Root, body, key);
        using var replay = await client.PostIdempotentAsync(Root, body, key);
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReportDataAsync()).Id(), (await replay.ReportDataAsync()).Id());
        Assert.Equal(1, (await list.ReportDataAsync()).EnumerateArray().Count(r => !r.GetProperty("is_global").GetBoolean()));
    }

    [Fact]
    public async Task Index_ListsTheCompanyAndTheGlobalEntries_NewestFirst()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlGrid");
        var other = await factory.SeedInvoicingWorldAsync("BlGridOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var foreignEntry = await stranger.PostAsJsonAsync(Root, new { email = "foreign@example.com", reason = "manual" });
        foreach (var email in new[] { "a@example.com", "b@example.com", "c@example.com" })
        {
            using var response = await client.PostAsJsonAsync(Root, new { email, reason = "manual" });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        _ = await factory.AddGlobalBlacklistEntryAsync($"global-{Guid.NewGuid():N}@example.com");

        using var all = await client.GetAtAsync(Root);
        using var paged = await client.GetAtAsync(Root + "?per_page=2&page=2");
        using var values = await client.GetAtAsync(Root + "?grid_values=reason");

        var rows = (await all.ReportDataAsync()).EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.Created, foreignEntry.StatusCode);
        Assert.DoesNotContain(rows, r => string.Equals(r.GetProperty("email").GetString(), "foreign@example.com", StringComparison.Ordinal));
        Assert.Contains(rows, r => r.GetProperty("is_global").GetBoolean() && r.GetProperty("tenant_id").ValueKind == JsonValueKind.Null);
        Assert.Equal(["c@example.com", "b@example.com", "a@example.com"], rows.Where(r => !r.GetProperty("is_global").GetBoolean()).Select(r => r.GetProperty("email").GetString()!));
        var page = await paged.ReadJsonAsync();
        Assert.Equal(2, page.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.True(page.GetProperty("meta").GetProperty("total").GetInt32() >= 4);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesAnEntryOfTheCompany_ButNotAGlobalOrForeignOne()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlDestroy");
        var other = await factory.SeedInvoicingWorldAsync("BlDestroyOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var own = await client.CreateAsync(Root, new { email = "gone@example.com", reason = "manual" });
        var foreign = await stranger.CreateAsync(Root, new { email = "keep@example.com", reason = "manual" });
        var global = await factory.AddGlobalBlacklistEntryAsync($"global-{Guid.NewGuid():N}@example.com");

        using var removed = await client.DeleteAtAsync($"{Root}/{own.Id()}");
        using var again = await client.DeleteAtAsync($"{Root}/{own.Id()}");
        using var foreignRemoval = await client.DeleteAtAsync($"{Root}/{foreign.Id()}");
        using var globalRemoval = await client.DeleteAtAsync($"{Root}/{global}");
        using var unknown = await client.DeleteAtAsync($"{Root}/{Guid.NewGuid()}");
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRemoval.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, globalRemoval.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var remaining = (await list.ReportDataAsync()).EnumerateArray().ToList();
        Assert.DoesNotContain(remaining, r => string.Equals(r.Id(), own.Id(), StringComparison.Ordinal));
        Assert.Contains(remaining, r => r.GetProperty("is_global").GetBoolean());
    }

    [Fact]
    public async Task Access_NeedsTheSystemModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("BlAccess");
        var (_, adminEmail) = await factory.AddMemberAsync(world.Tenant, "BlAdmin", TenantRoles.Admin);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "BlMember", TenantRoles.Member);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var adminAdds = await admin.PostAsJsonAsync(Root, new { email = "admin@example.com", reason = "manual" });
        using var memberRead = await member.GetAtAsync(Root);
        using var memberWrite = await member.PostAsJsonAsync(Root, new { email = "member@example.com", reason = "manual" });
        using var readerRead = await reader.GetAtAsync(Root);
        using var readerWrite = await reader.PostAsJsonAsync(Root, new { email = "reader@example.com", reason = "manual" });
        using var unauthenticated = await anonymous.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, adminAdds.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }
}
