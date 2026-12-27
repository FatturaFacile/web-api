// <copyright file="HandleSlackEventCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="HandleSlackEventCommand"/>: URL verification, shared links, mentions and direct messages.</summary>
/// <param name="security">The redelivery memory.</param>
/// <param name="actors">The companies of the workspaces.</param>
/// <param name="conversations">The previews and answers.</param>
/// <param name="workspaces">The workspace credentials.</param>
/// <param name="messenger">The platforms.</param>
public sealed class HandleSlackEventCommandHandler(
    IWorkspaceWebhookSecurity security,
    ChatActors actors,
    ChatConversations conversations,
    WorkspaceIntegrations workspaces,
    IChatMessenger messenger)
    : IRequestHandler<HandleSlackEventCommand, JsonObject>
{
    /// <inheritdoc/>
    public Task<JsonObject> Handle(HandleSlackEventCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Payload, cancellationToken);
    }

    private static JsonObject Ok() => new() { ["ok"] = true };

    private static bool IsFromPerson(JsonElement body, string user) => user.Length > 0 && CallbackJson.Text(body, "bot_id").Length == 0;

    private static List<string> LinksOf(JsonElement body)
    {
        var links = CallbackJson.At(body, "links");
        if (links.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        using var each = links.EnumerateArray();
        List<string> urls = [];
        while (each.MoveNext())
        {
            if (CallbackJson.Text(each.Current, "url") is { Length: > 0 } url)
            {
                urls.Add(url);
            }
        }

        return urls;
    }

    private async Task<JsonObject> HandleCoreAsync(JsonElement payload, CancellationToken cancellationToken)
    {
        var type = CallbackJson.Text(payload, "type");
        if (string.Equals(type, "url_verification", StringComparison.Ordinal))
        {
            return new JsonObject { ["challenge"] = CallbackJson.Text(payload, "challenge") };
        }

        var eventId = CallbackJson.Text(payload, "event_id");
        var body = CallbackJson.At(payload, "event");
        var workspace = CallbackJson.Text(payload, "team_id");
        var user = CallbackJson.Text(body, "user");
        if (!string.Equals(type, "event_callback", StringComparison.Ordinal) || !IsFromPerson(body, user) || (eventId.Length > 0 && !security.FirstSight(eventId)))
        {
            return Ok();
        }

        if (await actors.EnterAsync(WorkspacePlatforms.Slack, workspace, user, cancellationToken).ConfigureAwait(false) is not { } integration)
        {
            return Ok();
        }

        var connection = workspaces.ConnectionOf(integration);
        var channel = CallbackJson.Text(body, "channel");
        var kind = CallbackJson.Text(body, "type");
        if (string.Equals(kind, "link_shared", StringComparison.Ordinal))
        {
            var urls = LinksOf(body);
            var previews = await conversations.PreviewAsync(WorkspacePlatforms.Slack, user, urls, cancellationToken).ConfigureAwait(false);
            if (previews.Count > 0)
            {
                await messenger.UnfurlAsync(connection, new ChatMessageRef(channel, CallbackJson.Text(body, "message_ts")), previews, cancellationToken).ConfigureAwait(false);
            }

            return Ok();
        }

        var mention = string.Equals(kind, "app_mention", StringComparison.Ordinal);
        var direct = string.Equals(kind, "message", StringComparison.Ordinal)
            && string.Equals(CallbackJson.Text(body, "channel_type"), "im", StringComparison.Ordinal)
            && CallbackJson.Text(body, "subtype").Length == 0;
        var question = CallbackJson.Text(body, "text");
        if ((mention || direct) && channel.Length > 0 && !string.IsNullOrWhiteSpace(question))
        {
            var answer = await conversations.AnswerAsync(WorkspacePlatforms.Slack, user, question, cancellationToken).ConfigureAwait(false);
            var thread = CallbackJson.Text(body, "thread_ts") is { Length: > 0 } parent ? parent : CallbackJson.Text(body, "ts");
            await messenger.SendTextAsync(connection, channel, answer, mention ? thread : null, cancellationToken).ConfigureAwait(false);
        }

        return Ok();
    }
}
