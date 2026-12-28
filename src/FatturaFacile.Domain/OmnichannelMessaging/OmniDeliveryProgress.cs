// <copyright file="OmniDeliveryProgress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>Delivery states only move forward: a late "sent" never undoes "read".</summary>
public static class OmniDeliveryProgress
{
    private const int FailureRank = 2;
    private const int DeliveredRank = 3;
    private const int ReasonLength = 1000;

    /// <summary>Whether the state says the message reached the customer.</summary>
    /// <param name="status">The state.</param>
    /// <returns>True when delivered, read or replied.</returns>
    public static bool IsDeliveredOrBeyond(string status) => Rank(status) >= DeliveredRank;

    /// <summary>Applies a receipt to a message and stamps the matching times.</summary>
    /// <param name="message">The message.</param>
    /// <param name="status">The reported state.</param>
    /// <param name="at">When it happened.</param>
    /// <param name="failureReason">Why it failed.</param>
    /// <returns>Whether the message changed.</returns>
    public static bool Apply(OmniMessage message, string status, DateTime at, string? failureReason = null)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(status);
        var current = message.DeliveryStatus;
        var rank = Rank(status);
        var replaced = string.Equals(current, OmniDeliveryStatuses.FallbackTriggered, StringComparison.Ordinal) && rank == FailureRank;
        if (string.Equals(status, current, StringComparison.Ordinal) || rank < Rank(current) || replaced)
        {
            return false;
        }

        message.DeliveryStatus = status;
        if (rank == FailureRank)
        {
            var reason = failureReason ?? message.FailureReason;
            message.FailureReason = reason is { Length: > ReasonLength } ? reason[..ReasonLength] : reason;
            return true;
        }

        message.FailureReason = null;
        Stamp(message, status, rank, at);
        return true;
    }

    private static void Stamp(OmniMessage message, string status, int rank, DateTime at)
    {
        if (string.Equals(status, OmniDeliveryStatuses.Replied, StringComparison.Ordinal))
        {
            message.RepliedAt ??= at;
            return;
        }

        message.SentAt ??= at;
        if (rank >= DeliveredRank)
        {
            message.DeliveredAt ??= at;
        }

        if (string.Equals(status, OmniDeliveryStatuses.Read, StringComparison.Ordinal))
        {
            message.ReadAt ??= at;
        }
    }

    private static int Rank(string status) => status switch
    {
        OmniDeliveryStatuses.Queued => 0,
        OmniDeliveryStatuses.Sent => 1,
        OmniDeliveryStatuses.Failed or OmniDeliveryStatuses.FallbackTriggered => FailureRank,
        OmniDeliveryStatuses.Delivered => DeliveredRank,
        OmniDeliveryStatuses.Read => 4,
        _ => 5,
    };
}
