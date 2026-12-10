// <copyright file="RoutingEndpointRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The safety rule of the endpoint of a route (Laravel "SaveRoutingPolicyRequest::safeEndpoint"). An endpoint is an http(s) URL; a
/// cloud provider needs https and no private or reserved address, and the cloud metadata addresses are never allowed.
/// </summary>
public static class RoutingEndpointRule
{
    /// <summary>Determines whether an endpoint is acceptable for a provider.</summary>
    /// <param name="url">The endpoint; none is acceptable.</param>
    /// <param name="provider">The provider the endpoint belongs to.</param>
    /// <returns>True when the endpoint is safe.</returns>
    public static bool IsSafe(string? url, string? provider)
    {
        if (string.IsNullOrEmpty(url))
        {
            return true;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return false;
        }

        var host = uri.DnsSafeHost.ToLowerInvariant();
        var acceptable = host.Length > 0 && IsWebScheme(uri) && !IsMetadataHost(host);
        return acceptable && (LlmProviders.IsLocal(provider) || IsSafeForCloud(uri, host));
    }

    private static bool IsWebScheme(Uri uri) =>
        string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

    private static bool IsMetadataHost(string host) =>
        host.StartsWith("169.254.", StringComparison.Ordinal) || string.Equals(host, "metadata.google.internal", StringComparison.Ordinal);

    private static bool IsSafeForCloud(Uri uri, string host)
    {
        var secure = string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        var internalHost = string.Equals(host, "localhost", StringComparison.Ordinal) || (IPAddress.TryParse(host, out var address) && IsPrivateOrReserved(address));
        return secure && !internalHost;
    }

    private static bool IsPrivateOrReserved(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            return IsPrivateOrReserved(address.MapToIPv4());
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            var bytes = address.GetAddressBytes();
            var unspecifiedOrLoopback = IPAddress.IsLoopback(address) || address.Equals(IPAddress.IPv6Any);
            var uniqueLocal = (bytes[0] & 0xFE) == 0xFC;
            var linkLocalV6 = bytes[0] == 0xFE && (bytes[1] & 0xC0) == 0x80;
            return unspecifiedOrLoopback || uniqueLocal || linkLocalV6;
        }

        var octets = address.GetAddressBytes();
        if (octets[0] is 0 or 10 or 127 or >= 240)
        {
            return true;
        }

        var linkLocal = octets[0] == 169 && octets[1] == 254;
        var privateB = octets[0] == 172 && octets[1] is >= 16 and <= 31;
        var privateC = octets[0] == 192 && octets[1] == 168;
        return linkLocal || privateB || privateC;
    }
}
