// <copyright file="AssociationsMemberDirectoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the member directory and the household (T2-21).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsMemberDirectoryTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Base = "/api/v1/associations/nonprofit";

    /// <summary>The routes need a user and the capability; an unknown person is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var id = Guid.NewGuid();
        using var unauthenticated = await anonymous.GetAsync($"{Base}/member-directory");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        using var forbidden = await reader.GetAsync($"{Base}/member-directory");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var household = await reader.PutAsJsonAsync($"{Base}/members/{id}/household", new { });
        Assert.Equal(HttpStatusCode.Forbidden, household.StatusCode);
        using var missing = await owner.PutAsJsonAsync($"{Base}/members/{id}/household", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The household is linked and the directory filters by it, by voting right and by dues.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Directory_ShowsHouseholdAndDues()
    {
        var seed = await factory.SeedDeskAsync();
        var tenant = seed.Base.Base.World.Tenant;
        var adult = seed.Base.Base.AdultId;
        Guid familyId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var family = new AssociationFamily { Name = "Bianchi" };
            family.AssignTenant(tenant);
            _ = db.Add(family);
            _ = await db.SaveChangesAsync();
            familyId = family.Id;
        }

        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var path = $"{Base}/members/{adult}/household";
        using var unknown = await owner.PutAsJsonAsync(path, new { family_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var nothing = await owner.PutAsJsonAsync(path, new { is_household_head = (bool?)null });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        using var linked = await owner.PutAsJsonAsync(path, new { family_id = familyId, is_household_head = true, voting_rights = false });
        Assert.True((await linked.DataAsync()).GetProperty("is_household_head").GetBoolean());
        using var kept = await owner.PutAsJsonAsync(path, new { voting_rights = true });
        Assert.Equal(familyId.ToString(), (await kept.DataAsync()).GetProperty("family_id").GetString());

        using var home = await owner.GetAsync($"{Base}/member-directory?family_id={familyId}");
        var row = (await home.DataAsync())[0];
        Assert.Equal("Bianchi", row.GetProperty("household").GetProperty("name").GetString());
        Assert.True(row.GetProperty("voting_rights").GetBoolean());
        Assert.Equal("settled", row.GetProperty("dues").GetString());
        Assert.False(row.TryGetProperty("tax_code", out _));
        using var settled = await owner.GetAsync($"{Base}/member-directory?dues=settled&voting_rights=1&search=giulia");
        Assert.Equal(1, (await settled.DataAsync()).GetArrayLength());
        using var overdue = await owner.GetAsync($"{Base}/member-directory?dues=overdue");
        Assert.Equal(0, (await overdue.DataAsync()).GetArrayLength());
        using var cleared = await owner.PutAsJsonAsync(path, new { family_id = (Guid?)null });
        Assert.Equal(JsonValueKind.Null, (await cleared.DataAsync()).GetProperty("family_id").ValueKind);
    }
}
