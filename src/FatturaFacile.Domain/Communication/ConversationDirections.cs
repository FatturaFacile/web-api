// <copyright file="ConversationDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The directions of a message of a conversation.</summary>
public static class ConversationDirections
{
    /// <summary>Received from the counterparty.</summary>
    public const string Inbound = "inbound";

    /// <summary>Sent by the company.</summary>
    public const string Outbound = "outbound";
}
