// <copyright file="PackingSessionOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// Opens (or resumes) the packing session of the order a barcode stands for, at a station (Laravel "PackingWorkbenchService::scan").
/// </summary>
/// <param name="resolver">The scan resolver.</param>
/// <param name="sessions">The packing sessions.</param>
/// <param name="waveCloser">The wave progress.</param>
/// <param name="currentUser">The operator.</param>
/// <param name="clock">The clock.</param>
public sealed class PackingSessionOpener(
    PackingScanResolver resolver,
    IRepository<PackingSession> sessions,
    PackingWaveCloser waveCloser,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>Finds the order of a barcode and opens its session; a new session is tracked and not saved.</summary>
    /// <param name="station">The station of the operator.</param>
    /// <param name="barcode">The scanned text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session, new or resumed, and what the scan matched.</returns>
    public Task<(PackingSession Session, string Via, bool Created)> OpenAsync(PackingStation station, string barcode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(station);
        ArgumentNullException.ThrowIfNull(barcode);
        return OpenCoreAsync(station, barcode, cancellationToken);
    }

    private async Task<(PackingSession Session, string Via, bool Created)> OpenCoreAsync(PackingStation station, string barcode, CancellationToken cancellationToken)
    {
        var target = await resolver.ResolveAsync(barcode, cancellationToken).ConfigureAwait(false);
        if (target.WaveOrder is { } waveOrder)
        {
            await resolver.EnsurePackableAsync(waveOrder, cancellationToken).ConfigureAwait(false);
        }

        var orderId = target.Order.Id;
        var active = WmsPackingSessionStatuses.Active.ToList();
        var existing = (await sessions.ListAsync(s => s.SalesOrderId == orderId && active.Contains(s.Status), cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).FirstOrDefault();
        if (existing is not null)
        {
            return (existing, target.Via, false);
        }

        var session = new PackingSession(station.Id);
        session.AssignCompany(station.CompanyId);
        session.Pack(target.Wave?.Id, orderId);
        session.Begin(currentUser.UserId, clock.UtcNow);
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        if (target.Wave is { } wave)
        {
            await waveCloser.StartPackingAsync(wave).ConfigureAwait(false);
        }

        return (session, target.Via, true);
    }
}
