// <copyright file="SiemThreatResponder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Siem;

/// <summary>Reacts to a detected threat: alerts the administrators, blocks the address and ends the sessions.</summary>
/// <param name="blocklist">The blocked addresses.</param>
/// <param name="notifier">The alerts.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class SiemThreatResponder(
    SiemThreatBlocklist blocklist,
    ISiemAlertNotifier notifier,
    IRepository<UserSession> sessions,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    IOptions<SiemOptions> options)
{
    /// <summary>Alerts the administrators of a tenant.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AlertAsync(SiemAlert alert, CancellationToken cancellationToken) => notifier.NotifyAsync(alert, cancellationToken);

    /// <summary>Blocks an address for an account and ends the sessions it has just opened.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="ipAddress">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task BlockAsync(Guid userId, string? ipAddress, CancellationToken cancellationToken)
    {
        blocklist.Block(userId, ipAddress, TimeSpan.FromMinutes(options.Value.BlockMinutes));
        var since = clock.UtcNow.AddMinutes(-10);
        var open = await sessions.ListAsync(s => s.UserId == userId && s.IpAddress == ipAddress && s.RevokedAt == null && s.StartedAt >= since, cancellationToken).ConfigureAwait(false);
        foreach (var session in open)
        {
            session.Revoke(clock.UtcNow, by: null, SessionRevocationReasons.ImpossibleTravel);
            sessions.Update(session);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
