// <copyright file="IMobilePushGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Delivers a push message to one device token (Laravel "MobilePushGateway"); the default adapter only logs, a relay in front
/// of FCM and APNs replaces it.
/// </summary>
public interface IMobilePushGateway
{
    /// <summary>
    /// Delivers a message to a device.
    /// </summary>
    /// <param name="provider">The provider of the token: "fcm" or "apns".</param>
    /// <param name="token">The push token of the device.</param>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the provider accepted the message.</returns>
    public Task<bool> SendAsync(string provider, string token, MobilePushMessage message, CancellationToken cancellationToken);
}
