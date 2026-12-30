// <copyright file="HandleSlackInteractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.CollaborationWorkspace;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Handles <see cref="HandleSlackInteractionCommand"/>.</summary>
/// <param name="sender">The mediator.</param>
/// <param name="actors">The companies of the workspaces.</param>
/// <param name="cards">The cards.</param>
/// <param name="workspaces">The workspace credentials.</param>
/// <param name="messenger">The platforms.</param>
public sealed class HandleSlackInteractionCommandHandler(
    ISender sender,
    ChatActors actors,
    ApprovalCards cards,
    WorkspaceIntegrations workspaces,
    IChatMessenger messenger)
    : IRequestHandler<HandleSlackInteractionCommand, JsonObject>
{
    /// <summary>The identifier of the rejection reason dialog.</summary>
    public const string ModalCallbackId = "approval_reject_modal";

    /// <inheritdoc/>
    public Task<JsonObject> Handle(HandleSlackInteractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var type = CallbackJson.Text(request.Payload, "type");
        return type switch
        {
            "block_actions" => ButtonAsync(request, cancellationToken),
            "view_submission" => ReasonAsync(request, cancellationToken),
            _ => Task.FromResult(new JsonObject()),
        };
    }

    private static CardActionRequest Click(HandleSlackInteractionCommand request, Guid deliveryId, string action, string comment) => new()
    {
        Platform = WorkspacePlatforms.Slack,
        DeliveryId = deliveryId,
        Action = action,
        Comment = comment,
        ExternalUserId = CallbackJson.Text(request.Payload, "user", "id"),
        WorkspaceId = CallbackJson.Text(request.Payload, "team", "id"),
        IpAddress = request.IpAddress,
        UserAgent = request.UserAgent,
    };

    private async Task<JsonObject> ButtonAsync(HandleSlackInteractionCommand request, CancellationToken cancellationToken)
    {
        var payload = request.Payload;
        var action = CallbackJson.Text(payload, "actions", "0", "action_id");
        if (action is not ("approve" or "reject") || !Guid.TryParse(CallbackJson.Text(payload, "actions", "0", "value"), out var deliveryId))
        {
            return [];
        }

        var comment = CallbackJson.Text(payload, "state", "values", "comment_block", "comment", "value");
        var trigger = CallbackJson.Text(payload, "trigger_id");
        if (string.Equals(action, "reject", StringComparison.Ordinal) && string.IsNullOrWhiteSpace(comment) && trigger.Length > 0)
        {
            await OpenModalAsync(request, deliveryId, trigger, cancellationToken).ConfigureAwait(false);
            return [];
        }

        var result = await sender.Send(new DecideByCardCommand(Click(request, deliveryId, action, comment)), cancellationToken).ConfigureAwait(false);
        await ReflectAsync(deliveryId, result, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(result.Outcome, CardActionOutcomes.Processed, StringComparison.Ordinal))
        {
            await messenger.RespondAsync(CallbackJson.Text(payload, "response_url"), result.Message, cancellationToken).ConfigureAwait(false);
        }

        return [];
    }

    private async Task<JsonObject> ReasonAsync(HandleSlackInteractionCommand request, CancellationToken cancellationToken)
    {
        var payload = request.Payload;
        if (!string.Equals(CallbackJson.Text(payload, "view", "callback_id"), ModalCallbackId, StringComparison.Ordinal)
            || !Guid.TryParse(CallbackJson.Text(payload, "view", "private_metadata"), out var deliveryId))
        {
            return [];
        }

        var comment = CallbackJson.Text(payload, "view", "state", "values", "reason_block", "reason", "value");
        var result = await sender.Send(new DecideByCardCommand(Click(request, deliveryId, "reject", comment)), cancellationToken).ConfigureAwait(false);
        await ReflectAsync(deliveryId, result, cancellationToken).ConfigureAwait(false);
        return string.Equals(result.Outcome, CardActionOutcomes.Processed, StringComparison.Ordinal) || string.Equals(result.Outcome, CardActionOutcomes.AlreadyActioned, StringComparison.Ordinal)
            ? []
            : new JsonObject { ["response_action"] = "errors", ["errors"] = new JsonObject { ["reason_block"] = result.Message } };
    }

    private async Task OpenModalAsync(HandleSlackInteractionCommand request, Guid deliveryId, string trigger, CancellationToken cancellationToken)
    {
        var workspace = CallbackJson.Text(request.Payload, "team", "id");
        var user = CallbackJson.Text(request.Payload, "user", "id");
        if (await actors.EnterAsync(WorkspacePlatforms.Slack, workspace, user, cancellationToken).ConfigureAwait(false) is not { } integration)
        {
            return;
        }

        var modal = new ReasonModal(
            deliveryId,
            await cards.TextAsync("reject", "Reject", locale: null, cancellationToken).ConfigureAwait(false),
            await cards.TextAsync("reason", "Reason", locale: null, cancellationToken).ConfigureAwait(false),
            await cards.TextAsync("reject", "Reject", locale: null, cancellationToken).ConfigureAwait(false),
            await cards.TextAsync("cancel", "Cancel", locale: null, cancellationToken).ConfigureAwait(false));
        await messenger.OpenReasonModalAsync(workspaces.ConnectionOf(integration), trigger, modal, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReflectAsync(Guid deliveryId, CardActionResult result, CancellationToken cancellationToken)
    {
        if (result.Card?.Status is { } status)
        {
            await cards.PushAsync(deliveryId, status, cancellationToken).ConfigureAwait(false);
        }
    }
}
