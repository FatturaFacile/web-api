// <copyright file="CommunicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The template, channel, message and delivery routes of communication.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CommunicationTests(CommunicationFactory factory) : IClassFixture<CommunicationFactory>
{
    private const string Root = "/api/v1/communication";

    private const string Templates = Root + "/templates";

    private const string Channels = Root + "/channels";

    /// <summary>Templates are created, filtered, rendered, changed and removed, and the changes are stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Template_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CommTemplates");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        object body = new { code = "welcome", channel = "email", locale = "it_CH", subject = "Hi {{ name }}", body = "Dear {{name}}" };

        var created = await owner.CreateAsync(Templates, body);
        var id = created.Id();
        using var duplicate = await owner.PostJsonAsync(Templates, body);
        using var invalid = await owner.PostJsonAsync(Templates, new { code = "Bad", channel = "email", locale = "it", body = "{{ X }}" });
        using var forbidden = await reader.PostJsonAsync(Templates, body);
        using var listed = await reader.GetAtAsync($"{Templates}?code=welcome&locale=it-CH");
        using var shown = await reader.GetAtAsync($"{Templates}/{id}");
        using var rendered = await owner.PostJsonAsync($"{Templates}/{id}/preview", new { variables = new { name = "Anna" } });
        using var missing = await owner.PostJsonAsync($"{Templates}/{id}/preview", new { });
        using var updated = await owner.PutJsonAsync($"{Templates}/{id}", new { code = "welcome", channel = "email", locale = "it-CH", subject = "S", body = "B", is_active = false });
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationTemplates.IgnoreQueryFilters().SingleAsync(t => t.TenantId == world.Tenant));
        using var deleted = await owner.DeleteAtAsync($"{Templates}/{id}");
        using var gone = await owner.GetAtAsync($"{Templates}/{id}");
        var again = await owner.CreateAsync(Templates, body);

        Assert.Equal("it-CH", created.GetProperty("locale").GetString());
        Assert.Equal("name", created.GetProperty("placeholders")[0].GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("Hi Anna", (await rendered.DataAsync()).GetProperty("subject").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("B", stored.Body);
        Assert.False(stored.IsActive);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.NotEqual(id, again.Id());
    }

    /// <summary>Placeholders, live preview and letter use sample or sent values.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_UsesSampleAndSentValues()
    {
        var world = await factory.SeedCatalogWorldAsync("CommPreview");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var placeholders = await owner.GetAtAsync($"{Templates}/placeholders");
        using var preview = await owner.PostJsonAsync(
            $"{Templates}/live-preview",
            new { subject = "Invoice {{ invoice_number }}", body = "{{ client_name }} {{ other }}", variables = new { client_name = "Bianchi" } });
        using var letter = await owner.PostJsonAsync($"{Templates}/letter-pdf", new { subject = "Note", body = "Hello {{ client_name }}" });
        using var empty = await owner.PostJsonAsync($"{Templates}/live-preview", new { });
        using var untyped = await owner.PostJsonAsync($"{Templates}/live-preview", new { body = "x", document_id = Guid.NewGuid() });
        using var noTemplate = await owner.PostJsonAsync($"{Templates}/live-preview", new { template_id = Guid.NewGuid() });
        using var noInvoice = await owner.PostJsonAsync($"{Templates}/live-preview", new { body = "x", document_type = "invoice", document_id = Guid.NewGuid() });
        using var noQuote = await owner.PostJsonAsync($"{Templates}/live-preview", new { body = "x", document_type = "quote", document_id = Guid.NewGuid() });

        var entries = await placeholders.DataAsync();
        var data = await preview.DataAsync();
        Assert.Equal(16, entries.GetArrayLength());
        Assert.Equal("Invoice INV-2027-0042", data.GetProperty("subject").GetString());
        Assert.Equal("Bianchi {{ other }}", data.GetProperty("body").GetString());
        Assert.Equal("other", data.GetProperty("unresolved")[0].GetString());
        Assert.True(data.GetProperty("uses_sample_data").GetBoolean());
        Assert.Equal("application/pdf", letter.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, untyped.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noQuote.StatusCode);
    }

    /// <summary>Channel credentials are merged and protected, and only owners and administrators see them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Channels_AreConfigured()
    {
        var world = await factory.SeedCatalogWorldAsync("CommChannels");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var first = await owner.PutJsonAsync(
            $"{Channels}/email",
            new { driver = "smtp", credentials = new { host = "93.184.216.34", from_address = "erp@example.com", password = "s3cret-pass" } });
        using var second = await owner.PutJsonAsync($"{Channels}/email", new { driver = "smtp", credentials = new { port = 2525 } });
        using var listed = await owner.GetAtAsync(Channels);
        using var local = await owner.PutJsonAsync($"{Channels}/sms", new { driver = "local" });
        using var privateHost = await owner.PutJsonAsync($"{Channels}/email", new { driver = "smtp", credentials = new { host = "127.0.0.1" } });
        using var noHost = await owner.PutJsonAsync($"{Channels}/email", new { driver = "smtp", credentials = new { host = string.Empty } });
        using var badDriver = await owner.PutJsonAsync($"{Channels}/sms", new { driver = "smtp" });
        using var unknown = await owner.PutJsonAsync($"{Channels}/fax", new { driver = "local" });
        using var forbidden = await reader.GetAtAsync(Channels);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationChannelSettings.IgnoreQueryFilters().Where(c => c.TenantId == world.Tenant).ToListAsync());

        var saved = await second.DataAsync();
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("2525", saved.GetProperty("settings").GetProperty("port").GetString());
        Assert.Equal("93.184.216.34", saved.GetProperty("settings").GetProperty("host").GetString());
        Assert.Equal("password", saved.GetProperty("secrets_set")[0].GetString());
        Assert.DoesNotContain("s3cret-pass", await listed.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, local.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, privateHost.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noHost.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDriver.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(2, stored.Count);
        Assert.DoesNotContain("s3cret-pass", stored.Single(c => string.Equals(c.Channel, "email", StringComparison.Ordinal)).ProtectedCredentials, StringComparison.Ordinal);
    }

    /// <summary>Messages and channel tests are logged, filtered and shown; failures answer 502.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Messages_AreLogged()
    {
        var world = await factory.SeedCatalogWorldAsync("CommSend");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.CreateAsync(Templates, new { code = "hello", channel = "sms", locale = "en", body = "Hi {{ name }}" });
        object message = new { channel = "sms", recipient = "+41791234567", template_code = "hello", locale = "de_CH", variables = new { name = "Anna" } };

        using var unconfigured = await owner.PostJsonAsync($"{Channels}/sms/test", new { recipient = "+41791234567" });
        using var emailTest = await owner.PostJsonAsync($"{Channels}/email/test", new { recipient = "a@example.com" });
        using var badRecipient = await owner.PostJsonAsync($"{Channels}/email/test", new { recipient = "nobody" });
        var sent = await owner.CreateAsync($"{Root}/messages/send", message);
        using var noTemplate = await owner.PostJsonAsync($"{Root}/messages/send", new { channel = "sms", recipient = "+41791234567", template_code = "absent" });
        using var noVariable = await owner.PostJsonAsync($"{Root}/messages/send", new { channel = "sms", recipient = "+41791234567", template_code = "hello" });
        using var configured = await owner.PutJsonAsync($"{Channels}/sms", new { driver = "twilio", credentials = new { account_sid = "AC1", auth_token = "t0ken-value", from = "+41790000000" } });
        using var refused = await owner.PostJsonAsync($"{Root}/messages/send", message);
        using var disabled = await owner.PutJsonAsync($"{Channels}/sms", new { driver = "local", is_enabled = false });
        using var blocked = await owner.PostJsonAsync($"{Root}/messages/send", message);
        using var listed = await owner.GetAtAsync($"{Root}/deliveries?channel=sms&status=failed&message_type=message&from=2000-01-01&to=2999-01-01");
        using var shown = await owner.GetAtAsync($"{Root}/deliveries/{sent.Id()}");
        using var absent = await owner.GetAtAsync($"{Root}/deliveries/{Guid.NewGuid()}");
        using var badFilter = await owner.GetAtAsync($"{Root}/deliveries?from=yesterday");
        var logs = await factory.InGlobalScopeAsync(ctx => ctx.DeliveryLogs.IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ToListAsync());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.Created, emailTest.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRecipient.StatusCode);
        Assert.Equal("simulated", sent.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, noTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noVariable.StatusCode);
        Assert.Equal(HttpStatusCode.BadGateway, refused.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(3, logs.Count);
        Assert.Contains(logs, l => string.Equals(l.Status, "failed", StringComparison.Ordinal) && string.Equals(l.Error, "refused", StringComparison.Ordinal) && l.SentBy == world.Owner);
    }
}
