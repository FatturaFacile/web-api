// <copyright file="OmniMessageDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The directions of a message.</summary>
public static class OmniMessageDirections
{
    /// <summary>Sent by the company.</summary>
    public const string Outbound = "outbound";

    /// <summary>Received from the customer.</summary>
    public const string Inbound = "inbound";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Outbound, Inbound];
}
