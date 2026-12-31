// <copyright file="OmniApprovalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The approval states of a template.</summary>
public static class OmniApprovalStatuses
{
    /// <summary>Not submitted.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for the provider.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>Approved.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Approved, Rejected];
}
