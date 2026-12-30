// <copyright file="PrivacyComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyComplianceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/settings/privacy";

    [Fact]
    public async Task Endpoints_RequireAuthenticationAndTheSystemModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);

        foreach (var path in new[] { "breaches", "data-subject-requests", "settings", "data-map", "retention-policies", "processing-activities", "subprocessors", "sensitive-access-logs" })
        {
            using var unauthenticated = await anonymous.GetAsync(new Uri($"{Base}/{path}", UriKind.Relative));
            using var forbidden = await denied.GetAsync(new Uri($"{Base}/{path}", UriKind.Relative));

            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }
    }

    [Fact]
    public async Task Breach_FollowsTheWholeWorkflow()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync($"{Base}/breaches", new { title = "Lost laptop", severity = "high", discovered_at = DateTime.UtcNow.AddHours(-2), affected_records_count = 5, data_categories = new[] { "email" } });
        var breach = (await created.ReadJsonAsync()).GetProperty("data");
        var id = breach.GetProperty("id").GetString();

        using var contained = await client.PostAsJsonAsync($"{Base}/breaches/{id}/contain", new { measures = "wiped" });
        using var again = await client.PostAsJsonAsync($"{Base}/breaches/{id}/contain", new { measures = "wiped" });
        using var early = await client.PostAsJsonAsync($"{Base}/breaches/{id}/close", new { });
        using var notified = await client.PostAsJsonAsync($"{Base}/breaches/{id}/notify-authority", new { regulation = "nLPD" });
        using var subjects = await client.PostAsJsonAsync($"{Base}/breaches/{id}/notify-subjects", new { });
        using var closed = await client.PostAsJsonAsync($"{Base}/breaches/{id}/close", new { });
        using var shown = await client.GetAsync(new Uri($"{Base}/breaches/{id}", UriKind.Relative));
        using var list = await client.GetAsync(new Uri($"{Base}/breaches", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contained.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, notified.StatusCode);
        Assert.Equal(HttpStatusCode.OK, subjects.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal("closed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
    }

    [Fact]
    public async Task Breach_ValidatesPayloadsAndIsolatesTenants()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        using var stranger = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ForeignEmail);

        using var invalid = await client.PostAsJsonAsync($"{Base}/breaches", new { title = string.Empty, severity = "nope" });
        using var created = await client.PostAsJsonAsync($"{Base}/breaches", new { title = "Mine", severity = "low", discovered_at = DateTime.UtcNow.AddHours(-1), data_categories = new[] { "email" } });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var foreign = await stranger.GetAsync(new Uri($"{Base}/breaches/{id}", UriKind.Relative));
        using var foreignClose = await stranger.PostAsJsonAsync($"{Base}/breaches/{id}/close", new { });
        using var missing = await client.GetAsync(new Uri($"{Base}/breaches/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignClose.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task NotificationNotRequired_RequiresAReason()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync($"{Base}/breaches", new { title = "Mail", severity = "medium", discovered_at = DateTime.UtcNow.AddHours(-1), data_categories = new[] { "email" } });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        using var invalid = await client.PostAsJsonAsync($"{Base}/breaches/{id}/notification-not-required", new { });
        using var valid = await client.PostAsJsonAsync($"{Base}/breaches/{id}/notification-not-required", new { reason = "encrypted" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
    }

    [Fact]
    public async Task Breach_ReplaysTheSameIdempotencyKey()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        // A replay repeats the payload byte for byte: another instant would be another request under the same key
        var breach = new { title = "Replay", severity = "low", discovered_at = DateTime.UtcNow.AddHours(-1), data_categories = new[] { "email" } };
        using var first = await PostWithKeyAsync(client, key, breach);
        using var second = await PostWithKeyAsync(client, key, breach);
        using var list = await client.GetAsync(new Uri($"{Base}/breaches", UriKind.Relative));
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        var secondId = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(firstId, secondId);
        Assert.True(second.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
    }

    [Fact]
    public async Task DataSubjectRequest_RunsTheWorkflowAndExports()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var contact = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Subject SA" });
        var contactId = contact.GetProperty("id").GetString();

        using var created = await client.PostAsJsonAsync($"{Base}/data-subject-requests", new { request_type = "access", subject_type = "contact", subject_id = contactId });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var startEarly = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{id}/start", new { });
        using var verified = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{id}/verify-identity", new { method = "passport" });
        using var started = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{id}/start", new { });
        using var extended = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{id}/extend", new { days = 10, reason = "complex" });
        using var export = await client.GetAsync(new Uri($"{Base}/data-subject-requests/{id}/export", UriKind.Relative));
        using var completed = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{id}/complete", new { response_summary = "sent" });
        using var shown = await client.GetAsync(new Uri($"{Base}/data-subject-requests/{id}", UriKind.Relative));
        using var list = await client.GetAsync(new Uri($"{Base}/data-subject-requests", UriKind.Relative));
        using var portability = await client.GetAsync(new Uri($"{Base}/portability/contact/{contactId}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, startEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.Equal(HttpStatusCode.OK, extended.StatusCode);
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("application/zip", export.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.OK, completed.StatusCode);
        Assert.Equal("completed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, portability.StatusCode);
    }

    [Fact]
    public async Task DataSubjectRequest_RejectAndErasure()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var contact = await client.CreateContactAsync(new { type = "lead", country = "CH", company_name = "Erase SA" });
        var contactId = contact.GetProperty("id").GetString();

        using var access = await client.PostAsJsonAsync($"{Base}/data-subject-requests", new { request_type = "access", subject_type = "contact", subject_id = contactId });
        var accessId = (await access.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var noReason = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{accessId}/reject", new { });
        using var rejected = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{accessId}/reject", new { reason = "unfounded" });
        using var wrongType = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{accessId}/execute-erasure", new { });

        using var erasure = await client.PostAsJsonAsync($"{Base}/data-subject-requests", new { request_type = "erasure", subject_type = "contact", subject_id = contactId });
        var erasureId = (await erasure.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var executed = await client.PostAsJsonAsync($"{Base}/data-subject-requests/{erasureId}/execute-erasure", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, executed.StatusCode);
    }

    [Fact]
    public async Task DataSubjectRequest_ValidatesAndIsolatesTenants()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        using var stranger = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ForeignEmail);
        var contact = await client.CreateContactAsync(new { type = "customer", country = "CH", company_name = "Mine SA" });
        var contactId = contact.GetProperty("id").GetString();

        using var invalid = await client.PostAsJsonAsync($"{Base}/data-subject-requests", new { request_type = "bogus" });
        using var foreignSubject = await stranger.PostAsJsonAsync($"{Base}/data-subject-requests", new { request_type = "access", subject_type = "contact", subject_id = contactId });
        using var foreignPortability = await stranger.GetAsync(new Uri($"{Base}/portability/contact/{contactId}", UriKind.Relative));
        using var missing = await client.GetAsync(new Uri($"{Base}/data-subject-requests/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(foreignSubject.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity);
        Assert.Equal(HttpStatusCode.NotFound, foreignPortability.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Settings_ReadAndUpdateTheDeadline()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var initial = await client.GetAsync(new Uri($"{Base}/settings", UriKind.Relative));
        using var updated = await client.PutAsJsonAsync($"{Base}/settings", new { dsr_deadline_days = 45 });
        using var invalid = await client.PutAsJsonAsync($"{Base}/settings", new { dsr_deadline_days = 500 });
        using var reread = await client.GetAsync(new Uri($"{Base}/settings", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, initial.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(45, (await reread.ReadJsonAsync()).GetProperty("data").GetProperty("dsr_deadline_days").GetInt32());
    }

    [Fact]
    public async Task Registers_CanBeCreatedAndListed()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var activityInvalid = await client.PostAsJsonAsync($"{Base}/processing-activities", new { });
        using var subprocessorInvalid = await client.PostAsJsonAsync($"{Base}/subprocessors", new { });
        using var activities = await client.GetAsync(new Uri($"{Base}/processing-activities", UriKind.Relative));
        using var subprocessors = await client.GetAsync(new Uri($"{Base}/subprocessors", UriKind.Relative));
        using var map = await client.GetAsync(new Uri($"{Base}/data-map", UriKind.Relative));
        using var logs = await client.GetAsync(new Uri($"{Base}/sensitive-access-logs", UriKind.Relative));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, activityInvalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, subprocessorInvalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activities.StatusCode);
        Assert.Equal(HttpStatusCode.OK, subprocessors.StatusCode);
        Assert.Equal(HttpStatusCode.OK, map.StatusCode);
        Assert.Equal(HttpStatusCode.OK, logs.StatusCode);
    }

    [Fact]
    public async Task Retention_SuggestionsPoliciesAndRuns()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var policies = await client.GetAsync(new Uri($"{Base}/retention-policies", UriKind.Relative));
        using var suggestions = await client.GetAsync(new Uri($"{Base}/retention-suggestions", UriKind.Relative));
        using var runs = await client.GetAsync(new Uri($"{Base}/retention-runs", UriKind.Relative));
        using var unknownSave = await client.PutAsJsonAsync($"{Base}/retention-policies/does_not_exist", new { retention_days = 30 });
        using var unknownDelete = await client.DeleteAsync(new Uri($"{Base}/retention-policies/does_not_exist", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, policies.StatusCode);
        Assert.Equal(HttpStatusCode.OK, suggestions.StatusCode);
        Assert.Equal(HttpStatusCode.OK, runs.StatusCode);
        Assert.True(unknownSave.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity);
        Assert.True(unknownDelete.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity);

        var first = (await suggestions.ReadJsonAsync()).GetProperty("data");
        if (first.ValueKind == JsonValueKind.Array && first.GetArrayLength() > 0)
        {
            var key = first[0].GetProperty("entry_key").GetString();
            using var adopted = await client.PostAsJsonAsync($"{Base}/retention-suggestions/{key}/adopt", new { confirm = true });
            using var run = await client.PostAsJsonAsync($"{Base}/retention-runs", new { dry_run = true });
            using var deleted = await client.DeleteAsync(new Uri($"{Base}/retention-policies/{key}", UriKind.Relative));

            Assert.Equal(HttpStatusCode.Created, adopted.StatusCode);
            Assert.Equal(HttpStatusCode.OK, run.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        }
    }

    private static Task<HttpResponseMessage> PostWithKeyAsync(HttpClient client, string key, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{Base}/breaches") { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Privacy " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Privacy foreign " + suffix);
            var owner = await TestData.AddUserAsync(ctx, $"priv-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"priv-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"priv-stranger-{suffix}@api.test", activeTenantId: foreign.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:system");
            await TestData.AddMembershipAsync(ctx, foreign.Id, stranger.Id, TenantRoles.Owner);
            return new World(owner.Email!, denied.Email!, stranger.Email!);
        });
    }

    private sealed record World(string OwnerEmail, string DeniedEmail, string ForeignEmail);
}
