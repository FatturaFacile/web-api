// <copyright file="RetailChannelFeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Keeps the channel events read by the shops and the tills. The position of an event comes from a counter locked until the end of
/// its transaction, so a reader never sees a later event before an earlier one.
/// </summary>
/// <param name="events">The events.</param>
/// <param name="sequence">The counter.</param>
/// <param name="sessions">The till sessions.</param>
/// <param name="terminals">The tills.</param>
/// <param name="reservations">The stock holds.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one feed, injected.")]
public sealed partial class RetailChannelFeed(
    IRepository<RetailChannelEvent> events,
    IDocumentSequence sequence,
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    IRepository<RetailStockReservation> reservations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ILogger<RetailChannelFeed> logger)
{
    private const string TillChannel = "pos";

    /// <summary>The data of a stock change.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <returns>The payload.</returns>
    public static IReadOnlyDictionary<string, object?> StockPayload(Guid productId, Guid? warehouseId) =>
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["product_id"] = productId, ["warehouse_id"] = warehouseId };

    /// <summary>Adds an event in the open transaction; nothing is saved.</summary>
    /// <param name="type">The kind.</param>
    /// <param name="channel">The channel that caused it.</param>
    /// <param name="payload">The data, keyed by wire name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task StageAsync(string type, string channel, IReadOnlyDictionary<string, object?> payload, CancellationToken cancellationToken)
    {
        var next = await sequence.NextAsync("retail_channel_feed", 0, cancellationToken).ConfigureAwait(false);
        await events.AddAsync(
            new RetailChannelEvent
            {
                Sequence = next.SequentialNumber,
                Type = type,
                Channel = channel,
                PayloadJson = JsonSerializer.Serialize(payload),
                OccurredAt = clock.UtcNow,
            },
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks the holds that ran out as expired and stages their stock events; the caller saves.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ExpireHoldsAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var lapsed = await reservations.ListAsync(
            r => r.Status == RetailStockReservationStatuses.Active && r.ExpiresAt != null && r.ExpiresAt <= now,
            cancellationToken).ConfigureAwait(false);
        foreach (var row in lapsed)
        {
            var hold = (await reservations.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!;
            hold.Status = RetailStockReservationStatuses.Expired;
            await StageAsync(RetailChannelEventTypes.StockUpdated, hold.Channel, StockPayload(hold.ProductId, hold.WarehouseId), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Tells the channels about a committed till sale. A failure never touches the sale.</summary>
    /// <param name="order">The sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SaleCompletedAsync(PosOrderDto order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PublishAsync(
            async () =>
            {
                await ExpireHoldsAsync(cancellationToken).ConfigureAwait(false);
                await StageAsync(
                    RetailChannelEventTypes.PosSaleCompleted,
                    TillChannel,
                    new Dictionary<string, object?>(StringComparer.Ordinal)
                    {
                        ["sale_id"] = order.Id,
                        ["session_id"] = order.PosSessionId,
                        ["receipt_number"] = order.OrderNumber,
                        ["total_gross"] = order.TotalGross.ToString("F2", CultureInfo.InvariantCulture),
                    },
                    cancellationToken).ConfigureAwait(false);
                var session = await sessions.GetByIdAsync(order.PosSessionId, cancellationToken).ConfigureAwait(false);
                var terminal = session is null ? null : await terminals.GetByIdAsync(session.PosTerminalId, cancellationToken).ConfigureAwait(false);
                if (terminal?.WarehouseId is not { } warehouse)
                {
                    return;
                }

                foreach (var product in order.Lines.Select(l => l.ProductId).Distinct())
                {
                    await StageAsync(RetailChannelEventTypes.StockUpdated, TillChannel, StockPayload(product, warehouse), cancellationToken).ConfigureAwait(false);
                }
            },
            cancellationToken);
    }

    /// <summary>Tells the channels about a committed session closure. A failure never touches the closure.</summary>
    /// <param name="session">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SessionClosedAsync(PosSession session, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        return PublishAsync(
            () => StageAsync(
                RetailChannelEventTypes.SessionClosed,
                TillChannel,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["session_id"] = session.Id,
                    ["terminal_id"] = session.PosTerminalId,
                    ["total_sales"] = session.TotalSales.ToString("F2", CultureInfo.InvariantCulture),
                    ["cash_difference"] = session.CashDifference?.ToString("F2", CultureInfo.InvariantCulture),
                },
                cancellationToken),
            cancellationToken);
    }

    /// <summary>Records that the stock of products changed at a till.</summary>
    /// <param name="productIds">The products.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StockChangedAsync(IReadOnlyList<Guid> productIds, Guid warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return PublishAsync(
            async () =>
            {
                foreach (var product in productIds)
                {
                    await StageAsync(RetailChannelEventTypes.StockUpdated, TillChannel, StockPayload(product, warehouseId), cancellationToken).ConfigureAwait(false);
                }
            },
            cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The channel feed could not record an event.")]
    private static partial void LogFailure(ILogger logger, Exception exception);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The business data is committed: a failing feed must not fail the request.")]
    private async Task PublishAsync(Func<Task> stage, CancellationToken cancellationToken)
    {
        try
        {
            await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await stage().ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            unitOfWork.DiscardChanges();
            LogFailure(logger, exception);
        }
    }
}
