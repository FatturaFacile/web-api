// <copyright file="MobilePushService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Pushes messages to the devices of the users (Laravel "MobilePushService").
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="gateway">The push gateway.</param>
public sealed class MobilePushService(IRepository<MobileDeviceSession> devices, IMobilePushGateway gateway)
{
    /// <summary>Pushes a message to every active device of a user that has a push token.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of devices reached.</returns>
    public Task<int> SendToUserAsync(Guid userId, MobilePushMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return SendToUserCoreAsync(userId, message, cancellationToken);
    }

    /// <summary>Sends the silent push that asks a revoked device to wipe its offline cache.</summary>
    /// <param name="device">The revoked device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a push was delivered; a device without a push token cannot be reached.</returns>
    public Task<bool> SendWipeAsync(MobileDeviceSession device, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (device.PushToken is null)
        {
            return Task.FromResult(false);
        }

        var data = new Dictionary<string, string>(StringComparer.Ordinal) { ["type"] = "wipe_cache", ["device_id"] = device.DeviceId };
        return gateway.SendAsync(device.PushProvider ?? PushProviders.Fcm, device.PushToken, new MobilePushMessage(string.Empty, string.Empty, data, Silent: true), cancellationToken);
    }

    private async Task<int> SendToUserCoreAsync(Guid userId, MobilePushMessage message, CancellationToken cancellationToken)
    {
        var targets = await devices.ListAsync(d => d.UserId == userId && !d.IsRevoked && d.PushToken != null, cancellationToken).ConfigureAwait(false);
        var sent = 0;
        foreach (var device in targets)
        {
            if (await gateway.SendAsync(device.PushProvider ?? PushProviders.Fcm, device.PushToken!, message, cancellationToken).ConfigureAwait(false))
            {
                sent++;
            }
        }

        return sent;
    }
}
