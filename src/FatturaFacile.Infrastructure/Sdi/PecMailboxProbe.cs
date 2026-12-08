// <copyright file="PecMailboxProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using FatturaFacile.Application.Sdi.Connection;
using FatturaFacile.Infrastructure.Iam.Sso;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// Checks a certified mailbox over TCP and TLS. Only the standard mail ports are reached, and only public addresses
/// unless the installation allows private ones, so the check cannot be used to explore the network of the server.
/// </summary>
/// <param name="options">The installation settings.</param>
public sealed class PecMailboxProbe(IOptions<SdiOptions> options) : IPecMailboxProbe
{
    private const int ImplicitSmtpPort = 465;
    private const int ImplicitImapPort = 993;
    private static readonly int[] SmtpPorts = [ImplicitSmtpPort, 587, 25];
    private static readonly int[] ImapPorts = [ImplicitImapPort, 143];
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);

    /// <inheritdoc/>
    public Task<bool> CanSendAsync(PecEndpoint endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return ProbeAsync(endpoint, SmtpPorts, ImplicitSmtpPort, PecProtocol.SmtpLoginAsync, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> CanReceiveAsync(PecEndpoint endpoint, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        return ProbeAsync(endpoint, ImapPorts, ImplicitImapPort, PecProtocol.ImapOpenInboxAsync, cancellationToken);
    }

    private static bool IsSingleLine(string value) => value.AsSpan().IndexOfAny('\r', '\n', '\0') < 0;

    private static Func<CancellationToken, Task> Handshake(SslStream tls, string host) =>
        token => tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions { TargetHost = host }, token);

    private async Task<bool> ProbeAsync(
        PecEndpoint endpoint,
        int[] ports,
        int implicitPort,
        Func<PecChannel, string, string, CancellationToken, Task<bool>> login,
        CancellationToken cancellationToken)
    {
        if (!ports.Contains(endpoint.Port) || !IsSingleLine(endpoint.Username) || !IsSingleLine(endpoint.Password))
        {
            return false;
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        try
        {
            var resolved = await Dns.GetHostAddressesAsync(endpoint.Host, timeout.Token).ConfigureAwait(false);
            var addresses = resolved.Where(a => options.Value.AllowPrivateMailHosts || OutboundAddressGuard.IsPublic(a)).ToArray();
            if (addresses.Length == 0)
            {
                return false;
            }

            // The connection goes to the addresses just checked, never to a second resolution of the name.
            using var client = new TcpClient();
            await client.ConnectAsync(addresses, endpoint.Port, timeout.Token).ConfigureAwait(false);
            var network = client.GetStream();
            await using (network.ConfigureAwait(false))
            {
                var tls = new SslStream(network, leaveInnerStreamOpen: true);
                await using (tls.ConfigureAwait(false))
                {
                    var handshake = Handshake(tls, endpoint.Host);

                    PecChannel channel;
                    if (endpoint.Port == implicitPort)
                    {
                        await handshake(timeout.Token).ConfigureAwait(false);
                        channel = new PecChannel(tls);
                    }
                    else
                    {
                        channel = new PecChannel(network, tls, handshake);
                    }

                    return await login(channel, endpoint.Username, endpoint.Password, timeout.Token).ConfigureAwait(false);
                }
            }
        }
        catch (Exception exception) when (exception is SocketException or IOException or AuthenticationException or ArgumentException
            || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return false;
        }
    }
}
