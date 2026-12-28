// <copyright file="ApprovalCardStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollaborationWorkspace;

/// <summary>Where an interactive approval card stands.</summary>
public static class ApprovalCardStates
{
    /// <summary>Waiting for a click.</summary>
    public const string PendingAction = "pending_action";

    /// <summary>Approved in the chat.</summary>
    public const string ApprovedInChat = "approved_in_chat";

    /// <summary>Rejected in the chat.</summary>
    public const string RejectedInChat = "rejected_in_chat";

    /// <summary>Closed without a decision in the chat.</summary>
    public const string Expired = "expired";

    /// <summary>The longest state value.</summary>
    public const int MaxLength = 30;

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [PendingAction, ApprovedInChat, RejectedInChat, Expired];
}
