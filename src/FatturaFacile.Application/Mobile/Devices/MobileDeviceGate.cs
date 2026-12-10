// <copyright file="MobileDeviceGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Binds the session of an access token to its device (Laravel "EnsureMobileDeviceActive"): the HTTP pipeline asks it for the
/// standing of the device on every request and refuses a revoked one. The device is looked up in every company, because a user may
/// switch company with the same token.
/// </summary>
/// <param name="finder">The cross-company reader of the devices.</param>
/// <param name="devices">The devices of the active company.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MobileDeviceGate(
    ICrossTenantReader<MobileDeviceSession> finder,
    IRepository<MobileDeviceSession> devices,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>How stale the last activity may get before it is refreshed.</summary>
    public static readonly TimeSpan ActivityRefresh = TimeSpan.FromMinutes(1);

    /// <summary>Checks the device a session is bound to and records its activity.</summary>
    /// <param name="userSessionId">The server-side session of the access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The standing of the device, or <see langword="null"/> when the session is not bound to a device.</returns>
    public async Task<MobileDeviceStanding?> CheckAsync(Guid userSessionId, CancellationToken cancellationToken)
    {
        var found = (await finder.ListAsync(d => d.UserSessionId == userSessionId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is null)
        {
            return null;
        }

        if (found.IsRevoked)
        {
            return new MobileDeviceStanding(IsRevoked: true, found.NeedsWipe);
        }

        var now = clock.UtcNow;
        if (found.TenantId == tenant.TenantId && (found.LastActiveAt is null || found.LastActiveAt < now - ActivityRefresh)
            && await devices.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false) is { } own)
        {
            own.LastActiveAt = now;
            devices.Update(own);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new MobileDeviceStanding(IsRevoked: false, NeedsWipe: false);
    }
}
