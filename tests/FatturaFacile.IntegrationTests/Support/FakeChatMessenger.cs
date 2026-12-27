// <copyright file="FakeChatMessenger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.CollaborationWorkspace;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Records what would have been written to the chats.</summary>
public sealed class FakeChatMessenger : IChatMessenger
{
    /// <summary>Gets the cards sent.</summary>
    public IList<ApprovalCardContent> Sent { get; } = [];

    /// <summary>Gets the cards replaced.</summary>
    public IList<ApprovalCardContent> Updated { get; } = [];

    /// <summary>Gets the private answers to clicks.</summary>
    public IList<string> Responses { get; } = [];

    /// <summary>Gets the dialogs opened.</summary>
    public IList<ReasonModal> Modals { get; } = [];

    /// <inheritdoc/>
    public Task<ChatMessageRef?> SendCardAsync(WorkspaceConnection connection, string externalUserId, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        Sent.Add(card);
        return Task.FromResult<ChatMessageRef?>(new ChatMessageRef("D1", "1700.1"));
    }

    /// <inheritdoc/>
    public Task<bool> UpdateCardAsync(WorkspaceConnection connection, ChatMessageRef message, ApprovalCardContent card, CancellationToken cancellationToken)
    {
        Updated.Add(card);
        return Task.FromResult(true);
    }

    /// <inheritdoc/>
    public Task SendTextAsync(WorkspaceConnection connection, string channelId, string text, string? threadId, CancellationToken cancellationToken) => Task.CompletedTask;

    /// <inheritdoc/>
    public Task UnfurlAsync(WorkspaceConnection connection, ChatMessageRef message, IReadOnlyDictionary<string, ChatPreview> previews, CancellationToken cancellationToken) => Task.CompletedTask;

    /// <inheritdoc/>
    public Task OpenReasonModalAsync(WorkspaceConnection connection, string triggerId, ReasonModal modal, CancellationToken cancellationToken)
    {
        Modals.Add(modal);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task RespondAsync(string responseUrl, string text, CancellationToken cancellationToken)
    {
        Responses.Add(text);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public JsonObject RenderAdaptiveCard(ApprovalCardContent card) => [];

    /// <inheritdoc/>
    public JsonObject RenderPreview(ChatPreview preview) => [];
}
