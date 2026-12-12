// <copyright file="TcpPackingScaleClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.Application.Wms.PackingStations;

namespace FatturaFacile.Infrastructure.Wms;

/// <summary>
/// Reads the first line of a network scale over TCP. The server never connects to its own loopback or to link-local addresses (cloud metadata), and gives up after the timeout.
/// </summary>
public sealed class TcpPackingScaleClient : IPackingScaleClient
{
    private const int MaxLineBytes = 128;

    /// <summary>
    /// Tells whether the server may connect to an address.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <returns>False for the loopback, the unspecified and the link-local addresses.</returns>
    public static bool IsAllowed(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);
        var plain = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        var blocked = IPAddress.IsLoopback(plain) || plain.Equals(IPAddress.Any) || plain.Equals(IPAddress.IPv6Any);
        return !blocked && !IsLinkLocal(plain);
    }

    /// <inheritdoc />
    public Task<string?> ReadLineAsync(string endpoint, TimeSpan timeout, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        return ReadCoreAsync(endpoint, timeout, cancellationToken);
    }

    private static bool IsLinkLocal(IPAddress address) =>
        address.IsIPv6LinkLocal || (address.AddressFamily == AddressFamily.InterNetwork && address.GetAddressBytes() is [169, 254, ..]);

    private static async Task<string?> ReadCoreAsync(string endpoint, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var separator = endpoint.LastIndexOf(':', StringComparison.Ordinal);
        if (separator < 1 || !int.TryParse(endpoint.AsSpan(separator + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var port) || port is < 1 or > 65535)
        {
            return null;
        }

        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(timeout);
        try
        {
            var addresses = await Dns.GetHostAddressesAsync(endpoint[..separator], budget.Token).ConfigureAwait(false);
            if (addresses.Length == 0 || !addresses.All(IsAllowed))
            {
                return null;
            }

            using var client = new TcpClient();
            await client.ConnectAsync(addresses[0], port, budget.Token).ConfigureAwait(false);
            return await ReadFirstLineAsync(client, budget.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException or IOException)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                throw;
            }

            return null;
        }
    }

    private static async Task<string?> ReadFirstLineAsync(TcpClient client, CancellationToken cancellationToken)
    {
        var buffer = new byte[MaxLineBytes];
        var read = 0;
        await using var stream = client.GetStream();
        while (read < buffer.Length)
        {
            var count = await stream.ReadAsync(buffer.AsMemory(read), cancellationToken).ConfigureAwait(false);
            if (count == 0)
            {
                break;
            }

            read += count;
            if (Array.IndexOf(buffer, (byte)'\n', 0, read) >= 0)
            {
                break;
            }
        }

        return read == 0 ? null : Encoding.ASCII.GetString(buffer, 0, read);
    }
}
