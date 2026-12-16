// <copyright file="PackingGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Loads the packing sessions and parcels a request names and checks that they can still be changed.
/// </summary>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcels.</param>
public sealed class PackingGuard(IRepository<PackingSession> sessions, IRepository<ShipmentParcel> parcels)
{
    /// <summary>Loads a packing session.</summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked session.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the session does not exist in the company.</exception>
    public async Task<PackingSession> SessionAsync(Guid sessionId, CancellationToken cancellationToken) =>
        await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingSessionNotFound();

    /// <summary>Loads a packing session that can still be changed.</summary>
    /// <param name="sessionId">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked session.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When the session is closed or cancelled.</exception>
    public async Task<PackingSession> OpenSessionAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await SessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return WmsPackingSessionStatuses.Active.Contains(session.Status, StringComparer.Ordinal) ? session : throw WmsErrors.PackingSessionClosed();
    }

    /// <summary>Loads a parcel.</summary>
    /// <param name="parcelId">The parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked parcel.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the parcel does not exist in the company.</exception>
    public async Task<ShipmentParcel> ParcelAsync(Guid parcelId, CancellationToken cancellationToken) =>
        await parcels.GetByIdAsync(parcelId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PackingParcelNotFound();

    /// <summary>Loads an open parcel of an open session.</summary>
    /// <param name="parcelId">The parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked parcel and its session.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When the session or the parcel is closed.</exception>
    public async Task<(ShipmentParcel Parcel, PackingSession Session)> OpenParcelAsync(Guid parcelId, CancellationToken cancellationToken)
    {
        var parcel = await ParcelAsync(parcelId, cancellationToken).ConfigureAwait(false);
        var session = await OpenSessionAsync(parcel.PackingSessionId, cancellationToken).ConfigureAwait(false);
        return string.Equals(parcel.Status, WmsPackingSessionStatuses.Open, StringComparison.Ordinal)
            ? (parcel, session)
            : throw WmsErrors.PackingParcelClosed();
    }
}
