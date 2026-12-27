// <copyright file="ConversationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The states of an inbox conversation.</summary>
public static class ConversationStatuses
{
    /// <summary>Waiting for the company.</summary>
    public const string Open = "open";

    /// <summary>Waiting for the counterparty.</summary>
    public const string Pending = "pending";

    /// <summary>Settled; a new message opens it again.</summary>
    public const string Resolved = "resolved";

    /// <summary>Ended; a new message starts another conversation.</summary>
    public const string Closed = "closed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Pending, Resolved, Closed];
}
