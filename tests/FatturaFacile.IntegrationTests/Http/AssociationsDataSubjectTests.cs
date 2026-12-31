// <copyright file="AssociationsDataSubjectTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the data subject requests and the letters of appointment (T2-22).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsDataSubjectTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Base = "/api/v1/associations/privacy";

    private const string Requests = Base + "/requests";

    /// <summary>Every route needs a user and the capability; unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedAssociationAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var id = Guid.NewGuid();
        foreach (var route in new[] { Requests, $"{Requests}/{id}/erasure-preview", $"{Requests}/{id}/export", $"{Base}/subjects/{id}/appointment" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in new[] { Requests, $"{Requests}/{id}/complete", $"{Requests}/{id}/extend", $"{Requests}/{id}/reject" })
        {
            using var forbidden = await reader.PostAsJsonAsync(route, new { });
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in new[] { $"{Requests}/{id}/erasure-preview", $"{Requests}/{id}/export", $"{Base}/subjects/{id}/appointment" })
        {
            using var missing = await owner.GetAsync(route);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var complete = await owner.PostAsJsonAsync($"{Requests}/{id}/complete", new { outcome = "Done" });
        Assert.Equal(HttpStatusCode.NotFound, complete.StatusCode);
        using var extend = await owner.PostAsJsonAsync($"{Requests}/{id}/extend", new { reason = "Many requests" });
        Assert.Equal(HttpStatusCode.NotFound, extend.StatusCode);
        using var reject = await owner.PostAsJsonAsync($"{Requests}/{id}/reject", new { outcome = "No" });
        Assert.Equal(HttpStatusCode.NotFound, reject.StatusCode);
        using var invalid = await owner.PostAsJsonAsync(Requests, new { kind = "whim" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var unknown = await owner.PostAsJsonAsync(Requests, new { kind = "access", requester_name = "A", member_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        using var future = await owner.PostAsJsonAsync(Requests, new { kind = "access", requester_name = "A", received_at = DateTimeOffset.UtcNow.AddDays(2) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
    }

    /// <summary>A request is due in a month, is extended once and is closed once; the late ones are listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Request_IsExtendedOnceAndClosedOnce()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        var receivedAt = DateTimeOffset.UtcNow.AddMonths(-3);
        using var created = await owner.PostAsJsonAsync(Requests, new { kind = "objection", requester_name = "Mario Rossi", requester_contact = "mario@example.com", details = "Stop the newsletter", received_at = receivedAt });
        var late = await created.DataAsync(HttpStatusCode.Created);
        Assert.Equal("received", late.GetProperty("status").GetString());
        Assert.Equal("Mario Rossi", late.GetProperty("requester_name").GetString());
        Assert.Equal(DateOnly.FromDateTime(receivedAt.UtcDateTime).AddMonths(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), late.GetProperty("due_on").GetString());
        var path = $"{Requests}/{late.GetProperty("id").GetString()}";

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var stored = await db.Set<AssociationDataSubjectRequest>().IgnoreQueryFilters().AsNoTracking().SingleAsync(r => r.TenantId == seed.World.Tenant);
            Assert.DoesNotContain("Mario", stored.RequesterNameProtected, StringComparison.Ordinal);
        }

        using var overdue = await owner.GetAsync($"{Requests}?overdue=true");
        Assert.Equal(1, (await overdue.DataAsync()).GetArrayLength());
        using var received = await owner.GetAsync($"{Requests}?status=received");
        Assert.Equal(1, (await received.DataAsync()).GetArrayLength());
        using var completed = await owner.GetAsync($"{Requests}?status=completed");
        Assert.Equal(0, (await completed.DataAsync()).GetArrayLength());

        using var noReason = await owner.PostAsJsonAsync($"{path}/extend", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        using var extended = await owner.PostAsJsonAsync($"{path}/extend", new { reason = "Complex request" });
        var data = await extended.DataAsync();
        Assert.Equal("extended", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("extended_due_on").ValueKind);
        using var twice = await owner.PostAsJsonAsync($"{path}/extend", new { reason = "Again" });
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);

        using var noOutcome = await owner.PostAsJsonAsync($"{path}/reject", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noOutcome.StatusCode);
        using var rejected = await owner.PostAsJsonAsync($"{path}/reject", new { outcome = "Manifestly unfounded" });
        var closed = await rejected.DataAsync();
        Assert.Equal("rejected", closed.GetProperty("status").GetString());
        Assert.Equal("Manifestly unfounded", closed.GetProperty("outcome").GetString());
        using var again = await owner.PostAsJsonAsync($"{path}/complete", new { outcome = "Done" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        using var none = await owner.GetAsync($"{Requests}?overdue=1");
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
    }

    /// <summary>A request about a person needs the person; a restriction marks it and an export is logged.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Request_ExportsAndRestrictsThePerson()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);

        using var orphan = await owner.PostAsJsonAsync(Requests, new { kind = "restriction", requester_name = "Somebody" });
        var orphanPath = $"{Requests}/{(await orphan.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var needsMember = await owner.PostAsJsonAsync($"{orphanPath}/complete", new { outcome = "Done" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, needsMember.StatusCode);
        using var noData = await owner.GetAsync($"{orphanPath}/export");
        Assert.Equal(HttpStatusCode.NotFound, noData.StatusCode);
        using var noHolds = await owner.GetAsync($"{orphanPath}/erasure-preview");
        Assert.Equal(0, (await noHolds.DataAsync()).GetProperty("kept").GetArrayLength());

        using var created = await owner.PostAsJsonAsync(Requests, new { kind = "portability", requester_name = "Giulia", member_id = seed.AdultId });
        var portability = $"{Requests}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var export = await owner.GetAsync($"{portability}/export");
        var data = await export.DataAsync();
        Assert.Equal("Giulia", data.GetProperty("person").GetProperty("first_name").GetString());
        Assert.Equal(1, data.GetProperty("fees").GetArrayLength());

        using var restriction = await owner.PostAsJsonAsync(Requests, new { kind = "restriction", requester_name = "Giulia", member_id = seed.AdultId });
        var restrictionPath = $"{Requests}/{(await restriction.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var completed = await owner.PostAsJsonAsync($"{restrictionPath}/complete", new { outcome = "Restricted" });
        Assert.Equal("completed", (await completed.DataAsync()).GetProperty("status").GetString());

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var member = await db.Set<AssociationMember>().IgnoreQueryFilters().AsNoTracking().SingleAsync(m => m.Id == seed.AdultId);
        Assert.NotNull(member.ProcessingRestrictedAt);
        var subject = seed.AdultId.ToString();
        Assert.True(await db.Set<PrivacySensitiveAccessLog>().IgnoreQueryFilters().AnyAsync(l => l.SubjectId == subject && l.Action == "portability_export"));
    }

    /// <summary>Without records to keep, an erasure removes the data and anonymizes the identity.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Erasure_WithoutHolds_AnonymizesThePerson()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Requests, new { kind = "erasure", requester_name = "Giulia", member_id = seed.AdultId });
        var path = $"{Requests}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";

        using var completed = await owner.PostAsJsonAsync($"{path}/complete", new { outcome = "Erased" });

        var report = (await completed.DataAsync()).GetProperty("erasure_report");
        Assert.Equal("full", report.GetProperty("mode").GetString());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var member = await db.Set<AssociationMember>().IgnoreQueryFilters().AsNoTracking().SingleAsync(m => m.Id == seed.AdultId);
        Assert.NotNull(member.ErasedAt);
        Assert.Null(member.BirthDateProtected);
        Assert.Equal("ceased", member.Status);
        Assert.False(await db.Set<AssociationMemberDocument>().IgnoreQueryFilters().AnyAsync(d => d.MemberId == seed.AdultId && d.DeletedAt == null));
    }

    /// <summary>A person still in the members book is only partly erased, and the report says what is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Erasure_WithHolds_KeepsTheIdentity()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        using var created = await owner.PostAsJsonAsync(Requests, new { kind = "erasure", requester_name = "Giulia", member_id = seed.Base.AdultId });
        var path = $"{Requests}/{(await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString()}";
        using var preview = await owner.GetAsync($"{path}/erasure-preview");
        Assert.Contains((await preview.DataAsync()).GetProperty("kept").EnumerateArray(), hold => string.Equals(hold.GetProperty("record").GetString(), "members_book", StringComparison.Ordinal));

        using var completed = await owner.PostAsJsonAsync($"{path}/complete", new { outcome = "Partly erased" });

        Assert.Equal("partial", (await completed.DataAsync()).GetProperty("erasure_report").GetProperty("mode").GetString());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var member = await db.Set<AssociationMember>().IgnoreQueryFilters().AsNoTracking().SingleAsync(m => m.Id == seed.Base.AdultId);
        Assert.Null(member.ErasedAt);
        Assert.NotNull(member.ProcessingRestrictedAt);
        Assert.NotNull(member.BirthDateProtected);
    }

    /// <summary>A processor gets a letter of appointment, the controller does not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Appointment_IsPrintedOnlyForAppointableRoles()
    {
        var seed = await factory.SeedAssociationAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.World.OwnerEmail);
        Guid processor;
        Guid controller;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();
            var appointed = new AssociationPrivacySubject { Role = "processor", NameProtected = protector.Protect("Cloud provider"), Scope = "Hosting" };
            var holder = new AssociationPrivacySubject { Role = "controller", NameProtected = protector.Protect("The club") };
            appointed.AssignTenant(seed.World.Tenant);
            holder.AssignTenant(seed.World.Tenant);
            _ = db.Add(appointed);
            _ = db.Add(holder);
            _ = await db.SaveChangesAsync();
            (processor, controller) = (appointed.Id, holder.Id);
        }

        using var letter = await owner.GetAsync($"{Base}/subjects/{processor}/appointment");
        Assert.Equal("application/pdf", letter.Content.Headers.ContentType?.MediaType);
        using var refused = await owner.GetAsync($"{Base}/subjects/{controller}/appointment");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
    }
}
