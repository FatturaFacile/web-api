// <copyright file="SdiChannelPoller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Reads the SDI channel of a tenant. The "manual" and "local" channels have nothing to read, so only the moment of the
/// read is recorded; reading certified mail and the intermediaries is not ported and changes nothing.
/// </summary>
/// <param name="gateway">Tells the channel of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class SdiChannelPoller(ISdiGateway gateway, IDateTimeProvider clock)
{
    /// <summary>
    /// Reads the channel.
    /// </summary>
    /// <param name="tenant">The tracked tenant.</param>
    public void Poll(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var channel = gateway.ChannelFor(tenant);
        var offline = string.Equals(channel, SdiChannels.Manual, StringComparison.Ordinal) || string.Equals(channel, SdiChannels.Local, StringComparison.Ordinal);
        if (offline && !tenant.IsMaintenance)
        {
            tenant.RecordSdiPoll(clock.UtcNow);
        }
    }
}
