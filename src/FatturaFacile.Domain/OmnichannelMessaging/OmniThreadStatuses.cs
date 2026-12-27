// <copyright file="OmniThreadStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The states of a conversation.</summary>
public static class OmniThreadStatuses
{
    /// <summary>Waiting for the operators.</summary>
    public const string Open = "open";

    /// <summary>Waiting for the customer.</summary>
    public const string PendingCustomer = "pending_customer";

    /// <summary>Resolved.</summary>
    public const string Resolved = "resolved";

    /// <summary>Archived.</summary>
    public const string Archived = "archived";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, PendingCustomer, Resolved, Archived];
}
