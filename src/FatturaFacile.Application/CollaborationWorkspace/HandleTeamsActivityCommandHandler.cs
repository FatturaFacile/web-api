// <copyright file="HandleTeamsActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.CollaborationWorkspace;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="HandleTeamsActivityCommand"/>: card actions, link unfurling and questions.</summary>
/// <param name="sender">The mediator.</param>
/// <param name="actors">The companies of the workspaces.</param>
/// <param name="conversations">The previews and answers.</param>
/// <param name="workspaces">The workspace credentials.</param>
/// <param name="integrations">The connected workspaces.</param>
/// <param name="vault">The token vault.</param>
/// <param name="cards">The cards.</param>
/// <param name="messenger">The platforms.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class HandleTeamsActivityCommandHandler(
    ISender sender,
    ChatActors actors,
    ChatConversations conversations,
    WorkspaceIntegrations workspaces,
    IRepository<WorkspaceIntegration> integrations,
    WorkspaceTokenVault vault,
    ApprovalCards cards,
    IChatMessenger messenger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<HandleTeamsActivityCommand, JsonObject>
{
    private const string ServiceUrlKey = "service_url";

    private const string CardType = "application/vnd.microsoft.card.adaptive";

    /// <inheritdoc/>
    public Task<JsonObject> Handle(HandleTeamsActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JsonObject> HandleCoreAsync(HandleTeamsActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = request.Activity;
        var directory = CallbackJson.Text(activity, "channelData", "tenant", "id") is { Length: > 0 } channel
            ? channel
            : CallbackJson.Text(activity, "conversation", "tenantId");
        var user = CallbackJson.Text(activity, "from", "aadObjectId");
        if (await actors.EnterAsync(WorkspacePlatforms.Teams, directory, user, cancellationToken).ConfigureAwait(false) is not { } integration)
        {
            return [];
        }

        await RememberAsync(integration, CallbackJson.Text(activity, "serviceUrl"), cancellationToken).ConfigureAwait(false);
        var type = CallbackJson.Text(activity, "type");
        var name = CallbackJson.Text(activity, "name");
        if (string.Equals(type, "invoke", StringComparison.Ordinal) && string.Equals(name, "adaptiveCard/action", StringComparison.Ordinal))
        {
            return await CardActionAsync(request, CallbackJson.At(activity, "value", "action", "data"), directory, user, inline: true, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(type, "invoke", StringComparison.Ordinal) && string.Equals(name, "composeExtension/queryLink", StringComparison.Ordinal))
        {
            return await QueryLinkAsync(user, CallbackJson.Text(activity, "value", "url"), cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(type, "message", StringComparison.Ordinal))
        {
            return [];
        }

        var value = CallbackJson.At(activity, "value");
        if (CallbackJson.Text(value, "delivery_id").Length > 0)
        {
            return await CardActionAsync(request, value, directory, user, inline: false, cancellationToken).ConfigureAwait(false);
        }

        var question = CallbackJson.Text(activity, "text");
        var conversation = CallbackJson.Text(activity, "conversation", "id");
        if (user.Length > 0 && conversation.Length > 0 && !string.IsNullOrWhiteSpace(question))
        {
            var answer = await conversations.AnswerAsync(WorkspacePlatforms.Teams, user, question, cancellationToken).ConfigureAwait(false);
            await messenger.SendTextAsync(workspaces.ConnectionOf(integration), conversation, answer, CallbackJson.Text(activity, "id"), cancellationToken).ConfigureAwait(false);
        }

        return [];
    }

    /// <summary>Keeps the service address the cards are sent to; the token of the activity vouches for it.</summary>
    /// <param name="integration">The workspace.</param>
    /// <param name="serviceUrl">The address of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    private async Task RememberAsync(WorkspaceIntegration integration, string serviceUrl, CancellationToken cancellationToken)
    {
        if (!serviceUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || string.Equals(vault.Open(integration.ProtectedTokens).GetValueOrDefault(ServiceUrlKey), serviceUrl, StringComparison.Ordinal))
        {
            return;
        }

        integration.ProtectedTokens = vault.Merge(integration.ProtectedTokens, new Dictionary<string, string>(StringComparer.Ordinal) { [ServiceUrlKey] = serviceUrl });
        integrations.Update(integration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<JsonObject> CardActionAsync(
        HandleTeamsActivityCommand request,
        JsonElement data,
        string directory,
        string user,
        bool inline,
        CancellationToken cancellationToken)
    {
        _ = Guid.TryParse(CallbackJson.Text(data, "delivery_id"), out var deliveryId);
        var click = new CardActionRequest
        {
            Platform = WorkspacePlatforms.Teams,
            DeliveryId = deliveryId,
            Action = CallbackJson.Text(data, "action"),
            Comment = CallbackJson.Text(data, "comment"),
            ExternalUserId = user,
            WorkspaceId = directory,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
        };
        var result = await sender.Send(new DecideByCardCommand(click), cancellationToken).ConfigureAwait(false);
        if (inline)
        {
            return new JsonObject
            {
                ["statusCode"] = 200,
                ["type"] = result.Card is null ? "application/vnd.microsoft.activity.message" : CardType,
                ["value"] = result.Card is null ? JsonValue.Create(result.Message) : messenger.RenderAdaptiveCard(result.Card),
            };
        }

        if (result.Card?.Status is { } status)
        {
            await cards.PushAsync(deliveryId, status, cancellationToken).ConfigureAwait(false);
        }

        return [];
    }

    private async Task<JsonObject> QueryLinkAsync(string user, string url, CancellationToken cancellationToken)
    {
        var previews = await conversations.PreviewAsync(WorkspacePlatforms.Teams, user, [url], cancellationToken).ConfigureAwait(false);
        if (!previews.TryGetValue(url, out var preview))
        {
            return [];
        }

        var card = messenger.RenderPreview(preview);
        return new JsonObject
        {
            ["composeExtension"] = new JsonObject
            {
                ["type"] = "result",
                ["attachmentLayout"] = "list",
                ["attachments"] = new JsonArray(new JsonObject
                {
                    ["contentType"] = CardType,
                    ["content"] = card,
                    ["preview"] = new JsonObject { ["contentType"] = CardType, ["content"] = card.DeepClone() },
                }),
            },
        };
    }
}
