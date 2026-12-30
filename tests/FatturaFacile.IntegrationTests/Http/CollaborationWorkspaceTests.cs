// <copyright file="CollaborationWorkspaceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The status, consent, link, integration and delivery routes of the collaboration workspace.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CollaborationWorkspaceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/collaboration";

    /// <summary>The consent connects the workspace once; the state is single use and bound to the purpose.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consent_ConnectsTheWorkspaceOnce()
    {
        var providers = new FakeWorkspaceProviders { Result = Workspace("T1") };
        await using var host = Host(providers);
        var world = await factory.SeedCatalogWorldAsync("CollabWsConsent");
        using var owner = await SignInAsync(host.CreateClient(), world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "collabwsconsent", TenantRoles.Member);
        using var member = await SignInAsync(host.CreateClient(), memberEmail);
        using var anonymous = host.CreateClient();
        anonymous.BaseAddress = new Uri("https://localhost");

        using var unsigned = await anonymous.GetAtAsync(Root + "/status");
        using var denied = await member.PostJsonAsync(Root + "/oauth/slack/authorize-url", new { });
        using var personal = await member.PostJsonAsync(Root + "/oauth/slack/authorize-url", new { purpose = "identity" });
        using var badPurpose = await owner.PostJsonAsync(Root + "/oauth/slack/authorize-url", new { purpose = "other" });
        using var unknown = await owner.PostJsonAsync(Root + "/oauth/icq/authorize-url", new { });
        using var unconfigured = await owner.PostJsonAsync(Root + "/oauth/google/authorize-url", new { });
        var state = await StateAsync(owner, "slack", "workspace");
        using var missing = await owner.PostJsonAsync(Root + "/oauth/slack/callback", new { });
        using var forged = await owner.PostJsonAsync(Root + "/oauth/slack/callback", new { code = "c", state = "forged" });
        using var deniedCallback = await member.PostJsonAsync(Root + "/oauth/slack/callback", new { code = "c", state });
        using var connected = await owner.PostJsonAsync(Root + "/oauth/slack/callback", new { code = "c", state });
        using var replayed = await owner.PostJsonAsync(Root + "/oauth/slack/callback", new { code = "c", state });
        providers.Result = null;
        var refusedState = await StateAsync(owner, "slack", "workspace");
        using var refused = await owner.PostJsonAsync(Root + "/oauth/slack/callback", new { code = "c", state = refusedState });
        using var status = await owner.GetAtAsync(Root + "/status");

        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, personal.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPurpose.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, forged.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCallback.StatusCode);
        var integration = (await connected.DataAsync()).GetProperty("integration");
        Assert.Equal("T1", integration.GetProperty("external_tenant_or_workspace_id").GetString());
        Assert.Equal("healthy", integration.GetProperty("last_health_status").GetString());
        Assert.True(integration.GetProperty("has_credentials").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replayed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        var body = await status.DataAsync();
        Assert.Equal(1, body.GetProperty("integrations").GetArrayLength());
        Assert.True(body.GetProperty("platforms").GetProperty(WorkspacePlatforms.Slack).GetProperty("configured").GetBoolean());
        Assert.False(body.GetProperty("platforms").GetProperty(WorkspacePlatforms.Google).GetProperty("configured").GetBoolean());
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.WorkspaceIntegrations.IgnoreQueryFilters().SingleAsync(i => i.TenantId == world.Tenant));
        Assert.DoesNotContain("xoxb", stored.ProtectedTokens, StringComparison.Ordinal);
    }

    /// <summary>A personal account links to the connected workspace only, belongs to one member and unlinks with its calendars.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Identity_LinksAndUnlinks()
    {
        var providers = new FakeWorkspaceProviders { Result = Workspace("T1") };
        await using var host = Host(providers);
        var world = await factory.SeedCatalogWorldAsync("CollabWsIdentity");
        using var owner = await SignInAsync(host.CreateClient(), world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "collabwsidentity", TenantRoles.Member);
        using var member = await SignInAsync(host.CreateClient(), memberEmail);

        var early = await StateAsync(member, "slack", "identity");
        using var notConnected = await member.PostJsonAsync(Root + "/identity/link", new { platform = "slack", code = "c", state = early });
        await ConnectAsync(owner, "slack");
        using var invalid = await member.PostJsonAsync(Root + "/identity/link", new { platform = "icq", code = "c", state = "s" });
        providers.Result = Person("OTHER", "U1");
        var mismatchState = await StateAsync(member, "slack", "identity");
        using var mismatch = await member.PostJsonAsync(Root + "/identity/link", new { platform = "slack", code = "c", state = mismatchState });
        providers.Result = Person("T1", "U1");
        var state = await StateAsync(member, "slack", "identity");
        using var linked = await member.PostJsonAsync(Root + "/identity/link", new { platform = "slack", code = "c", state });
        var ownerState = await StateAsync(owner, "slack", "identity");
        using var taken = await owner.PostJsonAsync(Root + "/identity/link", new { platform = "slack", code = "c", state = ownerState });
        var callbackState = await StateAsync(member, "slack", "identity");
        using var relinked = await member.PostJsonAsync(Root + "/oauth/slack/callback", new { purpose = "identity", code = "c", state = callbackState });
        using var unlinked = await member.DeleteAtAsync(Root + "/identity/unlink/slack");
        using var unknown = await member.DeleteAtAsync(Root + "/identity/unlink/icq");
        var remaining = await factory.InGlobalScopeAsync(ctx => ctx.WorkspaceUserIdentities.IgnoreQueryFilters().CountAsync(i => i.TenantId == world.Tenant && i.DeletedAt == null));

        Assert.Equal(HttpStatusCode.Conflict, notConnected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, mismatch.StatusCode);
        Assert.Equal("U1", (await linked.DataAsync()).GetProperty("external_user_id").GetString());
        Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
        Assert.Equal("identity", (await relinked.DataAsync()).GetProperty("purpose").GetString());
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(0, remaining);
    }

    /// <summary>The administration changes, checks and disconnects a workspace of its own company only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Integration_IsAdministered()
    {
        var providers = new FakeWorkspaceProviders { Result = Workspace("T1") };
        await using var host = Host(providers);
        var world = await factory.SeedCatalogWorldAsync("CollabWsAdmin");
        using var owner = await SignInAsync(host.CreateClient(), world.OwnerEmail);
        using var reader = await SignInAsync(host.CreateClient(), world.ReaderEmail);
        var id = await ConnectAsync(owner, "slack");
        var path = $"{Root}/integrations/{id}";
        var foreign = await SeedForeignAsync(world.Foreign);
        var card = await SeedCardAsync(world.Tenant, world.Owner);

        using var forbidden = await reader.PatchJsonAsync(path, new { default_alerts_channel_id = "C1" });
        using var updated = await owner.PatchJsonAsync(path, new { default_alerts_channel_id = "C1" });
        using var tooLong = await owner.PatchJsonAsync(path, new { default_alerts_channel_id = new string('c', 121) });
        using var other = await owner.PatchJsonAsync($"{Root}/integrations/{foreign}", new { default_alerts_channel_id = "C1" });
        using var channels = await owner.GetAtAsync(path + "/channels");
        providers.ChannelsFail = true;
        using var down = await owner.GetAtAsync(path + "/channels");
        providers.HealthError = "invalid_auth";
        using var checkedNow = await owner.PostJsonAsync(path + "/health-check", new { });
        using var foreignCheck = await owner.PostJsonAsync($"{Root}/integrations/{foreign}/health-check", new { });
        using var foreignChannels = await owner.GetAtAsync($"{Root}/integrations/{foreign}/channels");
        using var foreignDelete = await owner.DeleteAtAsync($"{Root}/integrations/{foreign}");
        using var deleted = await owner.DeleteAtAsync(path);
        using var gone = await owner.DeleteAtAsync(path);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.WorkspaceIntegrations.IgnoreQueryFilters().SingleAsync(i => i.Id == id));
        var closed = await factory.InGlobalScopeAsync(ctx => ctx.ApprovalCardDeliveries.IgnoreQueryFilters().SingleAsync(c => c.Id == card));

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("C1", (await updated.DataAsync()).GetProperty("default_alerts_channel_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(1, (await channels.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.BadGateway, down.StatusCode);
        var health = await checkedNow.DataAsync();
        Assert.Equal("failing", health.GetProperty("last_health_status").GetString());
        Assert.Equal("invalid_auth", health.GetProperty("last_health_error").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreignCheck.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignChannels.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Null(stored.ProtectedTokens);
        Assert.NotNull(stored.DeletedAt);
        Assert.Equal(ApprovalCardStates.Expired, closed.CardState);
    }

    /// <summary>The delivery log names the recipient, filters and stays within the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Deliveries_AreListedForAdministrators()
    {
        var world = await factory.SeedCatalogWorldAsync("CollabWsDeliveries");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await SeedCardAsync(world.Tenant, world.Owner);
        _ = await SeedCardAsync(world.Foreign, world.Owner);

        using var forbidden = await reader.GetAtAsync(Root + "/deliveries");
        using var all = await owner.GetAtAsync(Root + "/deliveries");
        using var matching = await owner.GetAtAsync($"{Root}/deliveries?platform_type={WorkspacePlatforms.Slack}&card_state=pending_action&recipient_user_id={world.Owner}&from=2020-01-01&to=2099-01-01");
        using var none = await owner.GetAtAsync(Root + "/deliveries?card_state=expired");
        using var unreadable = await owner.GetAtAsync(Root + "/deliveries?card_state=bogus&from=never");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var row = (await all.DataAsync()).EnumerateArray().Single();
        Assert.Equal(JsonValueKind.String, row.GetProperty("recipient_name").ValueKind);
        Assert.Equal(1, (await matching.DataAsync()).GetArrayLength());
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await unreadable.DataAsync()).GetArrayLength());
    }

    private static WorkspaceOAuthResult Workspace(string id) => new()
    {
        WorkspaceId = id,
        WorkspaceName = "Acme",
        BotUserId = "B1",
        WorkspaceTokens = new Dictionary<string, string>(StringComparer.Ordinal) { ["bot_access_token"] = "xoxb-test" },
    };

    private static WorkspaceOAuthResult Person(string workspace, string user) => new() { WorkspaceId = workspace, ExternalUserId = user, ExternalEmail = "person@example.test" };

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

    private static async Task<Guid> ConnectAsync(HttpClient client, string platform)
    {
        var state = await StateAsync(client, platform, "workspace");
        using var response = await client.PostJsonAsync($"{Root}/oauth/{platform}/callback", new { code = "c", state });
        return (await response.DataAsync()).GetProperty("integration").GetProperty("id").GetGuid();
    }

    private Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> Host(FakeWorkspaceProviders providers) =>
        factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IWorkspaceOAuthGateway>(providers);
            _ = services.AddSingleton<IWorkspaceChatGateway>(providers);
            _ = services.Configure<CollaborationWorkspaceOptions>(o =>
            {
                o.Slack.ClientId = "slack-test-client";
                o.Google.ClientId = string.Empty;
            });
        }));

    private Task<Guid> SeedForeignAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new WorkspaceIntegration { PlatformType = WorkspacePlatforms.Slack, ExternalWorkspaceId = "T9" };
            row.AssignTenant(tenant);
            _ = ctx.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });

    private Task<Guid> SeedCardAsync(Guid tenant, Guid recipient) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var row = new ApprovalCardDelivery { ApprovalInstanceId = Guid.NewGuid(), RecipientUserId = recipient, PlatformType = WorkspacePlatforms.Slack };
            row.AssignTenant(tenant);
            _ = ctx.Add(row);
            _ = await ctx.SaveChangesAsync();
            return row.Id;
        });
}
