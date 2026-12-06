// <copyright file="PrivacyDsarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyDsarTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    [Fact]
    public async Task Store_OpensTheRequestWithTheStatutoryDeadline()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-store");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await client.CreateAsync(PrivacyTestSupport.Dsar, PrivacyTestSupport.DsarBody());

        Assert.Matches("^DSAR-\\d{4}-\\d{4}$", data.GetProperty("request_number").GetString());
        Assert.Equal(DsarStatuses.Open, data.GetProperty("status").GetString());
        Assert.Equal(TimeSpan.FromDays(30), data.GetProperty("statutory_deadline_at").GetDateTime() - data.GetProperty("received_at").GetDateTime());
        Assert.False(data.GetProperty("is_overdue").GetBoolean());
        Assert.InRange(data.GetProperty("days_remaining").GetInt32(), 29, 30);
    }

    [Fact]
    public async Task Store_WithInvalidValues_ReturnsEveryError()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(PrivacyTestSupport.Dsar, new { });
        using var invalid = await client.PostAsJsonAsync(PrivacyTestSupport.Dsar, new { subject_type = "alien", subject_email = "not-an-email", subject_full_name = "J", request_type = "wish" });
        var emptyBody = await empty.ReadJsonAsync();
        var invalidBody = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var key in new[] { "subject_type", "subject_email", "subject_full_name", "request_type" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidBody.HasError("subject_type"));
        Assert.True(invalidBody.HasError("subject_email"));
        Assert.True(invalidBody.HasError("request_type"));
    }

    [Fact]
    public async Task Show_ReturnsTheRequest_AndUnknownOnesAreNotFound()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-show");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDsarAsync();

        using var found = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{id}");
        using var missing = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal(id, (await found.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersByStatus()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-index");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateDsarAsync();
        var verified = await client.CreateDsarAsync();
        await client.VerifyAsync(verified);

        using var all = await client.GetAtAsync(PrivacyTestSupport.Dsar);
        using var onlyVerified = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}?status={DsarStatuses.IdentityVerified}");

        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal([verified], (await onlyVerified.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.Id()));
    }

    [Fact]
    public async Task VerifyIdentity_RecordsTheMethod()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-verify");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDsarAsync();

        using var missing = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{id}/verify-identity", new { });
        var data = await client.PostDataAsync($"{PrivacyTestSupport.Dsar}/{id}/verify-identity", new { method = "id card" });
        using var unknown = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{Guid.CreateVersion7()}/verify-identity", new { method = "id card" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(DsarStatuses.IdentityVerified, data.GetProperty("status").GetString());
        Assert.Equal("id card", data.GetProperty("identity_verification_method").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Extend_PushesTheDeadline_AndValidatesTheInput()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-extend");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Dsar, PrivacyTestSupport.DsarBody());
        var path = $"{PrivacyTestSupport.Dsar}/{created.Id()}/extend";

        using var missing = await client.PostAsJsonAsync(path, new { });
        using var tooLong = await client.PostAsJsonAsync(path, new { days = 61, justification = "complex" });
        var data = await client.PostDataAsync(path, new { days = 30, justification = "complex" });
        using var unknown = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{Guid.CreateVersion7()}/extend", new { days = 1, justification = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("days"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True(data.GetProperty("deadline_extended").GetBoolean());
        Assert.Equal(TimeSpan.FromDays(60), data.GetProperty("statutory_deadline_at").GetDateTime() - created.GetProperty("received_at").GetDateTime());
        Assert.Equal("complex", data.GetProperty("extension_justification").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Package_RequiresAVerifiedIdentity_ThenCanBeDownloaded()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-package");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDsarAsync(DsarRequestTypes.AccessPortability);

        using var notReady = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{id}/download-package");
        using var unverified = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{id}/generate-package", new { });
        await client.VerifyAsync(id);
        var generated = await client.PostDataAsync($"{PrivacyTestSupport.Dsar}/{id}/generate-package");
        using var download = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{id}/download-package");
        var bytes = await download.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.Conflict, notReady.StatusCode);
        Assert.Equal("dsar_package_not_ready", (await notReady.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unverified.StatusCode);
        Assert.Equal("dsar_identity_not_verified", (await unverified.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.NotEqual(JsonValueKind.Null, generated.GetProperty("export_artifact_path").ValueKind);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/zip", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal((byte)'P', bytes[0]);
        Assert.Equal((byte)'K', bytes[1]);
    }

    [Fact]
    public async Task ExecuteErasure_GuardsTheRequest()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-guards");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var access = await client.CreateDsarAsync(DsarRequestTypes.AccessPortability);
        var unverified = await client.CreateDsarAsync();
        var unlinked = await client.CreateDsarAsync();
        await client.VerifyAsync(unlinked);

        using var notErasure = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{access}/execute-erasure", new { });
        using var notVerified = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{unverified}/execute-erasure", new { });
        using var notLinked = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{unlinked}/execute-erasure", new { });
        using var unknown = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{Guid.CreateVersion7()}/execute-erasure", new { });

        Assert.Equal("dsar_not_erasure", (await notErasure.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("dsar_identity_not_verified", (await notVerified.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("dsar_subject_not_linked", (await notLinked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.All(new[] { notErasure, notVerified, notLinked }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ExecuteErasure_PreviewsThenErasesAContact_AndClosesTheRequest()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-erase");
        var contact = await factory.AddContactAsync(world.Tenant, "Erasable Ltd");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDsarAsync(entityId: contact.ToString());
        await client.VerifyAsync(id);

        var preview = await client.PostDataAsync($"{PrivacyTestSupport.Dsar}/{id}/execute-erasure?dry_run=true");
        var afterPreview = (await (await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{id}")).ReadJsonAsync()).GetProperty("data");
        var executed = await client.PostDataAsync($"{PrivacyTestSupport.Dsar}/{id}/execute-erasure");
        var afterErasure = (await (await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{id}")).ReadJsonAsync()).GetProperty("data");
        using var again = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{id}/execute-erasure", new { });

        Assert.True(preview.GetProperty("dry_run").GetBoolean());
        Assert.Equal(DsarStatuses.IdentityVerified, afterPreview.GetProperty("status").GetString());
        Assert.False(executed.GetProperty("dry_run").GetBoolean());
        Assert.Equal(DsarStatuses.Completed, executed.GetProperty("status").GetString());
        Assert.Equal(DsarStatuses.Completed, afterErasure.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("dsar_closed", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Requests_OfAnotherTenant_AreInvisible()
    {
        var world = await factory.SeedPrivacyWorldAsync("dsar-tenancy");
        var foreignId = await factory.AddForeignDsarIdAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var index = await client.GetAtAsync(PrivacyTestSupport.Dsar);
        using var show = await client.GetAtAsync($"{PrivacyTestSupport.Dsar}/{foreignId}");
        using var verify = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{foreignId}/verify-identity", new { method = "x" });
        using var package = await client.PostAsJsonAsync($"{PrivacyTestSupport.Dsar}/{foreignId}/generate-package", new { });

        Assert.Empty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, verify.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, package.StatusCode);
    }
}
