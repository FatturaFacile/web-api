// <copyright file="GeoIpResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Siem;

/// <summary>Geolocates an address from the headers of a trusted edge, then from the configured networks.</summary>
/// <param name="options">The settings.</param>
public sealed class GeoIpResolver(IOptions<SiemOptions> options)
{
    /// <summary>Resolves the location of the client.</summary>
    /// <param name="client">The client.</param>
    /// <returns>The location, or <see cref="GeoLocation.Unknown"/>.</returns>
    public GeoLocation Resolve(ISiemClientContext client)
    {
        ArgumentNullException.ThrowIfNull(client);
        var settings = options.Value;
        if (settings.TrustGeoHeaders && client.Header("CF-IPCountry") is { Length: 2 } country)
        {
            return new GeoLocation
            {
                Country = country.ToUpperInvariant(),
                City = SiemClient.Truncate(client.Header("CF-IPCity"), 120),
                Latitude = Number(client.Header("CF-IPLatitude")),
                Longitude = Number(client.Header("CF-IPLongitude")),
            };
        }

        if (!IPAddress.TryParse(client.IpAddress, out var address))
        {
            return GeoLocation.Unknown;
        }

        foreach (var (network, location) in settings.GeoOverrides)
        {
            if ((IPNetwork.TryParse(network, out var range) && range.Contains(address)) || (IPAddress.TryParse(network, out var exact) && exact.Equals(address)))
            {
                return location;
            }
        }

        return GeoLocation.Unknown;
    }

    private static double? Number(string? value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? Math.Round(number, 7, MidpointRounding.ToEven) : null;
}
