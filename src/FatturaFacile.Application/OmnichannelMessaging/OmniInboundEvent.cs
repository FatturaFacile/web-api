// <copyright file="OmniInboundEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A provider callback in the one shape the application understands.</summary>
/// <param name="Kind">One of <see cref="OmniInboundKinds"/>.</param>
public sealed record OmniInboundEvent(string Kind)
{
    /// <summary>Gets the identifier at the provider.</summary>
    public string? ExternalId { get; init; }

    /// <summary>Gets the number, or the Telegram chat, of the customer.</summary>
    public string? From { get; init; }

    /// <summary>Gets the text or button title.</summary>
    public string? Text { get; init; }

    /// <summary>Gets the button.</summary>
    public string? ButtonId { get; init; }

    /// <summary>Gets the message this one answers.</summary>
    public string? ReferencedExternalId { get; init; }

    /// <summary>Gets the reported delivery state.</summary>
    public string? Status { get; init; }

    /// <summary>Gets why delivery failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets the time reported by the provider.</summary>
    public DateTime? At { get; init; }

    /// <summary>Keeps the customer and the text out of logs.</summary>
    /// <returns>The kind.</returns>
    public override string ToString() => Kind;
}
