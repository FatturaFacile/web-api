// <copyright file="AssociationsPrivacyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the processing activities, consents and register (T2-21).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsPrivacyTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Base = "/api/v1/associations/privacy";

    /// <summary>Every route needs a user and the capability; unknown records are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccess()
    {
        var seed = await factory.SeedDeskAsync();
        using var anonymous = factory.CreateHttpsClient();
        using var reader = await factory.CreateBearerClientAsync(seed.Base.Base.World.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        var id = Guid.NewGuid();
        foreach (var route in new[] { $"{Base}/activities", $"{Base}/activities/{id}/notice", $"{Base}/activities/{id}/notice/pdf", $"{Base}/consents", $"{Base}/register", $"{Base}/register/csv", $"{Base}/register/pdf" })
        {
            using var unauthenticated = await anonymous.GetAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            using var forbidden = await reader.GetAsync(route);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in new[] { $"{Base}/activities", $"{Base}/activities/{id}/finalize", $"{Base}/activities/{id}/versions", $"{Base}/consents", $"{Base}/consents/{id}/withdraw" })
        {
            using var forbidden = await reader.PostAsJsonAsync(route, new { });
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        foreach (var route in new[] { $"{Base}/activities/{id}/finalize", $"{Base}/activities/{id}/versions", $"{Base}/consents/{id}/withdraw" })
        {
            using var missing = await owner.PostAsync(route, content: null);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }

        using var notice = await owner.GetAsync($"{Base}/activities/{id}/notice");
        Assert.Equal(HttpStatusCode.NotFound, notice.StatusCode);
        using var update = await owner.PutAsJsonAsync($"{Base}/activities/{id}", new { name = "x" });
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        using var invalid = await owner.PostAsJsonAsync($"{Base}/activities", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var badBasis = await owner.PostAsJsonAsync($"{Base}/activities", Activity("Bad", "whim"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badBasis.StatusCode);
        using var consent = await owner.PostAsJsonAsync($"{Base}/consents", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, consent.StatusCode);
    }

    /// <summary>A draft is edited and finalized, then only a new version changes it; the register lists the version in force.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Activity_IsVersioned()
    {
        var seed = await factory.SeedDeskAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.Base.World.OwnerEmail);
        using var created = await owner.PostAsJsonAsync($"{Base}/activities", Activity("Members register", "contract", "consent"));
        var draft = await created.DataAsync(HttpStatusCode.Created);
        var path = $"{Base}/activities/{draft.GetProperty("id").GetString()}";
        using var early = await owner.PostAsync($"{path}/versions", content: null);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        using var emptied = await owner.PutAsJsonAsync(path, new { purposes = Array.Empty<string>() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptied.StatusCode);
        using var changed = await owner.PutAsJsonAsync(path, new { description = "Register", recipients = new[] { "Federation" } });
        Assert.Equal("Members register", (await changed.DataAsync()).GetProperty("name").GetString());

        using var emptyRegister = await owner.GetAsync($"{Base}/register");
        Assert.Equal(0, (await emptyRegister.DataAsync()).GetProperty("rows").GetArrayLength());
        using var finalized = await owner.PostAsync($"{path}/finalize", content: null);
        Assert.Equal("final", (await finalized.DataAsync()).GetProperty("status").GetString());
        using var frozen = await owner.PutAsJsonAsync(path, new { name = "Other" });
        Assert.Equal(HttpStatusCode.Conflict, frozen.StatusCode);

        using var version = await owner.PostAsync($"{path}/versions", content: null);
        var second = await version.DataAsync(HttpStatusCode.Created);
        Assert.Equal(2, second.GetProperty("version").GetInt32());
        using var another = await owner.PostAsync($"{path}/versions", content: null);
        Assert.Equal(HttpStatusCode.Conflict, another.StatusCode);
        using var replaced = await owner.PostAsync($"{Base}/activities/{second.GetProperty("id").GetString()}/finalize", content: null);
        _ = await replaced.DataAsync();

        using var current = await owner.GetAsync($"{Base}/activities?current=true");
        Assert.Equal(1, (await current.DataAsync()).GetArrayLength());
        using var all = await owner.GetAsync($"{Base}/activities");
        Assert.Equal(2, (await all.DataAsync()).GetArrayLength());

        using var notice = await owner.GetAsync($"{path}/notice");
        var document = await notice.DataAsync();
        Assert.True(document.GetProperty("template").GetBoolean());
        Assert.True(document.GetProperty("sections").GetArrayLength() >= 8);
        using var pdf = await owner.GetAsync($"{path}/notice/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        using var register = await owner.GetAsync($"{Base}/register");
        Assert.Equal(1, (await register.DataAsync()).GetProperty("rows").GetArrayLength());
        using var csv = await owner.GetAsync($"{Base}/register/csv");
        Assert.Contains("Members register", Encoding.UTF8.GetString(await csv.Content.ReadAsByteArrayAsync()), StringComparison.Ordinal);
        using var printed = await owner.GetAsync($"{Base}/register/pdf");
        Assert.Equal("application/pdf", printed.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>A consent needs the consent basis, keeps its proof protected and is withdrawn once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consent_IsRecordedAndWithdrawnOnce()
    {
        var seed = await factory.SeedDeskAsync();
        var world = seed.Base.Base.World;
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await owner.PostAsJsonAsync($"{Base}/activities", Activity("Newsletter", "consent"));
        var activity = (await first.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString();
        using var second = await owner.PostAsJsonAsync($"{Base}/activities", Activity("Accounting", "legal_obligation"));
        var other = (await second.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetString();
        var memberId = seed.Base.Base.AdultId;
        static object Body(string? activityId, Guid member) => new { member_id = member, activity_id = activityId, purpose = "News", method = "paper_form", text_version = "v1", proof = "Signed sheet 7" };

        using var wrongBasis = await owner.PostAsJsonAsync($"{Base}/consents", Body(other, memberId));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongBasis.StatusCode);
        using var unknownMember = await owner.PostAsJsonAsync($"{Base}/consents", Body(activity, Guid.NewGuid()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownMember.StatusCode);
        var key = Guid.NewGuid().ToString();
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{Base}/consents") { Content = JsonContent.Create(Body(activity, memberId)) };
        request.Headers.Add("Idempotency-Key", key);
        using var recorded = await owner.SendAsync(request);
        var consent = await recorded.DataAsync(HttpStatusCode.Created);
        Assert.Equal("Signed sheet 7", consent.GetProperty("proof").GetString());

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var stored = await db.Set<AssociationConsent>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.TenantId == world.Tenant);
            Assert.DoesNotContain("Signed", stored.ProofProtected, StringComparison.Ordinal);
            var replay = await db.Set<IdempotencyRecord>().IgnoreQueryFilters().AsNoTracking().SingleAsync(r => r.Key == key);
            Assert.DoesNotContain("Signed", replay.ResponseBody, StringComparison.Ordinal);
        }

        using var list = await owner.GetAsync($"{Base}/consents?member_id={memberId}");
        Assert.Equal(1, (await list.DataAsync()).GetArrayLength());
        using var none = await owner.GetAsync($"{Base}/consents?activity_id={other}");
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
        var withdraw = $"{Base}/consents/{consent.GetProperty("id").GetString()}/withdraw";
        using var withdrawn = await owner.PostAsync(withdraw, content: null);
        Assert.NotEqual(JsonValueKind.Null, (await withdrawn.DataAsync()).GetProperty("withdrawn_at").ValueKind);
        using var again = await owner.PostAsync(withdraw, content: null);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    private static object Activity(string name, params string[] bases) => new
    {
        name,
        data_subjects = new[] { "Members" },
        data_categories = new[] { "Name", "Email" },
        purposes = new[] { "Membership" },
        legal_bases = bases,
        retention = "Ten years",
    };
}
