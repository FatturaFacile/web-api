// <copyright file="CertifiedMailAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the certified mailboxes.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class CertifiedMailAccountTests(CertifiedMailFactory factory) : IClassFixture<CertifiedMailFactory>
{
    private const string Root = "/api/v1/certified-mail";

    /// <summary>Anonymous users get 401, denied members 403, read-only accountants read but do not write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AuthAndModuleAccess_AreEnforced()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailAuth");
        var (_, denied) = await factory.AddMemberAsync(world.Tenant, "MailDenied", TenantRoles.Member, "deny:certified_mail");
        var (_, reader) = await factory.AddMemberAsync(world.Tenant, "MailReader", TenantRoles.AccountantReadonly);
        using var anonymous = factory.CreateClient();
        using var deniedClient = await factory.CreateBearerClientAsync(denied);
        using var readerClient = await factory.CreateBearerClientAsync(reader);

        using var anonymousResponse = await anonymous.GetAtAsync($"{Root}/accounts");
        using var deniedResponse = await deniedClient.GetAtAsync($"{Root}/messages");
        using var readResponse = await readerClient.GetAtAsync($"{Root}/accounts");
        using var writeResponse = await readerClient.PostJsonAsync($"{Root}/accounts", new { name = "A", preset = "aruba", address = "a@pec.example.it" });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, writeResponse.StatusCode);
    }

    /// <summary>A mailbox takes the servers of its preset, hides its secrets, is validated, isolated and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Accounts_CrudValidationAndIsolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailAccountA");
        var other = await factory.SeedInvoicingWorldAsync("MailAccountB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var presets = await client.GetAtAsync($"{Root}/presets");
        Assert.Equal(8, (await presets.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetArrayLength());

        using var created = await client.PostJsonAsync(
            $"{Root}/accounts",
            new { name = "Sede", preset = "aruba", address = "Sede@PEC.example.it", username = "sede", password = "secret", compliance_flags = new { zertes = true } });
        var account = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = account.Id();
        Assert.Equal("sede@pec.example.it", account.GetProperty("address").GetString());
        Assert.Equal("pec_it", account.GetProperty("provider_type").GetString());
        Assert.Equal(993, account.GetProperty("imap_port").GetInt32());
        Assert.True(account.GetProperty("has_password").GetBoolean());
        Assert.False(account.TryGetProperty("password", out _));
        Assert.True(account.GetProperty("compliance_flags").GetProperty("zertes").GetBoolean());

        using var duplicate = await client.PostJsonAsync($"{Root}/accounts", new { name = "Twin", preset = "aruba", address = "sede@pec.example.it" });
        using var invalid = await client.PostJsonAsync($"{Root}/accounts", new { name = "Bad", address = "nope", imap_host = "localhost", polling_interval_minutes = 1 });
        using var certificate = await client.PostJsonAsync($"{Root}/accounts", new { name = "Cert", preset = "aruba", address = "c@pec.example.it", organization_certificate = "not a certificate" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, certificate.StatusCode);

        using var updated = await client.PutJsonAsync($"{Root}/accounts/{id}", new { name = "Sede legale", password = string.Empty });
        var changed = (await updated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("Sede legale", changed.GetProperty("name").GetString());
        Assert.True(changed.GetProperty("has_password").GetBoolean());

        using var foreignShow = await otherClient.GetAtAsync($"{Root}/accounts/{id}");
        using var foreignSync = await otherClient.PostJsonAsync($"{Root}/accounts/{id}/sync", new { });
        using var foreignDelete = await otherClient.DeleteAtAsync($"{Root}/accounts/{id}");
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignSync.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);

        using var deleted = await client.DeleteAtAsync($"{Root}/accounts/{id}");
        using var gone = await client.GetAtAsync($"{Root}/accounts/{id}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The connection test and the read report failures on the mailbox.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ConnectionFailures_AreReportedOnTheMailbox()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailConnection");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostJsonAsync($"{Root}/accounts", new { name = "Sede", preset = "aruba", address = "f@pec.example.it", username = "failing" });
        var id = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();

        using var working = await client.PostJsonAsync($"{Root}/accounts/{id}/test-connection", new { });
        Assert.True((await working.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("ok").GetBoolean());

        factory.Connector.Failures["failing"] = "connection_refused";
        using var tested = await client.PostJsonAsync($"{Root}/accounts/{id}/test-connection", new { });
        using var synced = await client.PostJsonAsync($"{Root}/accounts/{id}/sync", new { });
        using var shown = await client.GetAtAsync($"{Root}/accounts/{id}");

        Assert.False((await tested.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("ok").GetBoolean());
        Assert.Equal("connection_refused", (await synced.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("errors")[0].GetString());
        Assert.Equal("failed", (await shown.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("connection_status").GetString());
    }
}
