// <copyright file="SsoHttpHandlerFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// Creates the HTTP handler used to reach identity providers: no redirects, and the addresses are checked at connect
/// time (after DNS resolution) so a host name cannot be pointed at an internal address.
/// </summary>
public static class SsoHttpHandlerFactory
{
    /// <summary>
    /// Creates the handler.
    /// </summary>
    /// <param name="options">The outbound settings.</param>
    /// <returns>The handler.</returns>
    public static HttpMessageHandler Create(SsoHttpOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            ConnectTimeout = TimeSpan.FromSeconds(5),
            ConnectCallback = (context, cancellationToken) => ConnectAsync(context.DnsEndPoint, options.AllowPrivateNetworks, cancellationToken),
        };
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The socket is disposed on failure and otherwise owned by the returned NetworkStream (ownsSocket: true), which the handler disposes.")]
    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP001:Dispose created", Justification = "The socket is disposed on failure and otherwise owned by the returned NetworkStream (ownsSocket: true), which the handler disposes.")]
    private static async ValueTask<Stream> ConnectAsync(DnsEndPoint endpoint, bool allowPrivate, CancellationToken cancellationToken)
    {
        var addresses = await Dns.GetHostAddressesAsync(endpoint.Host, cancellationToken).ConfigureAwait(false);
        var allowed = addresses.Where(a => allowPrivate || OutboundAddressGuard.IsPublic(a)).ToList();
        if (allowed.Count == 0)
        {
            throw new HttpRequestException("The identity provider host resolves to an address that is not allowed.");
        }

        var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
        try
        {
            await socket.ConnectAsync(new IPEndPoint(allowed[0], endpoint.Port), cancellationToken).ConfigureAwait(false);
            return new NetworkStream(socket, ownsSocket: true);
        }
        catch
        {
            socket.Dispose();
            throw;
        }
    }
}
