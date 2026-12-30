// <copyright file="InboundMessageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A message received on a channel.</summary>
public sealed class InboundMessageInput
{
    /// <summary>Gets the channel.</summary>
    public string? Channel { get; init; }

    /// <summary>Gets the address of the sender.</summary>
    public string? Address { get; init; }

    /// <summary>Gets the name of the sender.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the text.</summary>
    public string? Body { get; init; }

    /// <summary>Gets when it was received; now when absent.</summary>
    public DateTimeOffset? ReceivedAt { get; init; }
}
