// <copyright file="CollaborationCalendarAndWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using MediatR;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The calendar bindings, the synchronisation, the approval cards and the callbacks of Slack and Teams.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CollaborationCalendarAndWebhookTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collaboration";

    private const string Hooks = "/api/v1/webhooks/collaboration";

    private const string Secret = "signing-secret";

    /// <summary>Bindings are private, validated, unique and synchronised; provider failures are reported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Calendars_BindSynchroniseAndRemove()
    {
        var providers = new FakeWorkspaceProviders { Result = Workspace("G1", tokens: false) };
        var calendars = new FakeCalendarGateway();
        await using var host = Host(providers, calendars, new FakeChatMessenger());
        var world = await factory.SeedCatalogWorldAsync("CollabWsCalendar");
        using var owner = await SignInAsync(host.CreateClient(), world.OwnerEmail);
        var (_, colleagueEmail) = await factory.AddMemberAsync(world.Tenant, "calendar-colleague", TenantRoles.Member);
        using var colleague = await SignInAsync(host.CreateClient(), colleagueEmail);
        using var anonymous = host.CreateClient();
        anonymous.BaseAddress = new Uri("https://localhost");
        var body = new { provider = CalendarProviders.GoogleCalendar, external_calendar_id = "cal-1", sync_tax_deadlines = true };

        using var unsigned = await anonymous.GetAtAsync(Root + "/calendar-bindings");
        using var unlinked = await owner.PostJsonAsync(Root + "/calendar-bindings", body);
        await ConnectAsync(owner, "google");
        providers.Result = Person("G1", "me", refresh: true);
        await LinkAsync(owner, "google");

        using var listed = await owner.GetAtAsync(Root + "/calendar-providers/google_calendar/calendars");
        using var unknownProvider = await owner.GetAtAsync(Root + "/calendar-providers/icq/calendars");
        using var invalid = await owner.PostJsonAsync(Root + "/calendar-bindings", new { provider = "icq" });
        using var missing = await owner.PostJsonAsync(Root + "/calendar-bindings", new { provider = CalendarProviders.GoogleCalendar, external_calendar_id = "nope" });
        using var created = await owner.PostJsonAsync(Root + "/calendar-bindings", body);
        using var duplicate = await owner.PostJsonAsync(Root + "/calendar-bindings", body);
        var id = (await created.DataAsync()).GetProperty("id").GetGuid();
        using var index = await owner.GetAtAsync(Root + "/calendar-bindings");
        using var others = await colleague.GetAtAsync(Root + "/calendar-bindings");
        using var hidden = await colleague.PostJsonAsync($"{Root}/calendar-bindings/{id}/sync-now", new { });
        using var updated = await owner.PatchJsonAsync($"{Root}/calendar-bindings/{id}", new { sync_direction = CalendarSyncDirections.ErpToCalendarOnly });
        using var synced = await owner.PostJsonAsync($"{Root}/calendar-bindings/{id}/sync-now", new { });

        // Only a binding that reads the calendar calls the provider when nothing changed in the ERP
        using var restored = await owner.PatchJsonAsync($"{Root}/calendar-bindings/{id}", new { sync_direction = CalendarSyncDirections.BiDirectional });
        calendars.Fail = true;
        using var failed = await owner.PostJsonAsync($"{Root}/calendar-bindings/{id}/sync-now", new { });
        using var unreachable = await owner.GetAtAsync(Root + "/calendar-providers/google_calendar/calendars");
        using var removed = await owner.DeleteAtAsync($"{Root}/calendar-bindings/{id}");
        using var gone = await owner.DeleteAtAsync($"{Root}/calendar-bindings/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownProvider.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(1, (await index.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await others.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(CalendarSyncDirections.ErpToCalendarOnly, (await updated.DataAsync()).GetProperty("sync_direction").GetString());
        Assert.Equal(0, (await synced.DataAsync()).GetProperty("report").GetProperty("failed").GetInt32());
        Assert.Equal("Down.", (await failed.DataAsync()).GetProperty("report").GetProperty("error").GetString());
        Assert.Equal(HttpStatusCode.BadGateway, unreachable.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A callback without a valid signature or token is refused; a signed verification is answered.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhooks_AreAuthenticated()
    {
        await using var host = Host(new FakeWorkspaceProviders(), new FakeCalendarGateway(), new FakeChatMessenger());
        using var client = host.CreateClient();
        client.BaseAddress = new Uri("https://localhost");
        const string Verification = /*lang=json,strict*/ """{"type":"url_verification","challenge":"abc"}""";

        using var forged = await PostAsync(client, Hooks + "/slack/events", Verification, "application/json", "wrong");
        using var stale = await PostAsync(client, Hooks + "/slack/events", Verification, "application/json", Secret, DateTimeOffset.UtcNow.AddHours(-1));
        using var verified = await PostAsync(client, Hooks + "/slack/events", Verification, "application/json", Secret);
        using var malformed = await PostAsync(client, Hooks + "/slack/events", "[", "application/json", Secret);
        using var forgedInteraction = await PostAsync(client, Hooks + "/slack/interactions", "payload={}", "application/x-www-form-urlencoded", "wrong");
        using var empty = await PostAsync(client, Hooks + "/slack/interactions", "other=1", "application/x-www-form-urlencoded", Secret);
        using var teams = await client.PostAsync(new Uri(Hooks + "/teams/messages", UriKind.Relative), new StringContent(/*lang=json,strict*/ """{"type":"message"}""", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, stale.StatusCode);
        Assert.Equal(/*lang=json,strict*/ """{"challenge":"abc"}""", await verified.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, forgedInteraction.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, teams.StatusCode);
    }

    /// <summary>A waiting approval reaches the chat once; only its addressee decides it, once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ApprovalCard_IsSentAndDecidedOnce()
    {
        var providers = new FakeWorkspaceProviders { Result = Workspace("T1") };
        var chat = new FakeChatMessenger();
        await using var host = Host(providers, new FakeCalendarGateway(), chat);
        var world = await factory.SeedPurchasesWorldAsync("CollabWsCard");
        using var owner = await SignInAsync(host.CreateClient(), world.OwnerEmail);
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "requester", TenantRoles.Member);
        using var requester = await SignInAsync(host.CreateClient(), email);
        await ConnectAsync(owner, "slack");
        providers.Result = Person("T1", "U1");
        await LinkAsync(owner, "slack");
        using var defined = await owner.PostJsonAsync("/api/v1/workflows/definitions", new
        {
            code = "CARD",
            name = "Order approval",
            target_entity_type = "purchase_order",
            publish = true,
            nodes = new object[]
            {
                new { node_key = "start", name = "Start", node_type = "start" },
                new { node_key = "manager", name = "Manager", node_type = "approval", assignee_type = "direct_user", assignee_id = world.Owner.ToString() },
                new { node_key = "end", name = "End", node_type = "end" },
            },
            transitions = new[] { new { from = "start", to = "manager", action_trigger = "start" }, new { from = "manager", to = "end", action_trigger = "approved" } },
        });
        var order = (await requester.CreatePurchaseOrderAsync(world.Supplier)).Id();
        using var started = await requester.PostJsonAsync("/api/v1/workflows/instances", new { workflow_code = "CARD", approvable_type = "purchase_order", approvable_id = order });
        Assert.Equal(HttpStatusCode.Created, started.StatusCode);

        var first = await DispatchAsync(host.Services, world.Tenant);
        var second = await DispatchAsync(host.Services, world.Tenant);
        var card = Assert.Single(chat.Sent);
        using var stranger = await InteractAsync(owner, "U2", card.DeliveryId, "approve");
        using var reasonAsked = await InteractAsync(owner, "U1", card.DeliveryId, "reject");
        using var approved = await InteractAsync(owner, "U1", card.DeliveryId, "approve");
        using var again = await InteractAsync(owner, "U1", card.DeliveryId, "approve");

        Assert.Equal(1, first);
        Assert.Equal(0, second);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Single(chat.Modals);
        Assert.Equal(2, chat.Responses.Count);
        Assert.Single(chat.Updated);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ApprovalCardDeliveries.IgnoreQueryFilters().SingleAsync(d => d.Id == card.DeliveryId));
        Assert.Equal(ApprovalCardStates.ApprovedInChat, stored.CardState);
        var step = await factory.InGlobalScopeAsync(ctx => ctx.Set<Domain.Workflows.WorkflowInstanceStep>().IgnoreQueryFilters().SingleAsync(s => s.Id == stored.ApprovalStepId));
        Assert.Equal("approved", step.Status);
    }

    private static WorkspaceOAuthResult Workspace(string id, bool tokens = true) => new()
    {
        WorkspaceId = id,
        WorkspaceName = "Acme",
        BotUserId = "B1",
        WorkspaceTokens = tokens ? new Dictionary<string, string>(StringComparer.Ordinal) { ["bot_access_token"] = "xoxb-test" } : [],
    };

    private static WorkspaceOAuthResult Person(string workspace, string user, bool refresh = false) => new()
    {
        WorkspaceId = workspace,
        ExternalUserId = user,
        ExternalEmail = "person@example.test",
        UserTokens = refresh ? new Dictionary<string, string>(StringComparer.Ordinal) { ["refresh_token"] = "r" } : [],
    };

    private static async Task<HttpClient> SignInAsync(HttpClient client, string email)
    {
        client.BaseAddress = new Uri("https://localhost");
        return await client.AuthorizeAsync(email);
    }

    private static async Task<string> StateAsync(HttpClient client, string platform, string purpose)
    {
        using var response = await client.PostJsonAsync($"{Root}/oauth/{platform}/authorize-url", new { purpose });
        return (await response.DataAsync()).GetProperty("state").GetString()!;
    }

    private static async Task ConnectAsync(HttpClient client, string platform)
    {
        var state = await StateAsync(client, platform, "workspace");
        using var response = await client.PostJsonAsync($"{Root}/oauth/{platform}/callback", new { code = "c", state });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task LinkAsync(HttpClient client, string platform)
    {
        var state = await StateAsync(client, platform, "identity");
        using var response = await client.PostJsonAsync(Root + "/identity/link", new { platform, code = "c", state });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<int> DispatchAsync(IServiceProvider services, Guid tenant)
    {
        await using var scope = services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenant);
        return await scope.ServiceProvider.GetRequiredService<ISender>().Send(new DispatchApprovalCardsCommand());
    }

    private static Task<HttpResponseMessage> InteractAsync(HttpClient client, string user, Guid delivery, string action)
    {
        var payload = JsonSerializer.Serialize(new
        {
            type = "block_actions",
            trigger_id = "trigger",
            response_url = "https://hooks.slack.com/actions/x",
            team = new { id = "T1" },
            user = new { id = user },
            actions = new[] { new { action_id = action, value = delivery.ToString() } },
        });
        return PostAsync(client, Hooks + "/slack/interactions", "payload=" + Uri.EscapeDataString(payload), "application/x-www-form-urlencoded", Secret);
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path, string body, string contentType, string secret, DateTimeOffset? at = null)
    {
        var timestamp = (at ?? DateTimeOffset.UtcNow).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(path, UriKind.Relative)) { Content = new StringContent(body, Encoding.UTF8, contentType) };
        var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes("v0:" + timestamp + ":" + body));
        request.Headers.Add("X-Slack-Request-Timestamp", timestamp);
        request.Headers.Add("X-Slack-Signature", "v0=" + Convert.ToHexStringLower(signature));
        return await client.SendAsync(request);
    }

    private Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> Host(FakeWorkspaceProviders providers, FakeCalendarGateway calendars, FakeChatMessenger chat) =>
        factory.WithWebHostBuilder(builder =>
        {
            _ = builder.UseSetting("CollaborationWorkspace:Worker:Enabled", "false");
            _ = builder.ConfigureTestServices(services =>
            {
                _ = services.AddSingleton<IWorkspaceOAuthGateway>(providers);
                _ = services.AddSingleton<IWorkspaceChatGateway>(providers);
                _ = services.AddSingleton<ICalendarGateway>(calendars);
                _ = services.AddSingleton<IChatMessenger>(chat);
                _ = services.Configure<CollaborationWorkspaceOptions>(o =>
                {
                    o.Slack.ClientId = "slack-test-client";
                    o.Slack.SigningSecret = Secret;
                    o.Google.ClientId = "google-test-client";
                });
            });
        });
}
