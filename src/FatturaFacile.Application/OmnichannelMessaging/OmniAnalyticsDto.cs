// <copyright file="OmniAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Delivery analytics of a period.</summary>
public sealed record OmniAnalyticsDto
{
    /// <summary>Gets the totals.</summary>
    public OmniAnalyticsTotalsDto Totals { get; init; } = new();

    /// <summary>Gets the counts by channel.</summary>
    public IReadOnlyList<OmniChannelAnalyticsDto> ByChannel { get; init; } = [];

    /// <summary>Gets the percentage of sent messages that were delivered.</summary>
    public decimal DeliveryRate { get; init; }

    /// <summary>Gets the percentage of delivered messages that were read.</summary>
    public decimal ReadRate { get; init; }

    /// <summary>Gets the conversations still open.</summary>
    public int OpenThreads { get; init; }

    /// <summary>Gets the conversations with unread messages.</summary>
    public int UnreadThreads { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }
}
