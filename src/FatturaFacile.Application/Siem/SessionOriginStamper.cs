// <copyright file="SessionOriginStamper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary><see cref="ISessionOriginStamper"/> from the client of the request.</summary>
/// <param name="client">The client.</param>
/// <param name="geo">The geolocation.</param>
/// <param name="blocklist">The blocked addresses.</param>
/// <param name="clock">The clock.</param>
public sealed class SessionOriginStamper(ISiemClientContext client, GeoIpResolver geo, SiemThreatBlocklist blocklist, IDateTimeProvider clock) : ISessionOriginStamper
{
    /// <inheritdoc/>
    public void Stamp(UserSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        var location = geo.Resolve(client);
        session.DescribeOrigin(SiemClient.Platform(client), location.Country, location.City, SiemClient.Fingerprint(client));
        if (blocklist.IsBlocked(session.UserId, session.IpAddress))
        {
            session.Revoke(clock.UtcNow, by: null, SessionRevocationReasons.ImpossibleTravel);
        }
    }
}
