// <copyright file="OmniAnalyticsTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The message counts of a period.</summary>
public sealed record OmniAnalyticsTotalsDto
{
    /// <summary>Gets the messages handed to a provider.</summary>
    public int Sent { get; init; }

    /// <summary>Gets the delivered messages.</summary>
    public int Delivered { get; init; }

    /// <summary>Gets the read messages.</summary>
    public int Read { get; init; }

    /// <summary>Gets the messages that never arrived.</summary>
    public int Failed { get; init; }

    /// <summary>Gets the answered messages.</summary>
    public int Replied { get; init; }

    /// <summary>Gets the received messages.</summary>
    public int Inbound { get; init; }

    /// <summary>Gets the SMS sent as fallback.</summary>
    public int Fallbacks { get; init; }

    /// <summary>Gets the SMS credits used.</summary>
    public decimal Credits { get; init; }
}
