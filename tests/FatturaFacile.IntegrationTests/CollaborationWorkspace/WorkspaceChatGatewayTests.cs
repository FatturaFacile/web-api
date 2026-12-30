// <copyright file="WorkspaceChatGatewayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Infrastructure.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CollaborationWorkspace;

/// <summary>The administrative calls of Slack and Teams against a scripted provider.</summary>
public sealed class WorkspaceChatGatewayTests
{
    private const string AccessAnswer = /*lang=json,strict*/ """{"access_token":"app-token"}""";

    [Theory]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":true}""", null)]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false,"error":"invalid_auth"}""", "Slack auth.test failed: invalid_auth")]
    [InlineData(HttpStatusCode.OK, "[]", "Slack auth.test failed: http_200")]
    [InlineData(HttpStatusCode.BadGateway, /*lang=json,strict*/ """{"ok":true}""", "Slack auth.test failed: http_502")]
    public async Task Check_Slack_ReportsTheReason(HttpStatusCode status, string answer, string? expected)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var reason = await Gateway(provider).CheckAsync(Slack(), CancellationToken.None);

        Assert.Equal(expected, reason);
        var request = Assert.Single(provider.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("https://slack.example.test/api/auth.test", request.Address.AbsoluteUri);
        Assert.Equal("Bearer xoxb", request.Authorization);
    }

    [Fact]
    public async Task Check_SlackWithoutBotToken_CallsNothing()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));

        var reason = await Gateway(provider).CheckAsync(Connection(WorkspacePlatforms.Slack), CancellationToken.None);

        Assert.Equal("The Slack workspace has no bot token.", reason);
        Assert.Empty(provider.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, AccessAnswer, null)]
    [InlineData(HttpStatusCode.OK, "{}", "Microsoft refused the application credentials.")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"access_token":""}""", "Microsoft refused the application credentials.")]
    [InlineData(HttpStatusCode.Unauthorized, AccessAnswer, "Microsoft refused the application credentials.")]
    public async Task Check_Teams_RequestsAnApplicationToken(HttpStatusCode status, string answer, string? expected)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var reason = await Gateway(provider).CheckAsync(Connection(WorkspacePlatforms.Teams), CancellationToken.None);

        Assert.Equal(expected, reason);
        var request = Assert.Single(provider.Requests);
        Assert.Equal("https://login.example.test/botframework.com/oauth2/v2.0/token", request.Address.AbsoluteUri);
        Assert.Equal("ms-client", request.Form()["client_id"]);
    }

    [Fact]
    public async Task Check_TeamsUnreachable_SaysSo()
    {
        using var provider = new ScriptedProviderHandler(_ => throw new HttpRequestException("down"));

        var reason = await Gateway(provider).CheckAsync(Connection(WorkspacePlatforms.Teams), CancellationToken.None);

        Assert.Equal("Microsoft sign-in could not be reached.", reason);
    }

    [Theory]
    [InlineData("", "secret")]
    [InlineData("client", " ")]
    public async Task Check_TeamsNotConfigured_CallsNothing(string clientId, string secret)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(AccessAnswer));
        var settings = WorkspaceSettings.Create();
        settings.Teams.ClientId = clientId;
        settings.Teams.ClientSecret = secret;
        var gateway = new WorkspaceChatGateway(new WorkspaceProviderHttp(provider), Options.Create(settings));

        var reason = await gateway.CheckAsync(Connection(WorkspacePlatforms.Teams), CancellationToken.None);

        Assert.Equal("The Microsoft application is not configured.", reason);
        Assert.Empty(provider.Requests);
    }

    [Fact]
    public async Task Channels_Slack_KeepsNamedChannels()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(
            /*lang=json,strict*/ """{"ok":true,"channels":[{"id":"C1","name":"general"},{"id":"C2"},{"name":"no-id"},"text"]}"""));

        var channels = await Gateway(provider).ChannelsAsync(Slack(), CancellationToken.None);

        var channel = Assert.Single(channels);
        Assert.Equal("C1", channel.Id);
        Assert.Equal("#general", channel.Name);
        Assert.StartsWith("https://slack.example.test/api/conversations.list?", provider.Requests[0].Address.AbsoluteUri, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ """{"ok":true}""")]
    [InlineData(/*lang=json,strict*/ """{"ok":true,"channels":{}}""")]
    public async Task Channels_SlackWithoutAList_AreEmpty(string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer));

        var channels = await Gateway(provider).ChannelsAsync(Slack(), CancellationToken.None);

        Assert.Empty(channels);
    }

    [Theory]
    [InlineData(HttpStatusCode.Forbidden, /*lang=json,strict*/ """{"ok":true}""")]
    [InlineData(HttpStatusCode.OK, /*lang=json,strict*/ """{"ok":false}""")]
    public async Task Channels_SlackRefused_Throws(HttpStatusCode status, string answer)
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer(answer, status));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(() => Gateway(provider).ChannelsAsync(Slack(), CancellationToken.None));

        Assert.Equal("collab_ws_platform_unreachable", exception.Code);
        Assert.Equal("The platform cannot be reached: Slack refused the channel list.", exception.Message);
    }

    [Fact]
    public async Task Channels_SlackWithoutBotToken_Throws()
    {
        using var provider = new ScriptedProviderHandler(_ => ScriptedProviderHandler.Answer("{}"));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => Gateway(provider).ChannelsAsync(Connection(WorkspacePlatforms.Slack), CancellationToken.None));

        Assert.Equal("The platform cannot be reached: the Slack workspace has no bot token.", exception.Message);
        Assert.Empty(provider.Requests);
    }

    [Fact]
    public async Task Channels_Teams_JoinsTeamAndChannelNames()
    {
        using var provider = new ScriptedProviderHandler(request => request.Address.AbsolutePath switch
        {
            var p when p.EndsWith("/token", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(AccessAnswer),
            var p when p.EndsWith("/groups", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(
                /*lang=json,strict*/ """{"value":[{"id":"g1","displayName":"Sales"},{"displayName":"No id"},{"id":"g2"}]}"""),
            var p when p.EndsWith("/g1/channels", StringComparison.Ordinal) => ScriptedProviderHandler.Answer(
                /*lang=json,strict*/ """{"value":[{"id":"c1","displayName":"General"},{"id":"c2"},{"displayName":"No id"}]}"""),
            _ => ScriptedProviderHandler.Answer(/*lang=json,strict*/ """{"value":[{"id":"c3","displayName":"Ops"}]}"""),
        });

        var channels = await Gateway(provider).ChannelsAsync(Connection(WorkspacePlatforms.Teams), CancellationToken.None);

        Assert.Equal(["c1:Sales / General", "c3: / Ops"], channels.Select(c => c.Id + ":" + c.Name));
        Assert.Equal("https://login.example.test/tenant/oauth2/v2.0/token", provider.Requests[0].Address.AbsoluteUri);
        Assert.Equal("https://graph.microsoft.com/.default", provider.Requests[0].Form()["scope"]);
        Assert.Contains("resourceProvisioningOptions/Any(x:x eq 'Team')", provider.Requests[1].Target, StringComparison.Ordinal);
        Assert.Equal("Bearer app-token", provider.Requests[1].Authorization);
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, HttpStatusCode.OK, "The platform cannot be reached: Microsoft refused the application credentials.")]
    [InlineData(HttpStatusCode.OK, HttpStatusCode.Forbidden, "The platform cannot be reached: Microsoft Graph refused the team list.")]
    public async Task Channels_TeamsRefused_Throws(HttpStatusCode tokenStatus, HttpStatusCode teamsStatus, string message)
    {
        using var provider = new ScriptedProviderHandler(request => request.Address.AbsolutePath.EndsWith("/token", StringComparison.Ordinal)
            ? ScriptedProviderHandler.Answer(AccessAnswer, tokenStatus)
            : ScriptedProviderHandler.Answer("{}", teamsStatus));

        var exception = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => Gateway(provider).ChannelsAsync(Connection(WorkspacePlatforms.Teams), CancellationToken.None));

        Assert.Equal(message, exception.Message);
    }

    private static WorkspaceConnection Slack() =>
        new(WorkspacePlatforms.Slack, "T1", new Dictionary<string, string>(StringComparer.Ordinal) { ["bot_access_token"] = "xoxb" });

    private static WorkspaceConnection Connection(string platform) => new(platform, "tenant", new Dictionary<string, string>(StringComparer.Ordinal));

    private static WorkspaceChatGateway Gateway(ScriptedProviderHandler provider) =>
        new(new WorkspaceProviderHttp(provider), Options.Create(WorkspaceSettings.Create()));
}
