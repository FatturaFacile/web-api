// <copyright file="DeliveryMessageTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The kinds of logged messages.</summary>
public static class DeliveryMessageTypes
{
    /// <summary>An invoice or a quote.</summary>
    public const string Document = "document";

    /// <summary>A template or test message.</summary>
    public const string Message = "message";

    /// <summary>A message of a campaign.</summary>
    public const string Campaign = "campaign";

    /// <summary>A reply of an inbox conversation.</summary>
    public const string Conversation = "conversation";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Document, Message, Campaign, Conversation];
}
