// <copyright file="WorkspaceChatGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CollaborationWorkspace;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>The administrative calls of Slack (Web API) and Teams (Bot Framework and Graph).</summary>
/// <param name="http">The provider calls.</param>
/// <param name="options">The applications of the installation.</param>
public sealed class WorkspaceChatGateway(WorkspaceProviderHttp http, IOptions<CollaborationWorkspaceOptions> options) : IWorkspaceChatGateway
{
    private const string BotToken = "bot_access_token";

    private const string BotDirectory = "botframework.com";

    private const string GraphScope = "https://graph.microsoft.com/.default";

    private const int MaxTeams = 20;

    /// <inheritdoc/>
    public Task<string?> CheckAsync(WorkspaceConnection connection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        return CheckCoreAsync(connection, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkspaceChannelDto>> ChannelsAsync(WorkspaceConnection connection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        return string.Equals(connection.Platform, WorkspacePlatforms.Slack, StringComparison.Ordinal)
            ? SlackChannelsAsync(connection, cancellationToken)
            : TeamsChannelsAsync(connection, cancellationToken);
    }

    private static UpstreamFailureException Unreachable(string reason) =>
        new("collab_ws_platform_unreachable", "The platform cannot be reached: " + reason);

    private static bool IsOk(JsonElement body) =>
        body.ValueKind == JsonValueKind.Object && body.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.True;

    private static JsonElement[] Items(JsonElement body, string name) =>
        body.ValueKind == JsonValueKind.Object && body.TryGetProperty(name, out var list) && list.ValueKind == JsonValueKind.Array
            ? [.. list.EnumerateArray()]
            : [];

    private async Task<string?> CheckCoreAsync(WorkspaceConnection connection, CancellationToken cancellationToken)
    {
        if (!string.Equals(connection.Platform, WorkspacePlatforms.Slack, StringComparison.Ordinal))
        {
            var (_, error) = await ApplicationTokenAsync(BotDirectory, options.Value.Teams.BotTokenScope, cancellationToken).ConfigureAwait(false);
            return error;
        }

        if (!connection.Tokens.TryGetValue(BotToken, out var bot))
        {
            return "The Slack workspace has no bot token.";
        }

        var (status, body) = await http.InvokeAsync(WorkspaceProviderHttp.Join(options.Value.Slack.ApiBaseUrl, "auth.test"), bot, cancellationToken).ConfigureAwait(false);
        if (status == 200 && IsOk(body))
        {
            return null;
        }

        var reason = WorkspaceProviderHttp.Text(body, "error") ?? ("http_" + status.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return "Slack auth.test failed: " + reason;
    }

    private async Task<(string? Token, string? Error)> ApplicationTokenAsync(string directory, string scope, CancellationToken cancellationToken)
    {
        var app = options.Value.Teams;
        if (string.IsNullOrWhiteSpace(app.ClientId) || string.IsNullOrWhiteSpace(app.ClientSecret))
        {
            return (null, "The Microsoft application is not configured.");
        }

        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = app.ClientId,
            ["client_secret"] = app.ClientSecret,
            ["scope"] = scope,
        };
        var address = WorkspaceProviderHttp.Join(app.LoginBaseUrl, Uri.EscapeDataString(directory) + "/oauth2/v2.0/token");
        var (status, body) = await http.SubmitAsync(address, form, cancellationToken).ConfigureAwait(false);
        if (status == 200 && WorkspaceProviderHttp.Text(body, "access_token") is { Length: > 0 } token)
        {
            return (token, null);
        }

        var error = status == 0 ? "Microsoft sign-in could not be reached." : "Microsoft refused the application credentials.";
        return (null, error);
    }

    private async Task<IReadOnlyList<WorkspaceChannelDto>> SlackChannelsAsync(WorkspaceConnection connection, CancellationToken cancellationToken)
    {
        if (!connection.Tokens.TryGetValue(BotToken, out var bot))
        {
            throw Unreachable("the Slack workspace has no bot token.");
        }

        var address = WorkspaceProviderHttp.Join(options.Value.Slack.ApiBaseUrl, "conversations.list?types=public_channel%2Cprivate_channel&exclude_archived=true&limit=200");
        var (status, body) = await http.ReadAsync(address, bot, cancellationToken).ConfigureAwait(false);
        if (status != 200 || !IsOk(body))
        {
            throw Unreachable("Slack refused the channel list.");
        }

        List<WorkspaceChannelDto> channels = [];
        foreach (var channel in Items(body, "channels"))
        {
            if (WorkspaceProviderHttp.Text(channel, "id") is { } id && WorkspaceProviderHttp.Text(channel, "name") is { } name)
            {
                channels.Add(new WorkspaceChannelDto { Id = id, Name = "#" + name });
            }
        }

        return channels;
    }

    private async Task<IReadOnlyList<WorkspaceChannelDto>> TeamsChannelsAsync(WorkspaceConnection connection, CancellationToken cancellationToken)
    {
        var (token, error) = await ApplicationTokenAsync(connection.WorkspaceId, GraphScope, cancellationToken).ConfigureAwait(false);
        if (token is null)
        {
            throw Unreachable(error!);
        }

        var graph = options.Value.Teams.GraphBaseUrl;
        var filter = Uri.EscapeDataString("resourceProvisioningOptions/Any(x:x eq 'Team')");
        var teamsAddress = WorkspaceProviderHttp.Join(graph, "groups?$filter=" + filter + "&$select=id,displayName&$top=" + MaxTeams.ToString(System.Globalization.CultureInfo.InvariantCulture));
        var (status, teams) = await http.ReadAsync(teamsAddress, token, cancellationToken).ConfigureAwait(false);
        if (status != 200)
        {
            throw Unreachable("Microsoft Graph refused the team list.");
        }

        List<WorkspaceChannelDto> channels = [];
        foreach (var team in Items(teams, "value"))
        {
            if (WorkspaceProviderHttp.Text(team, "id") is not { } teamId)
            {
                continue;
            }

            var channelAddress = WorkspaceProviderHttp.Join(graph, "teams/" + Uri.EscapeDataString(teamId) + "/channels?$select=id,displayName");
            var (_, list) = await http.ReadAsync(channelAddress, token, cancellationToken).ConfigureAwait(false);
            var teamName = WorkspaceProviderHttp.Text(team, "displayName");
            foreach (var channel in Items(list, "value"))
            {
                if (WorkspaceProviderHttp.Text(channel, "id") is { } id && WorkspaceProviderHttp.Text(channel, "displayName") is { } name)
                {
                    channels.Add(new WorkspaceChannelDto { Id = id, Name = teamName + " / " + name });
                }
            }
        }

        return channels;
    }
}
