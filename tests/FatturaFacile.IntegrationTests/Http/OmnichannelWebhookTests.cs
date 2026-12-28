// <copyright file="OmnichannelWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Template sending, record context, analytics, document download and the provider webhooks.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OmnichannelWebhookTests(OmnichannelFactory factory) : IClassFixture<OmnichannelFactory>
{
    private const string Root = "/api/v1/omnichannel";

    private const string Hooks = "/api/v1/webhooks/omnichannel";

    private const string Secret = "integration-webhook-secret";

    /// <summary>An inbound message opens a conversation once, STOP opts out and receipts move the state.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task WhatsApp_InboundStopAndReceipts()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniHook");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var account = await AccountAsync(owner, new
        {
            channel_type = "whatsapp_cloud_api_meta",
            display_name = "WA",
            waba_phone_number_id = "42",
            credentials = new { access_token = "wa-access-token" },
            webhook_secret = Secret,
            verify_token = "verify-me",
        });
        var url = $"{Hooks}/whatsapp/{account}";
        const string Text = /*lang=json,strict*/ """{"entry":[{"changes":[{"value":{"messages":[{"from":"41791112233","id":"wamid.1","type":"text","text":{"body":"STOP"}}]}}]}]}""";

        using var challenge = await anonymous.GetAsync(new Uri($"{url}?hub.mode=subscribe&hub.verify_token=verify-me&hub.challenge=123", UriKind.Relative));
        using var wrong = await anonymous.GetAsync(new Uri($"{url}?hub.mode=subscribe&hub.verify_token=no&hub.challenge=123", UriKind.Relative));
        using var unsigned = await PostAsync(anonymous, url, Text, signature: "sha256=00");
        using var accepted = await PostAsync(anonymous, url, Text, Sign(Text));
        using var replayed = await PostAsync(anonymous, url, Text, Sign(Text));
        using var unknown = await PostAsync(anonymous, $"{Hooks}/whatsapp/{Guid.NewGuid()}", Text, Sign(Text));
        using var otherChannel = await PostAsync(anonymous, $"{Hooks}/telegram/{account}", Text, Sign(Text));
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.OmniMessages.IgnoreQueryFilters().Where(m => m.TenantId == world.Tenant).ToListAsync());
        var consent = await factory.InGlobalScopeAsync(ctx => ctx.OmniContactConsents.IgnoreQueryFilters().SingleAsync(c => c.TenantId == world.Tenant));
        var thread = await factory.InGlobalScopeAsync(ctx => ctx.OmniConversationThreads.IgnoreQueryFilters().SingleAsync(t => t.TenantId == world.Tenant));

        Assert.Equal("123", await challenge.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Forbidden, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(1, (await accepted.DataAsync()).GetProperty("processed").GetInt32());
        Assert.True((await replayed.DataAsync()).GetProperty("duplicate").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherChannel.StatusCode);
        Assert.Equal(2, stored.Count);
        Assert.Single(stored, m => string.Equals(m.Direction, OmniMessageDirections.Inbound, StringComparison.Ordinal));
        Assert.Single(stored, m => m.IsSystem);
        Assert.NotNull(consent.OptedOutAt);
        Assert.Equal("inbound_keyword", consent.ConsentSource);
        Assert.Equal("+41791112233", thread.RecipientPhoneE164);
        Assert.Equal(1, thread.UnreadCount);
    }

    /// <summary>A template is sent with its document, shown in the record context, counted and confirmed by receipt.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatch_ContextAnalyticsAndReceipt()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniDispatch");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateClient();
        var account = await AccountAsync(owner, new
        {
            channel_type = "whatsapp_cloud_api_meta",
            display_name = "WA",
            waba_phone_number_id = "43",
            credentials = new { access_token = "wa-access-token" },
            webhook_secret = Secret,
        });
        var (contact, template) = await SeedAsync(world.Tenant, account);
        var message = new { template_id = template, entity_type = "contact", entity_id = contact };

        using var forbidden = await reader.PostJsonAsync(Root + "/messages/dispatch", message);
        using var invalid = await owner.PostJsonAsync(Root + "/messages/dispatch", new { });
        using var noDocument = await owner.PostJsonAsync(Root + "/messages/dispatch", new { template_id = template, entity_type = "contact", entity_id = contact, attach_pdf = true });
        using var sent = await owner.PostIdempotentAsync(Root + "/messages/dispatch", message, "omni-dispatch-0001");
        var data = await sent.DataAsync(HttpStatusCode.Created);
        const string Receipt = /*lang=json,strict*/ """{"entry":[{"changes":[{"value":{"statuses":[{"id":"wamid.out","status":"read"}]}}]}]}""";
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.OmniMessages.IgnoreQueryFilters().SingleAsync(m => m.TenantId == world.Tenant);
            row.ExternalMessageId = "wamid.out";
            return await ctx.SaveChangesAsync();
        });
        using var receipt = await PostAsync(anonymous, $"{Hooks}/whatsapp/{account}", Receipt, Sign(Receipt));
        using var context = await reader.GetAtAsync($"{Root}/entities/contact/{contact}/context");
        using var missing = await reader.GetAtAsync($"{Root}/entities/planet/{contact}/context");
        using var analytics = await reader.GetAtAsync(Root + "/analytics?from=nonsense");
        using var media = await anonymous.GetAsync(new Uri($"{Hooks}/media/{data.Id()}?token=forged", UriKind.Relative));
        var view = await context.DataAsync();
        var totals = (await analytics.DataAsync()).GetProperty("totals");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDocument.StatusCode);
        Assert.Equal("Hello Anna", data.GetProperty("message_body").GetString());
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
        Assert.Equal("read", view.GetProperty("messages")[0].GetProperty("delivery_status").GetString());
        Assert.Equal("+41793334455", view.GetProperty("recipient_phone").GetString());
        Assert.Equal("Anna", view.GetProperty("variables").GetProperty("1").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, totals.GetProperty("read").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, media.StatusCode);
        Assert.Contains(factory.Provider.Calls, c => c.Contains("welcome_note", StringComparison.Ordinal));
    }

    private static string Sign(string body) =>
        "sha256=" + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(body)));

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string url, string body, string signature)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(url, UriKind.Relative)) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        _ = request.Headers.TryAddWithoutValidation("X-Hub-Signature-256", signature);
        return await client.SendAsync(request);
    }

    private static async Task<Guid> AccountAsync(HttpClient owner, object body) =>
        Guid.Parse((await owner.CreateAsync(Root + "/accounts", body)).Id());

    private Task<(Guid Contact, Guid Template)> SeedAsync(Guid tenant, Guid account) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.SetLegalProfile(legalType: null, companyName: null, firstName: "Anna", lastName: "Muster");
            contact.SetChannels(email: null, "079 333 44 55");
            contact.AssignTenant(tenant);
            var template = new OmniMessageTemplate
            {
                AccountId = account,
                TemplateCode = "welcome_note",
                Category = OmniMessageCategories.Utility,
                LocaleCode = "en",
                HeaderMediaType = OmniHeaderMediaTypes.None,
                BodyText = "Hello {{1}}",
                PlaceholdersJson = JsonSerializer.Serialize(new[] { new { Index = 1, Key = "first_name", Label = "First name", Source = "contact.first_name" } }),
                ApprovalStatus = OmniApprovalStatuses.Approved,
                IsActive = true,
            };
            template.AssignTenant(tenant);
            ctx.AddRange(contact, template);
            _ = await ctx.SaveChangesAsync();
            return (contact.Id, template.Id);
        });
}
