// <copyright file="DunningNoticeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The statuses of a dunning notice.</summary>
public static class DunningNoticeStatuses
{
    /// <summary>Created, not sent.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting in a batch to be sent.</summary>
    public const string Queued = "queued";

    /// <summary>Handed to the channel.</summary>
    public const string Sent = "sent";

    /// <summary>Delivered, confirmed by a PEC delivery receipt.</summary>
    public const string Delivered = "delivered";

    /// <summary>The delivery failed.</summary>
    public const string Failed = "failed";

    /// <summary>Withdrawn before it was sent.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the statuses a notice can still be sent from.</summary>
    public static IReadOnlyList<string> Sendable { get; } = [Draft, Queued, Failed];

    /// <summary>Gets the statuses a notice can be cancelled from.</summary>
    public static IReadOnlyList<string> Cancellable { get; } = [Draft, Queued, Failed];

    /// <summary>Gets the statuses a notice can be put into a batch from.</summary>
    public static IReadOnlyList<string> Batchable { get; } = [Draft, Failed];
}
