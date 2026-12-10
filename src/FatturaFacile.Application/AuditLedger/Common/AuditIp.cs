// <copyright file="AuditIp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The ledger keeps the client address truncated (the last IPv4 octet and the last 80 bits of an IPv6 address are zeroed), which is
/// enough to investigate an incident without keeping a personal identifier. The "ip" filter is truncated the same way.
/// </summary>
public static class AuditIp
{
    /// <summary>
    /// Determines whether a text is an IP address.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> when it parses as an address.</returns>
    public static bool IsValid(string? value) => IPAddress.TryParse(value, out _);

    /// <summary>
    /// Truncates an address.
    /// </summary>
    /// <param name="value">The address.</param>
    /// <returns>The truncated address, or <see langword="null"/> when the text is not an address.</returns>
    public static string? Truncate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !IPAddress.TryParse(value.Trim(), out var address))
        {
            return null;
        }

        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        var bytes = address.GetAddressBytes();
        if (address.AddressFamily == AddressFamily.InterNetwork)
        {
            bytes[3] = 0;
        }
        else
        {
            Array.Clear(bytes, 6, bytes.Length - 6);
        }

        return new IPAddress(bytes).ToString();
    }
}
