// <copyright file="ScriptedServer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.Application.FiscalPrinters;

namespace FatturaFacile.IntegrationTests.Networking;

/// <summary>
/// A TCP server on an address of this machine that runs one script for each connection, one connection at a time. The traffic
/// never leaves the machine.
/// </summary>
public sealed class ScriptedServer : IAsyncDisposable
{
    private readonly TcpListener _listener;
    private readonly CancellationTokenSource _stop = new();
    private readonly Func<NetworkStream, CancellationToken, Task> _serve;
    private readonly Task _loop;

    private ScriptedServer(IPAddress address, Func<NetworkStream, CancellationToken, Task> serve)
    {
        _serve = serve;
        _listener = new TcpListener(address, 0);
        _listener.Start();
        var endpoint = (IPEndPoint)_listener.LocalEndpoint;
        Host = endpoint.Address.ToString();
        Port = endpoint.Port;
        _loop = AcceptAsync();
    }

    public string Host { get; }

    public int Port { get; }

    /// <summary>
    /// An address of a network interface that the fiscal printer rules accept: they refuse loopback, so the printers of the
    /// tests listen here. Null on a machine without any network.
    /// </summary>
    /// <returns>The address, or null.</returns>
    public static IPAddress? LanAddress() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Select(a => a.Address)
            .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && FiscalNetworkTarget.IsAllowed(a));

    public static ScriptedServer Start(IPAddress address, Func<NetworkStream, CancellationToken, Task> serve) => new(address, serve);

    /// <summary>A port of the address on which nothing listens.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The port.</returns>
    public static int UnusedPort(IPAddress address)
    {
        using var listener = new TcpListener(address, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    /// <summary>Reads one HTTP request: the head and the body that its content length announces.</summary>
    /// <param name="stream">The connection.</param>
    /// <param name="cancellationToken">A token to cancel.</param>
    /// <returns>The head and the body as text.</returns>
    public static async Task<string> ReadHttpRequestAsync(Stream stream, CancellationToken cancellationToken)
    {
        var head = new StringBuilder();
        var one = new byte[1];
        while (!head.ToString().EndsWith("\r\n\r\n", StringComparison.Ordinal))
        {
            await stream.ReadExactlyAsync(one, cancellationToken);
            head.Append((char)one[0]);
        }

        var length = head.ToString()
            .Split("\r\n")
            .Where(line => line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
            .Select(line => int.Parse(line.AsSpan("Content-Length:".Length).Trim(), CultureInfo.InvariantCulture))
            .FirstOrDefault();
        var body = new byte[length];
        await stream.ReadExactlyAsync(body, cancellationToken);
        return head + Encoding.UTF8.GetString(body);
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener.Stop();
#pragma warning disable VSTHRD003 // The accept loop is started by the constructor of this instance.
        await _loop;
#pragma warning restore VSTHRD003
        _listener.Dispose();
        _stop.Dispose();
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                using var client = await _listener.AcceptTcpClientAsync(_stop.Token);
                await ServeAsync(client);
            }
        }
        catch (Exception exception) when (exception is OperationCanceledException or SocketException or ObjectDisposedException)
        {
            // The server is stopping.
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        try
        {
            var stream = client.GetStream();
            await _serve(stream, _stop.Token);

            // A graceful end: the client reads everything, then the end of the stream.
            client.Client.Shutdown(SocketShutdown.Send);
            await stream.CopyToAsync(Stream.Null, _stop.Token);
        }
        catch (Exception exception) when (exception is IOException or SocketException)
        {
            // The client dropped the connection, which some scripts expect.
        }
    }
}
