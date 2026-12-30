// <copyright file="CertifiedMailActionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of what is done with a certified message and of the reply templates.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class CertifiedMailActionTests(CertifiedMailFactory factory) : IClassFixture<CertifiedMailFactory>
{
    private const string Root = "/api/v1/certified-mail";

    /// <summary>A message is assigned, linked, triaged, preserved once and its files are downloaded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Message_IsAssignedLinkedTriagedPreservedAndDownloaded()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailActionA");
        var other = await factory.SeedInvoicingWorldAsync("MailActionB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (_, id) = await IngestAsync(client, "actions");
        var url = $"{Root}/messages/{id}";

        using var noTarget = await client.PostJsonAsync($"{url}/assign", new { });
        using var stranger = await client.PostJsonAsync($"{url}/assign", new { user_id = Guid.NewGuid() });
        using var foreignAssign = await foreign.PostJsonAsync($"{url}/assign", new { role = "legal" });
        using var assigned = await client.PostJsonAsync($"{url}/assign", new { role = "legal" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTarget.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAssign.StatusCode);
        Assert.Equal("assigned", (await DataAsync(assigned)).GetProperty("triage_status").GetString());

        using var badType = await client.PostJsonAsync($"{url}/link-entity", new { entity_type = "car", entity_id = (Guid?)null });
        using var noId = await client.PostJsonAsync($"{url}/link-entity", new { entity_type = "customer" });
        using var unknown = await client.PostJsonAsync($"{url}/link-entity", new { entity_type = "customer", entity_id = Guid.NewGuid() });
        using var unlinked = await client.PostJsonAsync($"{url}/link-entity", new { entity_type = "customer", entity_id = (Guid?)null });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noId.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unlinked.StatusCode);

        using var badStatus = await client.PostJsonAsync($"{url}/triage", new { triage_status = "lost" });
        using var archived = await client.PostJsonAsync($"{url}/triage", new { triage_status = "archived" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal("archived", (await DataAsync(archived)).GetProperty("triage_status").GetString());

        using var eml = await client.GetAtAsync($"{url}/download/eml");
        using var missingKind = await client.GetAtAsync($"{url}/download/zip");
        using var foreignFile = await foreign.GetAtAsync($"{url}/download/eml");
        Assert.Equal("message/rfc822", eml.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, missingKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignFile.StatusCode);

        using var shown = await client.GetAtAsync(url);
        var attachment = (await DataAsync(shown)).GetProperty("attachments")[0].Id();
        using var file = await client.GetAtAsync($"{url}/attachments/{attachment}/download");
        using var missingFile = await client.GetAtAsync($"{url}/attachments/{Guid.NewGuid()}/download");
        Assert.Contains("zafferano", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, missingFile.StatusCode);

        using var preserved = await client.PostJsonAsync($"{url}/preserve", new { });
        using var again = await client.PostJsonAsync($"{url}/preserve", new { });
        Assert.Equal("batched", (await DataAsync(preserved)).GetProperty("preservation").GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    /// <summary>A reply is sent with its attachment, kept as an outbound message and closes the act.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reply_IsSentAndStored()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailReply");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, id) = await IngestAsync(client, "replies");
        var url = $"{Root}/messages/{id}";

        using var invalid = await client.PostJsonAsync($"{url}/reply", new { subject = "x", body = "y", to_addresses = new[] { "not-an-address" } });
        factory.Connector.Failures["replies"] = "connection_refused";
        using var refused = await client.PostJsonAsync($"{url}/reply", new { subject = "x", body = "y" });
        _ = factory.Connector.Failures.TryRemove("replies", out _);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);

        using var form = new MultipartFormDataContent();
        using var subject = new StringContent("Opposizione");
        using var body = new StringContent("Si oppone.");
        using var content = new ByteArrayContent(Encoding.UTF8.GetBytes("allegato"));
        content.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        form.Add(subject, "subject");
        form.Add(body, "body");
        form.Add(content, "attachments[]", "memoria.txt");
        using var sent = await client.PostAsync(new Uri($"{url}/reply", UriKind.Relative), form);
        var reply = (await sent.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        using var original = await client.GetAtAsync(url);

        Assert.Equal("outbound", reply.GetProperty("direction").GetString());
        Assert.Equal(1, reply.GetProperty("attachments").GetArrayLength());
        Assert.Contains(factory.Connector.Sent, m => m.To.Contains("studio@pec.studio.it") && m.Attachments.Count == 1);
        var act = await DataAsync(original);
        Assert.Equal("replied", act.GetProperty("triage_status").GetString());
        Assert.NotEqual(JsonValueKind.Null, act.GetProperty("acknowledged_at").ValueKind);
    }

    /// <summary>System templates are read-only; the company adds, renders and removes its own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreManagedAndRendered()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailTemplateA");
        var other = await factory.SeedInvoicingWorldAsync("MailTemplateB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var (_, messageId) = await IngestAsync(client, "templates");
        var url = $"{Root}/reply-templates";

        using var listed = await client.GetAtAsync($"{url}?jurisdiction=CH&locale=it");
        var system = (await DataAsync(listed))[0].Id();
        using var readonlyUpdate = await client.PutJsonAsync($"{url}/{system}", new { name = "x" });
        using var readonlyDelete = await client.DeleteAtAsync($"{url}/{system}");
        Assert.Equal(HttpStatusCode.Forbidden, readonlyUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readonlyDelete.StatusCode);

        var template = new
        {
            code = "my_reply",
            jurisdiction = "IT",
            locale = "it",
            name = "Mia",
            subject_template = "Rif. {{case_number}}",
            body_template = "Protocollo {{protocol}} {{unknown}}",
            applicable_categories = new[] { "formal_notice_diffida" },
        };
        using var empty = await client.PostJsonAsync(url, new { });
        using var created = await client.PostJsonAsync(url, template);
        using var duplicate = await client.PostJsonAsync(url, template);
        var id = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Id();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);

        using var updated = await client.PutJsonAsync($"{url}/{id}", new { name = "Nuova" });
        Assert.Equal("Nuova", (await DataAsync(updated)).GetProperty("name").GetString());

        using var rendered = await client.PostJsonAsync($"{url}/{id}/render", new { message_id = messageId });
        using var foreignRender = await foreign.PostJsonAsync($"{url}/{id}/render", new { message_id = messageId });
        using var foreignDelete = await foreign.DeleteAtAsync($"{url}/{id}");
        var text = (await DataAsync(rendered)).GetProperty("body").GetString();
        Assert.Contains("opec-templates", text, StringComparison.Ordinal);
        Assert.DoesNotContain("{{", text, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignRender.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);

        using var removed = await client.DeleteAtAsync($"{url}/{id}");
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
    }

    /// <summary>Anonymous callers are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Actions_RequireAuthentication()
    {
        using var client = factory.CreateClient();

        using var templates = await client.GetAtAsync($"{Root}/reply-templates");
        using var assign = await client.PostJsonAsync($"{Root}/messages/{Guid.NewGuid()}/assign", new { role = "x" });

        Assert.Equal(HttpStatusCode.Unauthorized, templates.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, assign.StatusCode);
    }

    /// <summary>The scheduled run escalates a critical act nobody took charge of, once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Run_EscalatesAnUntakenAct()
    {
        var world = await factory.SeedInvoicingWorldAsync("MailRun");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, id) = await IngestAsync(client, "runs");
        var runner = factory.Services.GetRequiredService<CertifiedMailRunner>();

        _ = await runner.RunAsync(CancellationToken.None);
        using var shown = await client.GetAtAsync($"{Root}/messages/{id}");
        var again = await runner.RunAsync(CancellationToken.None);

        Assert.True((await DataAsync(shown)).GetProperty("is_escalated").GetBoolean());
        Assert.Equal(0, again);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");

    private async Task<(string Account, string Message)> IngestAsync(HttpClient client, string login)
    {
        using var created = await client.PostJsonAsync($"{Root}/accounts", new { name = login, preset = "aruba", address = $"{login}@pec.example.it", username = login });
        var account = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetString()!;
        var raw = CertifiedMailSamples.PaymentOrder(login, DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-7)));
        factory.Connector.Fetches[login] = new MailboxFetch([new FetchedMessage(raw, 1, [])], 1, 1, Watermark: null);
        using var synced = await client.PostJsonAsync($"{Root}/accounts/{account}/sync", new { });
        _ = await synced.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var listed = await client.GetAtAsync($"{Root}/messages?account_id={account}");
        return (account, (await DataAsync(listed))[0].Id());
    }
}
