// <copyright file="DnsPublicHostChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Allows a mail host only when every address it resolves to is public, unless the installation allows private ones.
/// A name that does not resolve is refused.
/// </summary>
/// <param name="options">The installation settings.</param>
public sealed class DnsPublicHostChecker(IOptions<SdiOptions> options) : IPublicHostChecker
{
    /// <inheritdoc/>
    public Task<bool> IsAllowedAsync(string host, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(host);
        return IsAllowedCoreAsync(host, cancellationToken);
    }

    private async Task<bool> IsAllowedCoreAsync(string host, CancellationToken cancellationToken)
    {
        // A bare host name or address only: no scheme, port, path or blank.
        if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
        {
            return false;
        }

        if (options.Value.AllowPrivateMailHosts)
        {
            return true;
        }

        try
        {
            var addresses = await Dns.GetHostAddressesAsync(host, cancellationToken).ConfigureAwait(false);
            return addresses.Length > 0 && Array.TrueForAll(addresses, OutboundAddressGuard.IsPublic);
        }
        catch (Exception exception) when (exception is SocketException or ArgumentException)
        {
            return false;
        }
    }
}
