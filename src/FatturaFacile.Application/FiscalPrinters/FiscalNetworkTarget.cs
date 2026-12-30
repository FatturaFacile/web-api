// <copyright file="FiscalNetworkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// The network targets a tenant may configure. Printers live on the LAN, so private addresses are allowed; the server itself (loopback,
/// unspecified), link-local ranges (cloud metadata), multicast and the known metadata endpoints are not.
/// </summary>
public static partial class FiscalNetworkTarget
{
    private static readonly string[] ForbiddenNames = ["localhost", "metadata", "metadata.google.internal"];

    [SuppressMessage("Major Code Smell", "S1313:Using hardcoded IP addresses is security-sensitive", Justification = "Well-known cloud metadata addresses that must be refused.")]
    private static readonly IPAddress[] MetadataEndpoints =
    [
        IPAddress.Parse("100.100.100.200"),
        IPAddress.Parse("168.63.129.16"),
        IPAddress.Parse("192.0.0.192"),
        IPAddress.Parse("fd00:ec2::254"),
    ];

    [GeneratedRegex(@"^(COM\d+|/dev/|usb:|serial:|lpt\d*)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LocalPortPattern { get; }

    /// <summary>Tells whether the server may connect to an address.</summary>
    /// <param name="address">The resolved address.</param>
    /// <returns>False for the blocked ranges.</returns>
    public static bool IsAllowed(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        var plain = Unwrap(address);
        if (IPAddress.IsLoopback(plain) || plain.Equals(IPAddress.IPv6Any) || MetadataEndpoints.Contains(plain))
        {
            return false;
        }

        if (plain.AddressFamily != AddressFamily.InterNetwork)
        {
            return !plain.IsIPv6LinkLocal && !plain.IsIPv6Multicast;
        }

        var bytes = plain.GetAddressBytes();
        return bytes[0] is not (0 or >= 224) && !(bytes[0] == 169 && bytes[1] == 254);
    }

    /// <summary>Tells whether an address is a serial or USB port, which only the local bridge can reach.</summary>
    /// <param name="address">The configured address.</param>
    /// <returns>True for a local port.</returns>
    public static bool IsLocalPort(string? address) => address is not null && LocalPortPattern.IsMatch(address.Trim());

    /// <summary>Tells whether a configured host is a plain IP address or host name the server may connect to.</summary>
    /// <param name="host">The host, without scheme, port or path.</param>
    /// <returns>True when acceptable; names are checked again after resolution.</returns>
    public static bool IsAllowedHost(string host)
    {
        ArgumentNullException.ThrowIfNull(host);
        var name = host.Trim().TrimEnd('.');
        return IPAddress.TryParse(name, out var literal)
            ? IsAllowed(literal)
            : Uri.CheckHostName(name) == UriHostNameType.Dns && !IsForbiddenName(name);
    }

    private static bool IsForbiddenName(string name) =>
        ForbiddenNames.Contains(name, StringComparer.OrdinalIgnoreCase) || name.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase);

    private static IPAddress Unwrap(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            return address.MapToIPv4();
        }

        // NAT64 (64:ff9b::/96) carries an IPv4 destination in its last four bytes.
        var bytes = address.GetAddressBytes();
        return bytes is [0x00, 0x64, 0xff, 0x9b, 0, 0, 0, 0, 0, 0, 0, 0, _, _, _, _] ? new IPAddress(bytes.AsSpan(12)) : address;
    }
}
