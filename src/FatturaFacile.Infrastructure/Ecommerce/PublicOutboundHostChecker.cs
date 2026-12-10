// <copyright file="PublicOutboundHostChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Refuses hosts that resolve to loopback, private or otherwise non-public addresses (SSRF guard), unless private
/// networks are explicitly allowed for local development.
/// </summary>
/// <param name="options">The e-commerce options.</param>
public sealed class PublicOutboundHostChecker(IOptions<EcommerceOptions> options) : IOutboundHostChecker
{
    /// <inheritdoc/>
    public async Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(host))
        {
            return false;
        }

        if (options.Value.AllowPrivateNetworks)
        {
            return true;
        }

        try
        {
            var addresses = IPAddress.TryParse(host, out var literal)
                ? [literal]
                : await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            return addresses.Length > 0 && addresses.All(OutboundAddressGuard.IsPublic);
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
