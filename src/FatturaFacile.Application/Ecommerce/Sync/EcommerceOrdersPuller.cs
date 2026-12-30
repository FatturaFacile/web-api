// <copyright file="EcommerceOrdersPuller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Pulls the orders of a channel created since the last synchronisation and imports each of them. One broken order is
/// logged and counted as failed without blocking the others; a failing shop connection raises an
/// <see cref="EcommerceException"/>.
/// </summary>
/// <param name="drivers">The drivers.</param>
/// <param name="secrets">The secrets of the channels.</param>
/// <param name="importer">The importer of the orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="channels">The channels.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
public sealed class EcommerceOrdersPuller(
    IEcommerceDriverFactory drivers,
    EcommerceChannelSecrets secrets,
    EcommerceOrderImporter importer,
    IDateTimeProvider clock,
    IRepository<EcommerceChannel> channels,
    IUnitOfWork unitOfWork,
    ILogger<EcommerceOrdersPuller> logger)
{
    /// <summary>Pulls and imports the orders of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <param name="since">The moment to pull from; the last successful pull when null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What happened to the orders.</returns>
    /// <exception cref="EcommerceException">The shop cannot be read.</exception>
    public Task<OrderSyncSummary> PullAsync(EcommerceChannel channel, DateTime? since, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        return PullCoreAsync(channel, since, cancellationToken);
    }

    private async Task<OrderSyncSummary> PullCoreAsync(EcommerceChannel channel, DateTime? since, CancellationToken cancellationToken)
    {
        var startedAt = clock.UtcNow;
        var remoteOrders = await drivers.Create(secrets.ContextOf(channel)).PullOrdersAsync(since ?? channel.LastSyncAt, cancellationToken).ConfigureAwait(false);
        var imported = 0;
        var updated = 0;
        var duplicates = 0;
        var failed = 0;
        foreach (var remote in remoteOrders)
        {
            try
            {
                switch ((await importer.ImportAsync(channel, remote, cancellationToken).ConfigureAwait(false)).Status)
                {
                    case EcommerceImportStatuses.Imported:
                        imported++;
                        break;
                    case EcommerceImportStatuses.Updated:
                        updated++;
                        break;
                    default:
                        duplicates++;
                        break;
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                // What the failed order left behind must not be stored with the next one
                unitOfWork.DiscardChanges();
                failed++;
                logger.LogWarning(exception, "E-commerce order {RemoteId} of channel {Channel} could not be imported.", remote.RemoteId, channel.Id);
            }
        }

        var summary = new OrderSyncSummary(imported, updated, duplicates, failed);
        var json = JsonSerializer.Serialize(new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["imported"] = imported,
            ["updated"] = updated,
            ["duplicates"] = duplicates,
            ["failed"] = failed,
            ["at"] = startedAt.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
        });

        // Failed orders are retried on the next run only while the cursor stays behind them.
        channel.RecordSync(json, failed == 0 ? startedAt : null);
        channels.Update(channel);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return summary;
    }
}
