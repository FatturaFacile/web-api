// <copyright file="AssociationsProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the records held on one person and of the memberships (T2-17).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsProfileTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Members = "/api/v1/associations/members";

    private const string Memberships = "/api/v1/associations/memberships";

    /// <summary>Every route needs a user and the capability, and unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndUnknownRecords()
    {
        var seed = await factory.SeedDeskAsync();
        var missing = Guid.NewGuid();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        foreach (var name in new[] { "certificates", "documents", "fee-standing", "guardians" })
        {
            var route = $"{Members}/{missing}/{name}";
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            using var notFound = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        }

        using var list = await reader.GetAsync(Memberships);
        Assert.Equal(HttpStatusCode.Forbidden, list.StatusCode);
        using var shown = await owner.GetAsync($"{Memberships}/{missing}");
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        using var activated = await owner.PostAsync($"{Memberships}/{missing}/activate", content: null);
        Assert.Equal(HttpStatusCode.NotFound, activated.StatusCode);
        using var qr = await owner.PostAsync($"{Members}/{missing}/qr", content: null);
        Assert.Equal(HttpStatusCode.NotFound, qr.StatusCode);
        using var badge = await owner.PostAsJsonAsync($"{Members}/{missing}/badges", new { uid = "UID-0001" });
        Assert.Equal(HttpStatusCode.NotFound, badge.StatusCode);
    }

    /// <summary>Badges and QR codes are issued, certificates and documents are stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CredentialsAndFiles_AreStored()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var path = $"{Members}/{seed.Base.Base.AdultId}";

        using var invalid = await owner.PostAsJsonAsync($"{path}/badges", new { uid = "ab", expires_at = "2000-01-01T00:00:00Z" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var badge = await owner.PostAsJsonAsync($"{path}/badges", new { uid = "UID-0002" });
        Assert.Equal("badge", (await badge.DataAsync(HttpStatusCode.Created)).GetProperty("kind").GetString());
        using var again = await owner.PostAsJsonAsync($"{path}/badges", new { uid = "UID-0002" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var qr = await owner.PostAsync($"{path}/qr", content: null);
        Assert.NotEqual(Guid.Empty, (await qr.DataAsync(HttpStatusCode.Created)).GetProperty("credential_id").GetGuid());

        using var empty = new MultipartFormDataContent { { new StringContent("wrong"), "kind" } };
        using var rejected = await owner.PostAsync($"{path}/certificates", empty);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        using var form = new MultipartFormDataContent
        {
            { new StringContent("competitive"), "kind" },
            { new StringContent("2099-01-01"), "expires_on" },
            { new StringContent("Dr. Rossi"), "physician" },
            { new ByteArrayContent("%PDF-1.4"u8.ToArray()), "file", "scan.pdf" },
        };
        using var stored = await owner.PostAsync($"{path}/certificates", form);
        var certificate = await stored.DataAsync(HttpStatusCode.Created);
        Assert.Equal("Dr. Rossi", certificate.GetProperty("physician").GetString());
        Assert.True(certificate.GetProperty("has_file").GetBoolean());
        using var certificates = await owner.GetAsync($"{path}/certificates");
        Assert.NotEqual(0, (await certificates.DataAsync()).GetArrayLength());

        using var upload = new MultipartFormDataContent
        {
            { new StringContent("Statute"), "title" },
            { new StringContent("true"), "visible_to_member" },
            { new ByteArrayContent("%PDF-1.4"u8.ToArray()), "file", "statute.pdf" },
        };
        using var attached = await owner.PostAsync($"{path}/documents", upload);
        Assert.Equal("other", (await attached.DataAsync(HttpStatusCode.Created)).GetProperty("category").GetString());
        using var documents = await owner.GetAsync($"{path}/documents");
        Assert.Equal(3, (await documents.DataAsync()).GetArrayLength());
        using var standing = await owner.GetAsync($"{path}/fee-standing");
        Assert.Equal("green", (await standing.DataAsync()).GetProperty("color").GetString());

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var raw = await db.Database
            .SqlQueryRaw<string>("SELECT physician AS \"Value\" FROM assoc_medical_certificates WHERE physician IS NOT NULL")
            .ToListAsync();
        Assert.DoesNotContain("Dr. Rossi", raw);
    }

    /// <summary>Guardians, registry types and offices are assigned, and memberships are opened and activated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GuardiansOfficesAndMemberships_AreManaged()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var adult = $"{Members}/{seed.Base.Base.AdultId}";
        var minor = $"{Members}/{seed.Base.Base.MinorId}";

        using var notMinor = await owner.PostAsJsonAsync($"{adult}/guardians", new { first_name = "Anna", last_name = "Verdi" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notMinor.StatusCode);
        using var linked = await owner.PostAsJsonAsync($"{minor}/guardians", new { first_name = "Anna", last_name = "Verdi" });
        Assert.False((await linked.DataAsync(HttpStatusCode.Created)).GetProperty("is_primary").GetBoolean());
        using var guardians = await owner.GetAsync($"{minor}/guardians");
        Assert.Equal(2, (await guardians.DataAsync()).GetArrayLength());

        var (yearId, typeId, registryTypeId, officeId) = await SeedCatalogsAsync(seed.Base.Base.World.Tenant);
        using var assigned = await owner.PostAsJsonAsync($"{adult}/registry-types", new { registry_type_id = registryTypeId, notes = "Founder" });
        _ = await assigned.DataAsync(HttpStatusCode.Created);
        using var office = await owner.PostAsJsonAsync($"{adult}/social-roles", new { social_role_id = officeId, valid_from = "2020-01-01" });
        _ = await office.DataAsync(HttpStatusCode.Created);
        using var taken = await owner.PostAsJsonAsync($"{minor}/social-roles", new { social_role_id = officeId, valid_from = "2021-01-01" });
        Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);

        using var unknown = await owner.PostAsJsonAsync(Memberships, new { member_id = Guid.NewGuid(), year_id = yearId, membership_type_id = typeId });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var opened = await owner.PostAsJsonAsync(Memberships, new { member_id = seed.Base.Base.AdultId, year_id = yearId, membership_type_id = typeId });
        var membership = await opened.DataAsync(HttpStatusCode.Created);
        Assert.Equal("pending", membership.GetProperty("status").GetString());
        var path = $"{Memberships}/{membership.GetProperty("id").GetString()}";
        using var activated = await owner.PostAsync($"{path}/activate", content: null);
        var active = await activated.DataAsync();
        Assert.Equal("active", active.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, active.GetProperty("card_number").ValueKind);
        using var shown = await owner.GetAsync(path);
        Assert.Equal(yearId, (await shown.DataAsync()).GetProperty("year").GetProperty("id").GetGuid());
        using var list = await owner.GetAsync($"{Memberships}?member_id={seed.Base.Base.AdultId}&status=active");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
    }

    private async Task<(Guid YearId, Guid TypeId, Guid RegistryTypeId, Guid OfficeId)> SeedCatalogsAsync(Guid tenant)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var year = await db.Set<AssociationYear>().IgnoreQueryFilters().FirstAsync(y => y.TenantId == tenant);
        var type = await db.Set<AssociationMembershipType>().IgnoreQueryFilters().FirstAsync(t => t.TenantId == tenant);
        var office = new AssociationSocialRole { Code = "president", Name = "President", IsSingleHolder = true };
        office.AssignTenant(tenant);
        _ = db.Add(office);
        _ = await db.SaveChangesAsync();
        return (year.Id, type.Id, type.RegistryTypeId!.Value, office.Id);
    }
}
