// <copyright file="EbillHubSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Reads from the networks what happened to the transmissions that are still open (accepted, delivered or approved) and applies it
/// through the lifecycle, which ignores what it already knows.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="store">The biller profiles.</param>
/// <param name="gateways">The eBill gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillHubSynchronizer(
    IRepository<EbillTransmission> transmissions,
    EbillBillerStore store,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    EbillTransmissionLifecycle lifecycle,
    IUnitOfWork unitOfWork)
{
    private static readonly string[] OpenStatuses =
    [
        EbillTransmissionStatuses.Transmitted,
        EbillTransmissionStatuses.DeliveredToEbanking,
        EbillTransmissionStatuses.ApprovedByDebtor,
    ];

    private enum Outcome
    {
        Unchanged = 0,
        Updated = 1,
        Failed = 2,
    }

    /// <summary>Synchronizes the open transmissions of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many transmissions were asked about, changed and failed.</returns>
    public Task<EbillHubSyncDto> SyncAsync(CancellationToken cancellationToken) => SyncCoreAsync(cancellationToken);

    private async Task<EbillHubSyncDto> SyncCoreAsync(CancellationToken cancellationToken)
    {
        var open = await transmissions
            .ListAsync(t => t.BillerProfileId != null && t.SixTransactionId != null && OpenStatuses.Contains(t.Status), cancellationToken)
            .ConfigureAwait(false);
        var updated = 0;
        var failed = 0;
        foreach (var row in open.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id))
        {
            var outcome = await SyncOneAsync(row.Id, cancellationToken).ConfigureAwait(false);
            updated += outcome == Outcome.Updated ? 1 : 0;
            failed += outcome == Outcome.Failed ? 1 : 0;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new EbillHubSyncDto(open.Count, updated, failed);
    }

    private async Task<Outcome> SyncOneAsync(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await transmissions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var profile = transmission?.BillerProfileId is { } profileId ? await store.FindAsync(profileId, cancellationToken).ConfigureAwait(false) : null;
        if (transmission is null || profile is null)
        {
            return Outcome.Failed;
        }

        IReadOnlyList<EbillNotification> notifications;
        try
        {
            notifications = await gateways.For(profile.Provider)
                .FetchStatusAsync(EbillBillerConnection.Target(profile, secrets), transmission.SixTransactionId!, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (EbillGatewayException)
        {
            return Outcome.Failed;
        }

        var outcome = Outcome.Unchanged;
        foreach (var notification in notifications.OrderBy(n => n.OccurredAt).ThenBy(n => n.EventId, StringComparer.Ordinal))
        {
            try
            {
                if (string.Equals(await lifecycle.ApplyAsync(transmission, notification, cancellationToken).ConfigureAwait(false), EbillTransmissionLifecycle.Applied, StringComparison.Ordinal))
                {
                    outcome = Outcome.Updated;
                }
            }
            catch (ConflictException)
            {
                return Outcome.Failed;
            }
        }

        return outcome;
    }

}
