// <copyright file="OmnichannelInboxTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The shared inbox, reply and consent routes.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OmnichannelInboxTests(OmnichannelFactory factory) : IClassFixture<OmnichannelFactory>
{
    private const string Root = "/api/v1/omnichannel";

    private const string Threads = Root + "/threads";

    private const string Consents = Root + "/consents";

    /// <summary>Conversations are listed, filtered, read, assigned and closed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbox_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniInbox");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var account = await AccountAsync(owner, new { channel_type = "telegram_bot", display_name = "Bot", credentials = new { bot_token = "123456:bot-token" } });
        var thread = await SeedThreadAsync(world.Tenant, new() { AccountId = account, PreferredChannel = OmniChannelTypes.Telegram, RecipientTelegramChatId = "555", UnreadCount = 2 }, "Muster AG");
        var other = await SeedThreadAsync(world.Tenant, WhatsApp(account: null, "+41791112233"));
        var foreign = await SeedThreadAsync(world.Foreign, WhatsApp(account: null, "+41794445566"));

        using var all = await reader.GetAtAsync(Threads);
        using var found = await reader.GetAtAsync($"{Threads}?search=muster&channel_type=telegram&assigned=unassigned&status=open");
        using var none = await reader.GetAtAsync($"{Threads}?assigned=mine&linked_entity_type=invoice&linked_entity_id={Guid.NewGuid()}&contact_id={Guid.NewGuid()}");
        using var messages = await reader.GetAtAsync($"{Threads}/{thread}/messages");
        using var people = await reader.GetAtAsync(Root + "/assignees");
        using var forbidden = await reader.PostJsonAsync($"{Threads}/{thread}/read", new { });
        using var read = await owner.PostJsonAsync($"{Threads}/{thread}/read", new { });
        using var assigned = await owner.PostJsonAsync($"{Threads}/{thread}/assign", new { user_id = world.Owner });
        using var mine = await owner.GetAtAsync($"{Threads}?assigned=mine");
        using var released = await owner.PostJsonAsync($"{Threads}/{thread}/assign", new { user_id = (Guid?)null });
        using var absent = await owner.PostJsonAsync($"{Threads}/{thread}/assign", new { });
        using var stranger = await owner.PostJsonAsync($"{Threads}/{thread}/assign", new { user_id = Guid.NewGuid() });
        using var resolved = await owner.PostJsonAsync($"{Threads}/{thread}/status", new { status = "resolved" });
        using var badStatus = await owner.PostJsonAsync($"{Threads}/{thread}/status", new { status = "gone" });
        using var shown = await owner.GetAtAsync($"{Threads}/{thread}");
        using var hidden = await owner.GetAtAsync($"{Threads}/{foreign}");
        var stored = await StoredThreadAsync(thread);

        Assert.Equal(2, (await all.DataAsync()).GetArrayLength());
        var row = Assert.Single((await found.DataAsync()).EnumerateArray());
        Assert.Equal("Muster AG", row.GetProperty("contact_name").GetString());
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await messages.DataAsync()).GetArrayLength());
        Assert.Contains(world.Owner.ToString(), (await people.DataAsync()).GetRawText(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(0, (await read.DataAsync()).GetProperty("unread_count").GetInt32());
        Assert.Equal(world.Owner.ToString(), (await assigned.DataAsync()).GetProperty("assigned_user_id").GetString());
        Assert.Equal(1, (await mine.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal("resolved", (await shown.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.NotEqual(Guid.Parse(thread), Guid.Parse(other));
        Assert.Equal("resolved", stored.Status);
        Assert.Equal(0, stored.UnreadCount);
        Assert.Null(stored.AssignedUserId);
    }

    /// <summary>A reply is sent once, stored with its outcome and shown in the timeline.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reply_IsSentAndStored()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniReply");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await AccountAsync(owner, new { channel_type = "telegram_bot", display_name = "Bot", credentials = new { bot_token = "123456:bot-token" } });
        var thread = await SeedThreadAsync(world.Tenant, new() { AccountId = account, PreferredChannel = OmniChannelTypes.Telegram, RecipientTelegramChatId = "777" });

        using var sent = await owner.PostIdempotentAsync($"{Threads}/{thread}/reply", new { body = "Hello there" }, "omni-reply-0001");
        using var repeated = await owner.PostIdempotentAsync($"{Threads}/{thread}/reply", new { body = "Hello there" }, "omni-reply-0001");
        using var empty = await owner.PostJsonAsync($"{Threads}/{thread}/reply", new { body = string.Empty });
        factory.Provider.Refuse = true;
        using var refused = await owner.PostJsonAsync($"{Threads}/{thread}/reply", new { body = "Again" });
        factory.Provider.Refuse = false;
        using var timeline = await owner.GetAtAsync($"{Threads}/{thread}/messages");
        using var shown = await owner.GetAtAsync($"{Threads}/{thread}");
        var first = await sent.DataAsync(HttpStatusCode.Created);
        var failed = await refused.DataAsync(HttpStatusCode.Created);
        var view = await shown.DataAsync();
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.OmniMessages.IgnoreQueryFilters().Where(m => m.ThreadId == Guid.Parse(thread)).ToListAsync());

        Assert.Equal("delivered", first.GetProperty("delivery_status").GetString());
        Assert.Equal("failed", failed.GetProperty("delivery_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(2, (await timeline.DataAsync()).GetArrayLength());
        Assert.Equal("pending_customer", view.GetProperty("status").GetString());
        Assert.Equal("Again", view.GetProperty("last_message_preview").GetString());
        Assert.Equal(2, stored.Count);
        Assert.All(stored, m => Assert.Equal(world.Tenant, m.TenantId));
        Assert.Single(factory.Provider.Calls, c => c.Contains("Hello there", StringComparison.Ordinal));
    }

    /// <summary>A closed WhatsApp window, a missing account and an opt-out refuse the reply before any call.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reply_IsGuarded()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniGuard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await AccountAsync(owner, new { channel_type = "whatsapp_cloud_api_meta", display_name = "WA", waba_phone_number_id = "42", credentials = new { access_token = "wa-access-token" } });
        var closed = await SeedThreadAsync(world.Tenant, WhatsApp(account, "+41790000001"));
        var orphan = await SeedThreadAsync(world.Tenant, WhatsApp(account: null, "+41790000002"));
        var stopped = await SeedThreadAsync(world.Tenant, WhatsApp(account, "+41790000003", DateTime.UtcNow));
        using var consent = await owner.PostJsonAsync(Consents, Consent("079 000 00 03"));
        var consentId = (await consent.DataAsync()).Id();
        using var optOut = await owner.PostJsonAsync($"{Consents}/{consentId}/opt-out", new { reason = "STOP" });

        using var late = await owner.PostJsonAsync($"{Threads}/{closed}/reply", new { body = "Too late" });
        using var noAccount = await owner.PostJsonAsync($"{Threads}/{orphan}/reply", new { body = "No account" });
        using var blocked = await owner.PostJsonAsync($"{Threads}/{stopped}/reply", new { body = "Opted out" });
        using var compliance = await owner.GetAtAsync($"{Threads}/{stopped}/compliance");
        using var unconfigured = await owner.GetAtAsync($"{Threads}/{orphan}/compliance");
        var state = await compliance.DataAsync();
        var messages = await factory.InGlobalScopeAsync(ctx => ctx.OmniMessages.IgnoreQueryFilters().CountAsync(m => m.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.OK, optOut.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAccount.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.True(state.GetProperty("opted_out").GetBoolean());
        Assert.False(state.GetProperty("utility_allowed").GetBoolean());
        Assert.Contains("omnichannel.compliance.opted_out_blocked", state.GetProperty("warnings").GetRawText(), StringComparison.Ordinal);
        Assert.Equal("CH", state.GetProperty("jurisdiction").GetString());
        Assert.Equal("generic", (await unconfigured.DataAsync()).GetProperty("strategy").GetString());
        Assert.Equal(0, messages);
    }

    /// <summary>Consents are recorded once per number and channel, lifted by a new opt-in and validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consents_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniConsent");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var recorded = await owner.PostJsonAsync(Consents, Consent("079 222 33 44"));
        var id = (await recorded.DataAsync()).Id();
        using var optOut = await owner.PostJsonAsync($"{Consents}/{id}/opt-out", new { });
        var out1 = await optOut.DataAsync();
        using var again = await owner.PostJsonAsync(Consents, Consent("+41792223344"));
        var back = await again.DataAsync();
        using var listed = await reader.GetAtAsync($"{Consents}?phone_e164=0792223344");
        using var badPhone = await owner.PostJsonAsync(Consents, Consent("12"));
        using var badChannel = await owner.PostJsonAsync(Consents, new { phone_e164 = "0792223344", channel_type = "fax", utility_opt_in = true, marketing_opt_in = false, consent_source = "form" });
        using var badContact = await owner.PostJsonAsync(Consents, new { phone_e164 = "0792223344", channel_type = "sms", contact_id = Guid.NewGuid(), utility_opt_in = true, marketing_opt_in = false, consent_source = "form" });
        using var unknown = await owner.PostJsonAsync($"{Consents}/{Guid.NewGuid()}/opt-out", new { });
        using var forbidden = await reader.PostJsonAsync(Consents, Consent("0792223344"));
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.OmniContactConsents.IgnoreQueryFilters().Where(c => c.TenantId == world.Tenant).ToListAsync());

        Assert.False(out1.GetProperty("utility_opt_in").GetBoolean());
        Assert.Equal(id, back.Id());
        Assert.True(back.GetProperty("utility_opt_in").GetBoolean());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPhone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChannel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badContact.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var only = Assert.Single(stored);
        Assert.Equal("+41792223344", only.PhoneE164);
        Assert.Null(only.OptedOutAt);
    }

    private static object Consent(string phone) =>
        new { phone_e164 = phone, channel_type = "whatsapp", utility_opt_in = true, marketing_opt_in = false, consent_source = "form" };

    private static async Task<Guid?> AccountAsync(HttpClient owner, object body) =>
        Guid.Parse((await owner.CreateAsync(Root + "/accounts", body)).Id());

    private static OmniConversationThread WhatsApp(Guid? account, string phone, DateTime? lastInbound = null) =>
        new() { AccountId = account, PreferredChannel = OmniChannelTypes.WhatsApp, RecipientPhoneE164 = phone, LastInboundAt = lastInbound };

    private Task<OmniConversationThread> StoredThreadAsync(string id) =>
        factory.InGlobalScopeAsync(ctx => ctx.OmniConversationThreads.IgnoreQueryFilters().SingleAsync(t => t.Id == Guid.Parse(id)));

    private Task<string> SeedThreadAsync(Guid tenant, OmniConversationThread thread, string? contactName = null) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            if (contactName is not null)
            {
                var contact = new Contact(ContactTypes.Customer, "CH");
                contact.SetLegalProfile(legalType: null, contactName, firstName: null, lastName: null);
                contact.AssignTenant(tenant);
                _ = ctx.Add(contact);
                _ = await ctx.SaveChangesAsync();
                thread.ContactId = contact.Id;
            }

            thread.LastMessageAt = DateTime.UtcNow;
            thread.AssignTenant(tenant);
            _ = ctx.Add(thread);
            _ = await ctx.SaveChangesAsync();
            return thread.Id.ToString();
        });
}
