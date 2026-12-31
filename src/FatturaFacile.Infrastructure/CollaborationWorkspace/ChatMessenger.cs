// <copyright file="ChatMessenger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.CollaborationWorkspace;
using FatturaFacile.Domain.CollaborationWorkspace;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>Slack Web API and Bot Framework over HTTP.</summary>
/// <param name="http">The provider calls.</param>
/// <param name="options">The settings.</param>
/// <param name="logger">The log.</param>
public sealed partial class ChatMessenger(WorkspaceProviderHttp http, IOptions<CollaborationWorkspaceOptions> options, ILogger<ChatMessenger> logger) : IChatMessenger
{
    private const string BotDirectory = "botframework.com";

    private const string CardType = "application/vnd.microsoft.card.adaptive";

    private const string SlackResponseHost = "hooks.slack.com";

    /// <inheritdoc/>
    public Task<ChatMessageRef?> SendCardAsync(WorkspaceConnection connection, string externalUserId, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(card);
        return IsSlack(connection)
            ? SendSlackCardAsync(connection, externalUserId, card, cancellationToken)
            : SendTeamsCardAsync(connection, externalUserId, card, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> UpdateCardAsync(WorkspaceConnection connection, ChatMessageRef message, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(card);
        return UpdateCoreAsync(connection, message, card, cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendTextAsync(WorkspaceConnection connection, string channelId, string text, string? threadId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (IsSlack(connection))
        {
            var message = new JsonObject { ["channel"] = channelId, ["text"] = text };
            if (threadId is not null)
            {
                message["thread_ts"] = threadId;
            }

            return SlackAsync(connection, "chat.postMessage", message, cancellationToken);
        }

        var activity = new JsonObject { ["type"] = "message", ["text"] = text };
        return BotAsync(connection, HttpMethod.Post, "v3/conversations/" + Uri.EscapeDataString(channelId) + "/activities", activity, cancellationToken);
    }

    /// <inheritdoc/>
    public Task UnfurlAsync(WorkspaceConnection connection, ChatMessageRef message, IReadOnlyDictionary<string, ChatPreview> previews, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(previews);
        var unfurls = new JsonObject();
        foreach (var (url, preview) in previews)
        {
            unfurls[url] = new JsonObject { ["title"] = preview.Title, ["title_link"] = preview.Url, ["text"] = preview.Text };
        }

        return SlackAsync(connection, "chat.unfurl", new JsonObject { ["channel"] = message.ChannelId, ["ts"] = message.MessageId, ["unfurls"] = unfurls }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task OpenReasonModalAsync(WorkspaceConnection connection, string triggerId, ReasonModal modal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(modal);
        var view = new JsonObject
        {
            ["type"] = "modal",
            ["callback_id"] = HandleSlackInteractionCommandHandler.ModalCallbackId,
            ["private_metadata"] = modal.DeliveryId.ToString(),
            ["title"] = Plain(modal.Title),
            ["submit"] = Plain(modal.Submit),
            ["close"] = Plain(modal.Cancel),
            ["blocks"] = new JsonArray([Input("reason_block", "reason", modal.Label)]),
        };
        return SlackAsync(connection, "views.open", new JsonObject { ["trigger_id"] = triggerId, ["view"] = view }, cancellationToken);
    }

    /// <inheritdoc/>
    public Task RespondAsync(string responseUrl, string text, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(responseUrl, UriKind.Absolute, out var address)
            || !string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
            || !string.Equals(address.Host, SlackResponseHost, StringComparison.OrdinalIgnoreCase))
        {
            return Task.CompletedTask;
        }

        var body = new JsonObject { ["response_type"] = "ephemeral", ["replace_original"] = false, ["text"] = text };
        return http.SendJsonAsync(HttpMethod.Post, address, bearer: null, body, cancellationToken);
    }

    /// <inheritdoc/>
    public JsonObject RenderAdaptiveCard(ApprovalCardContent card)
    {
        ArgumentNullException.ThrowIfNull(card);
        List<JsonNode> blocks =
        [
            new JsonObject { ["type"] = "TextBlock", ["text"] = card.Title, ["weight"] = "Bolder", ["wrap"] = true },
            new JsonObject
            {
                ["type"] = "FactSet",
                ["facts"] = new JsonArray([.. card.Facts.Select(f => (JsonNode)new JsonObject { ["title"] = f.Label, ["value"] = f.Value })]),
            },
        ];
        List<JsonNode> actions = [];
        if (card.Status is null)
        {
            blocks.Add(new JsonObject { ["type"] = "Input.Text", ["id"] = "comment", ["label"] = card.CommentLabel, ["isMultiline"] = true });
            actions.Add(Execute(card, "approve", card.ApproveLabel));
            actions.Add(Execute(card, "reject", card.RejectLabel));
        }
        else
        {
            blocks.Add(new JsonObject { ["type"] = "TextBlock", ["text"] = card.Status, ["wrap"] = true });
        }

        actions.Add(new JsonObject { ["type"] = "Action.OpenUrl", ["title"] = card.OpenLabel, ["url"] = card.Url });
        return Adaptive([.. blocks], [.. actions]);
    }

    /// <inheritdoc/>
    public JsonObject RenderPreview(ChatPreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        JsonNode[] blocks =
        [
            new JsonObject { ["type"] = "TextBlock", ["text"] = preview.Title, ["weight"] = "Bolder", ["wrap"] = true },
            new JsonObject { ["type"] = "TextBlock", ["text"] = preview.Text, ["wrap"] = true },
        ];
        JsonNode[] actions = [new JsonObject { ["type"] = "Action.OpenUrl", ["title"] = preview.Title, ["url"] = preview.Url }];
        return Adaptive([.. blocks], [.. actions]);
    }

    private static bool IsSlack(WorkspaceConnection connection) => string.Equals(connection.Platform, WorkspacePlatforms.Slack, StringComparison.Ordinal);

    private static JsonObject Adaptive(JsonArray body, JsonArray actions) => new()
    {
        ["type"] = "AdaptiveCard",
        ["version"] = "1.4",
        ["body"] = body,
        ["actions"] = actions,
    };

    private static JsonObject Execute(ApprovalCardContent card, string action, string title) => new()
    {
        ["type"] = "Action.Execute",
        ["title"] = title,
        ["verb"] = action,
        ["data"] = new JsonObject { ["delivery_id"] = card.DeliveryId.ToString(), ["action"] = action },
    };

    private static JsonObject Plain(string text) => new() { ["type"] = "plain_text", ["text"] = text };

    private static JsonObject Input(string block, string action, string label) => new()
    {
        ["type"] = "input",
        ["block_id"] = block,
        ["optional"] = true,
        ["label"] = Plain(label),
        ["element"] = new JsonObject { ["type"] = "plain_text_input", ["action_id"] = action, ["multiline"] = true, ["max_length"] = 1000 },
    };

    private static JsonObject Button(ApprovalCardContent card, string action, string label, string style) => new()
    {
        ["type"] = "button",
        ["action_id"] = action,
        ["style"] = style,
        ["text"] = Plain(label),
        ["value"] = card.DeliveryId.ToString(),
    };

    private static JsonArray SlackBlocks(ApprovalCardContent card)
    {
        var text = "*" + card.Title + "*\n" + string.Join('\n', card.Facts.Select(f => f.Label + ": " + f.Value)) + "\n<" + card.Url + "|" + card.OpenLabel + ">";
        List<JsonNode> blocks = [new JsonObject { ["type"] = "section", ["text"] = new JsonObject { ["type"] = "mrkdwn", ["text"] = text } }];
        if (card.Status is null)
        {
            blocks.Add(Input("comment_block", "comment", card.CommentLabel));
            blocks.Add(new JsonObject
            {
                ["type"] = "actions",
                ["elements"] = new JsonArray([Button(card, "approve", card.ApproveLabel, "primary"), Button(card, "reject", card.RejectLabel, "danger")]),
            });
        }
        else
        {
            blocks.Add(new JsonObject { ["type"] = "section", ["text"] = Plain(card.Status) });
        }

        return [.. blocks];
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The chat platform refused {Operation} with status {Status}")]
    private static partial void LogRefused(ILogger logger, string operation, int status);

    private JsonObject CardActivity(ApprovalCardContent card) => new()
    {
        ["type"] = "message",
        ["attachments"] = new JsonArray([new JsonObject { ["contentType"] = CardType, ["content"] = RenderAdaptiveCard(card) }]),
    };

    private Uri ServiceAddress(WorkspaceConnection connection, string path) => WorkspaceProviderHttp.Join(
        connection.Tokens.TryGetValue("service_url", out var stored) && Uri.TryCreate(stored, UriKind.Absolute, out var address) ? address : options.Value.Teams.ServiceUrl,
        path);

    private async Task<JsonElement?> SlackAsync(WorkspaceConnection connection, string method, JsonObject body, CancellationToken cancellationToken)
    {
        if (!connection.Tokens.TryGetValue("bot_access_token", out var bot))
        {
            return null;
        }

        var address = WorkspaceProviderHttp.Join(options.Value.Slack.ApiBaseUrl, method);
        var (status, answer) = await http.SendJsonAsync(HttpMethod.Post, address, bot, body, cancellationToken).ConfigureAwait(false);
        if (status == 200 && answer.ValueKind == JsonValueKind.Object && answer.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.True)
        {
            return answer;
        }

        LogRefused(logger, method, status);
        return null;
    }

    private async Task<JsonElement?> BotAsync(WorkspaceConnection connection, HttpMethod method, string path, JsonObject body, CancellationToken cancellationToken)
    {
        var app = options.Value.Teams;
        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = app.ClientId,
            ["client_secret"] = app.ClientSecret,
            ["scope"] = app.BotTokenScope,
        };
        var (tokenStatus, token) = await http.SubmitAsync(WorkspaceProviderHttp.Join(app.LoginBaseUrl, BotDirectory + "/oauth2/v2.0/token"), form, cancellationToken).ConfigureAwait(false);
        if (tokenStatus != 200 || WorkspaceProviderHttp.Text(token, "access_token") is not { Length: > 0 } bearer)
        {
            LogRefused(logger, "token", tokenStatus);
            return null;
        }

        var (status, answer) = await http.SendJsonAsync(method, ServiceAddress(connection, path), bearer, body, cancellationToken).ConfigureAwait(false);
        if (status is >= 200 and < 300)
        {
            return answer;
        }

        LogRefused(logger, path, status);
        return null;
    }

    private async Task<ChatMessageRef?> SendSlackCardAsync(WorkspaceConnection connection, string externalUserId, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        var message = new JsonObject { ["channel"] = externalUserId, ["text"] = card.Title, ["blocks"] = SlackBlocks(card) };
        return await SlackAsync(connection, "chat.postMessage", message, cancellationToken).ConfigureAwait(false) is { } answer
            && WorkspaceProviderHttp.Text(answer, "channel") is { } channel
            && WorkspaceProviderHttp.Text(answer, "ts") is { } ts
                ? new ChatMessageRef(channel, ts)
                : null;
    }

    private async Task<ChatMessageRef?> SendTeamsCardAsync(WorkspaceConnection connection, string externalUserId, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        var conversation = new JsonObject
        {
            ["isGroup"] = false,
            ["bot"] = new JsonObject { ["id"] = "28:" + options.Value.Teams.ClientId },
            ["members"] = new JsonArray([new JsonObject { ["id"] = externalUserId }]),
            ["tenantId"] = connection.WorkspaceId,
            ["channelData"] = new JsonObject { ["tenant"] = new JsonObject { ["id"] = connection.WorkspaceId } },
        };
        if (await BotAsync(connection, HttpMethod.Post, "v3/conversations", conversation, cancellationToken).ConfigureAwait(false) is not { } opened
            || WorkspaceProviderHttp.Text(opened, "id") is not { } chat)
        {
            return null;
        }

        var path = "v3/conversations/" + Uri.EscapeDataString(chat) + "/activities";
        return await BotAsync(connection, HttpMethod.Post, path, CardActivity(card), cancellationToken).ConfigureAwait(false) is { } posted
            && WorkspaceProviderHttp.Text(posted, "id") is { } id
                ? new ChatMessageRef(chat, id)
                : null;
    }

    private async Task<bool> UpdateCoreAsync(WorkspaceConnection connection, ChatMessageRef message, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        if (IsSlack(connection))
        {
            var update = new JsonObject { ["channel"] = message.ChannelId, ["ts"] = message.MessageId, ["text"] = card.Title, ["blocks"] = SlackBlocks(card) };
            return await SlackAsync(connection, "chat.update", update, cancellationToken).ConfigureAwait(false) is not null;
        }

        var path = "v3/conversations/" + Uri.EscapeDataString(message.ChannelId) + "/activities/" + Uri.EscapeDataString(message.MessageId);
        return await BotAsync(connection, HttpMethod.Put, path, CardActivity(card), cancellationToken).ConfigureAwait(false) is not null;
    }
}
