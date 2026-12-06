// <copyright file="OutboundAddressGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// Tells public internet addresses from loopback, private, link-local and other special-purpose ones.
/// </summary>
public static class OutboundAddressGuard
{
    /// <summary>
    /// Determines whether an address is a public unicast address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns><see langword="true"/> when the address is routable on the public internet.</returns>
    public static bool IsPublic(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        return !IsSpecialPurpose(address) && IsPublicUnicast(address);
    }

    private static bool IsSpecialPurpose(IPAddress address) =>
        IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any) || address.IsIPv6Multicast;

    private static bool IsPublicUnicast(IPAddress address) =>
        address.AddressFamily == AddressFamily.InterNetwork
            ? IsPublicV4(address.GetAddressBytes())
            : address.AddressFamily == AddressFamily.InterNetworkV6 && IsPublicV6(address);

    private static bool IsPublicV6(IPAddress address) =>
        !address.IsIPv6LinkLocal && !address.IsIPv6SiteLocal && !address.IsIPv6UniqueLocal;

    private static bool IsPublicV4(byte[] b) =>
        !(IsThisNetworkOrMulticast(b) || IsPrivateOrShared(b) || IsSpecialUse(b));

    private static bool IsThisNetworkOrMulticast(byte[] b) => b[0] is 0 or 10 or >= 224;

    private static bool IsPrivateOrShared(byte[] b) =>
        IsInRange(b, 100, 64, 127) || IsInRange(b, 169, 254, 254) || IsInRange(b, 172, 16, 31);

    private static bool IsSpecialUse(byte[] b) =>
        IsInRange(b, 192, 168, 168) || IsInRange(b, 198, 18, 19) || (IsInRange(b, 192, 0, 0) && b[2] == 0);

    private static bool IsInRange(byte[] b, int first, int low, int high) =>
        b[0] == first && b[1] >= low && b[1] <= high;
}
