// <copyright file="OmniChannelAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The message counts of one channel.</summary>
/// <param name="ChannelType">The channel type.</param>
/// <param name="Sent">The messages handed to the provider.</param>
/// <param name="Delivered">The delivered messages.</param>
/// <param name="Read">The read messages.</param>
/// <param name="Failed">The messages that never arrived.</param>
public sealed record OmniChannelAnalyticsDto(string ChannelType, int Sent, int Delivered, int Read, int Failed);
