// <copyright file="GetOmniAnalyticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniAnalyticsQuery"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="threads">The conversations.</param>
/// <param name="clock">The clock.</param>
public sealed class GetOmniAnalyticsQueryHandler(IRepository<OmniMessage> messages, IRepository<OmniConversationThread> threads, IDateTimeProvider clock)
    : IRequestHandler<GetOmniAnalyticsQuery, OmniAnalyticsDto>
{
    private const int DefaultDays = 30;

    /// <inheritdoc/>
    public Task<OmniAnalyticsDto> Handle(GetOmniAnalyticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? Day(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static bool IsSent(OmniMessage message) => !string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Queued, StringComparison.Ordinal);

    private static bool IsDelivered(OmniMessage message) => message.DeliveredAt is not null;

    private static bool IsRead(OmniMessage message) => message.ReadAt is not null;

    private static bool IsFailed(OmniMessage message) =>
        message.DeliveredAt is null
        && (string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal)
            || string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.FallbackTriggered, StringComparison.Ordinal));

    private static decimal Rate(int part, int whole) => whole == 0 ? 0m : Math.Round(part * 100m / whole, 1, MidpointRounding.AwayFromZero);

    private async Task<OmniAnalyticsDto> HandleCoreAsync(GetOmniAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var to = Day(request.To) ?? DateOnly.FromDateTime(clock.UtcNow);
        var from = Day(request.From) ?? to.AddDays(-DefaultDays);
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);
        var rows = await messages.ListAsync(m => !m.IsSystem && m.CreatedAt >= start && m.CreatedAt <= end, cancellationToken).ConfigureAwait(false);
        var outbound = rows.Where(m => string.Equals(m.Direction, OmniMessageDirections.Outbound, StringComparison.Ordinal)).ToList();
        var totals = new OmniAnalyticsTotalsDto
        {
            Sent = outbound.Count(IsSent),
            Delivered = outbound.Count(IsDelivered),
            Read = outbound.Count(IsRead),
            Failed = outbound.Count(IsFailed),
            Replied = outbound.Count(m => m.RepliedAt is not null),
            Inbound = rows.Count - outbound.Count,
            Fallbacks = outbound.Count(m => m.IsFallbackAttempt),
            Credits = outbound.Sum(m => m.CostCreditsUsed),
        };
        return new OmniAnalyticsDto
        {
            Totals = totals,
            ByChannel =
            [
                .. outbound
                    .GroupBy(m => m.ChannelType, StringComparer.Ordinal)
                    .OrderBy(g => g.Key, StringComparer.Ordinal)
                    .Select(g => new OmniChannelAnalyticsDto(g.Key, g.Count(IsSent), g.Count(IsDelivered), g.Count(IsRead), g.Count(IsFailed))),
            ],
            DeliveryRate = Rate(totals.Delivered, totals.Sent),
            ReadRate = Rate(totals.Read, totals.Delivered),
            OpenThreads = await threads.CountAsync(t => t.Status == OmniThreadStatuses.Open || t.Status == OmniThreadStatuses.PendingCustomer, cancellationToken).ConfigureAwait(false),
            UnreadThreads = await threads.CountAsync(t => t.UnreadCount > 0, cancellationToken).ConfigureAwait(false),
            From = from,
            To = to,
        };
    }
}
