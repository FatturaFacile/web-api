// <copyright file="WebhookAddressRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using FatturaFacile.Infrastructure.Iam.Sso;

namespace FatturaFacile.Infrastructure.Integrations;

/// <summary>
/// The addresses a webhook may reach: stricter than <see cref="OutboundAddressGuard"/> for IPv6, where only global
/// unicast is accepted and the ranges that embed an IPv4 address (NAT64, 6to4, Teredo, compatible) are refused.
/// </summary>
public static class WebhookAddressRules
{
    /// <summary>Determines whether an address may be called.</summary>
    /// <param name="address">The address.</param>
    /// <returns><see langword="true"/> for a public address.</returns>
    public static bool IsAllowed(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        return OutboundAddressGuard.IsPublic(address)
            && (address.AddressFamily == AddressFamily.InterNetwork || IsPlainGlobalUnicast(address.GetAddressBytes()));
    }

    private static bool IsPlainGlobalUnicast(byte[] b)
    {
        // 2000::/3 only, without 2001::/32 (Teredo), 2001:db8::/32 (documentation) and 2002::/16 (6to4).
        var globalUnicast = (b[0] & 0xE0) == 0x20;
        var teredo = b[0] == 0x20 && b[1] == 0x01 && b[2] == 0 && b[3] == 0;
        var documentation = b[0] == 0x20 && b[1] == 0x01 && b[2] == 0x0D && b[3] == 0xB8;
        var sixToFour = b[0] == 0x20 && b[1] == 0x02;
        return globalUnicast && !teredo && !documentation && !sixToFour;
    }
}
