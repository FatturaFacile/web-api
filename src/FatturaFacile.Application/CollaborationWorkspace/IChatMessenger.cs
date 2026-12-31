// <copyright file="IChatMessenger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Writes to Microsoft Teams and Slack. Failures are answered, never raised: the ERP record never depends on the chat.</summary>
public interface IChatMessenger
{
    /// <summary>Sends an approval card to one person.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="externalUserId">The person on the platform.</param>
    /// <param name="card">The card.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message, or null when nothing was delivered.</returns>
    public Task<ChatMessageRef?> SendCardAsync(WorkspaceConnection connection, string externalUserId, ApprovalCardContent card, CancellationToken cancellationToken);

    /// <summary>Replaces a card that was sent.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="message">The message.</param>
    /// <param name="card">The card.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the platform accepted it.</returns>
    public Task<bool> UpdateCardAsync(WorkspaceConnection connection, ChatMessageRef message, ApprovalCardContent card, CancellationToken cancellationToken);

    /// <summary>Posts a text to a channel or chat.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="channelId">The channel or chat.</param>
    /// <param name="text">The text.</param>
    /// <param name="threadId">The thread to answer in.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendTextAsync(WorkspaceConnection connection, string channelId, string text, string? threadId, CancellationToken cancellationToken);

    /// <summary>Attaches previews to the links of a Slack message.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="message">The message that carries the links.</param>
    /// <param name="previews">The previews by address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task UnfurlAsync(WorkspaceConnection connection, ChatMessageRef message, IReadOnlyDictionary<string, ChatPreview> previews, CancellationToken cancellationToken);

    /// <summary>Opens the rejection reason dialog of Slack.</summary>
    /// <param name="connection">The workspace.</param>
    /// <param name="triggerId">The trigger of the click.</param>
    /// <param name="modal">The dialog.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenReasonModalAsync(WorkspaceConnection connection, string triggerId, ReasonModal modal, CancellationToken cancellationToken);

    /// <summary>Answers a Slack click privately through its response address; addresses outside Slack are ignored.</summary>
    /// <param name="responseUrl">The address of the click.</param>
    /// <param name="text">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RespondAsync(string responseUrl, string text, CancellationToken cancellationToken);

    /// <summary>Renders a card as an Adaptive Card.</summary>
    /// <param name="card">The card.</param>
    /// <returns>The Adaptive Card.</returns>
    public JsonObject RenderAdaptiveCard(ApprovalCardContent card);

    /// <summary>Renders a link preview as an Adaptive Card.</summary>
    /// <param name="preview">The preview.</param>
    /// <returns>The Adaptive Card.</returns>
    public JsonObject RenderPreview(ChatPreview preview);
}
