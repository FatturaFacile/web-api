// <copyright file="CustomsQuoteStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The states of a quote.</summary>
public static class CustomsQuoteStatuses
{
    /// <summary>Just made.</summary>
    public const string Draft = "draft";

    /// <summary>Sent to the customer.</summary>
    public const string Sent = "sent";

    /// <summary>Accepted by the customer; final.</summary>
    public const string Accepted = "accepted";

    /// <summary>Rejected by the customer; final.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets the statuses a quote can be moved to.</summary>
    public static IReadOnlyList<string> Assignable { get; } = [Sent, Accepted, Rejected];
}
