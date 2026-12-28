// <copyright file="CommunicationInboxTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The inbox routes of communication and the inbound e-mail webhook.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CommunicationInboxTests(CommunicationFactory factory) : IClassFixture<CommunicationFactory>
{
    private const string Root = "/api/v1/communication";

    private const string Conversations = Root + "/conversations";

    private const string Secret = "inbound-test-secret";

    /// <summary>Messages of one sender gather in one conversation that is assigned, answered, resolved and reopened.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Conversation_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CommInbox");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await owner.CreateAsync($"{Conversations}/inbound", new { channel = "email", address = "Anna@Example.com", subject = "Help", body = "One" });
        var second = await owner.CreateAsync($"{Conversations}/inbound", new { channel = "email", address = "anna@example.com", body = "Two" });
        var id = first.GetProperty("conversation_id").GetString();
        using var members = await owner.GetAtAsync($"{Root}/assignees");
        var member = (await members.DataAsync())[0].Id();
        using var assigned = await owner.PostJsonAsync($"{Conversations}/{id}/assign", new { user_id = member });
        using var stranger = await owner.PostJsonAsync($"{Conversations}/{id}/assign", new { user_id = Guid.NewGuid() });
        using var noUser = await owner.PostJsonAsync($"{Conversations}/{id}/assign", new { });
        using var unread = await owner.GetAtAsync($"{Conversations}?unread=1&assigned_to={member}&channel=email&status=open");
        using var shown = await owner.GetAtAsync($"{Conversations}/{id}");
        var reply = await owner.CreateAsync($"{Conversations}/{id}/reply", new { body = "Answer" });
        using var afterReply = await owner.GetAtAsync($"{Conversations}/{id}");
        using var resolved = await owner.PostJsonAsync($"{Conversations}/{id}/status", new { status = "resolved" });
        _ = await owner.CreateAsync($"{Conversations}/inbound", new { channel = "email", address = "anna@example.com", body = "Three" });
        using var reopened = await owner.GetAtAsync($"{Conversations}/{id}");
        using var read = await owner.PostJsonAsync($"{Conversations}/{id}/read", new { });
        using var closed = await owner.PostJsonAsync($"{Conversations}/{id}/status", new { status = "closed" });
        using var replyClosed = await owner.PostJsonAsync($"{Conversations}/{id}/reply", new { body = "Late" });
        using var badStatus = await owner.PostJsonAsync($"{Conversations}/{id}/status", new { status = "new" });
        var later = await owner.CreateAsync($"{Conversations}/inbound", new { channel = "email", address = "anna@example.com", body = "Four" });
        using var badFilter = await owner.GetAtAsync($"{Conversations}?assigned_to=me");
        using var badMessage = await owner.PostJsonAsync($"{Conversations}/inbound", new { channel = "fax" });
        var logs = await factory.InGlobalScopeAsync(ctx => ctx.DeliveryLogs.IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ToListAsync());

        Assert.Equal(id, second.GetProperty("conversation_id").GetString());
        Assert.NotEqual(id, later.GetProperty("conversation_id").GetString());
        Assert.Equal(member, (await assigned.DataAsync()).GetProperty("assigned_to").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noUser.StatusCode);
        Assert.Equal(1, (await unread.DataAsync()).GetArrayLength());
        var conversation = await shown.DataAsync();
        Assert.Equal(2, conversation.GetProperty("messages").GetArrayLength());
        Assert.Equal(2, conversation.GetProperty("unread_count").GetInt32());
        Assert.Equal("simulated", reply.GetProperty("delivery_status").GetString());
        Assert.Equal("pending", (await afterReply.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        Assert.Equal("open", (await reopened.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(0, (await read.DataAsync()).GetProperty("unread_count").GetInt32());
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replyClosed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMessage.StatusCode);
        Assert.Equal(DeliveryMessageTypes.Conversation, Assert.Single(logs).MessageType);
    }

    /// <summary>Readers cannot write, anonymous callers are refused and another company sees nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbox_IsProtected()
    {
        var world = await factory.SeedCatalogWorldAsync("CommInboxAccess");
        var other = await factory.SeedCatalogWorldAsync("CommInboxOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreigner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var message = await owner.CreateAsync($"{Conversations}/inbound", new { channel = "sms", address = "+41791112233", body = "Hi" });
        var id = message.GetProperty("conversation_id").GetString();

        using var readable = await reader.GetAtAsync($"{Conversations}/{id}");
        using var forbidden = await reader.PostJsonAsync($"{Conversations}/{id}/read", new { });
        using var unauthorized = await anonymous.GetAtAsync(Conversations);
        using var hidden = await foreigner.GetAtAsync($"{Conversations}/{id}");
        using var hiddenReply = await foreigner.PostJsonAsync($"{Conversations}/{id}/reply", new { body = "x" });
        using var list = await foreigner.GetAtAsync(Conversations);

        Assert.Equal(HttpStatusCode.OK, readable.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenReply.StatusCode);
        Assert.Equal(0, (await list.DataAsync()).GetArrayLength());
    }

    /// <summary>A signed webhook call records the e-mail once; other calls are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhook_RecordsSignedEmailsOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("CommWebhook");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();
        using var saved = await owner.PutJsonAsync($"{Root}/channels/email", new { driver = "mail", credentials = new { inbound_secret = Secret } });
        var channel = (await saved.DataAsync()).Id();
        var route = $"/api/v1/webhooks/communication/email/{channel}";
        const string body = /*lang=json,strict*/ "{\"from\":\"carla@example.com\",\"from_name\":\"Carla\",\"text\":\"Hello\"}";

        var sentAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        using var accepted = await PostSignedAsync(anonymous, route, body, Secret, sentAt);
        using var replayed = await PostSignedAsync(anonymous, route, body, Secret, sentAt);
        using var forged = await PostSignedAsync(anonymous, route, body, "wrong");
        using var invalid = await PostSignedAsync(anonymous, route, /*lang=json,strict*/ "{\"from\":\"nobody\"}", Secret);
        using var notJson = await PostSignedAsync(anonymous, route, "not json", Secret);
        using var unknown = await PostSignedAsync(anonymous, $"/api/v1/webhooks/communication/email/{Guid.NewGuid()}", body, Secret);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationConversationMessages.IgnoreQueryFilters().Where(m => m.TenantId == world.Tenant).ToListAsync());

        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, replayed.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notJson.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(ConversationDirections.Inbound, Assert.Single(stored).Direction);
    }

    private static async Task<HttpResponseMessage> PostSignedAsync(HttpClient client, string route, string body, string secret, string? timestamp = null)
    {
        var time = timestamp ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(route, UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("X-Timestamp", time);
        request.Headers.Add("X-Signature", InboundEmailSignature.Compute(secret, time, Encoding.UTF8.GetBytes(body)));
        return await client.SendAsync(request);
    }
}
