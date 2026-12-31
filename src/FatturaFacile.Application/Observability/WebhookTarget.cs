// <copyright file="WebhookTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;

namespace FatturaFacile.Application.Observability;

/// <summary>
/// The addresses an alert channel may name: HTTPS, no credentials, no local or internal host. The transport checks the
/// resolved address again when it connects.
/// </summary>
public static class WebhookTarget
{
    private static readonly string[] InternalSuffixes = [".localhost", ".local", ".internal", ".lan"];

    /// <summary>The address ranges that are not public.</summary>
    private static readonly IPNetwork[] ReservedNetworks =
    [
        IPNetwork.Parse("0.0.0.0/8"),
        IPNetwork.Parse("10.0.0.0/8"),
        IPNetwork.Parse("100.64.0.0/10"),
        IPNetwork.Parse("127.0.0.0/8"),
        IPNetwork.Parse("169.254.0.0/16"),
        IPNetwork.Parse("172.16.0.0/12"),
        IPNetwork.Parse("192.168.0.0/16"),
        IPNetwork.Parse("224.0.0.0/3"),
        IPNetwork.Parse("::/127"),
        IPNetwork.Parse("fc00::/7"),
        IPNetwork.Parse("fe80::/9"),
        IPNetwork.Parse("ff00::/8"),
    ];

    /// <summary>Tells whether an address is acceptable.</summary>
    /// <param name="target">The address.</param>
    /// <returns><see langword="true"/> when it may be stored and called.</returns>
    public static bool IsAllowed(string? target) =>
        Uri.TryCreate(target, UriKind.Absolute, out var url)
        && string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)
        && url.UserInfo.Length == 0
        && IsPublicName(url.IdnHost.TrimEnd('.'));

    private static bool IsPublicName(string host)
    {
        if (IPAddress.TryParse(host, out var address))
        {
            var mapped = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
            return !Array.Exists(ReservedNetworks, network => network.Contains(mapped));
        }

        return host.Contains('.', StringComparison.Ordinal)
            && !Array.Exists(InternalSuffixes, suffix => host.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
    }
}
