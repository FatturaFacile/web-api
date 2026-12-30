// <copyright file="GetOmniAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Delivery analytics of a period.</summary>
/// <param name="From">The first day; anything but yyyy-MM-dd means 30 days before the last.</param>
/// <param name="To">The last day; anything but yyyy-MM-dd means today.</param>
public sealed record GetOmniAnalyticsQuery(string? From, string? To) : IRequest<OmniAnalyticsDto>;
