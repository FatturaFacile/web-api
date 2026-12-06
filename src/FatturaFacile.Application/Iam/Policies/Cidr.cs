// <copyright file="Cidr.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// IPv4 and IPv6 CIDR range helpers for the conditional access rules ("203.0.113.0/24", "2001:db8::/32"); a bare
/// address is a single-host range.
/// </summary>
public static class Cidr
{
    /// <summary>
    /// Determines whether a value is a valid address or range.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when valid.</returns>
    public static bool IsValid(string? value) => TryParse(value, out _, out _);

    /// <summary>
    /// Determines whether an address is inside a range.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <param name="address">The address to test.</param>
    /// <returns><see langword="true"/> when the address is inside the range.</returns>
    public static bool Contains(string range, string? address)
    {
        ArgumentNullException.ThrowIfNull(range);
        if (!TryParse(range, out var network, out var prefix) || !IPAddress.TryParse(address, out var candidate))
        {
            return false;
        }

        if (candidate.IsIPv4MappedToIPv6)
        {
            candidate = candidate.MapToIPv4();
        }

        return candidate.AddressFamily == network.AddressFamily
            && SharesPrefix(network.GetAddressBytes(), candidate.GetAddressBytes(), prefix);
    }

    private static bool SharesPrefix(byte[] network, byte[] candidate, int prefix)
    {
        var fullBytes = prefix / 8;
        for (var i = 0; i < fullBytes; i++)
        {
            if (network[i] != candidate[i])
            {
                return false;
            }
        }

        var remainder = prefix % 8;
        if (remainder == 0)
        {
            return true;
        }

        var mask = (byte)(0xFF << (8 - remainder));
        return (network[fullBytes] & mask) == (candidate[fullBytes] & mask);
    }

    private static bool TryParse(string? value, out IPAddress network, out int prefix)
    {
        network = IPAddress.None;
        prefix = 0;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var parts = value.Trim().Split('/', 2);
        if (!IPAddress.TryParse(parts[0], out var address))
        {
            return false;
        }

        var max = address.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
        var valid = parts.Length == 1 || (int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out prefix) && prefix >= 0 && prefix <= max);
        if (!valid)
        {
            return false;
        }

        network = address;
        prefix = parts.Length == 1 ? max : prefix;
        return true;
    }
}
