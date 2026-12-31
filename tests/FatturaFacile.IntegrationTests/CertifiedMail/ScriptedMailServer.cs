// <copyright file="ScriptedMailServer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using System.Text;

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// A mail server on the loopback interface for one connection: it sends its whole script at once, closes its side and
/// records what the client writes until the client hangs up.
/// </summary>
internal sealed class ScriptedMailServer : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    private readonly Task<string> _received;

    public ScriptedMailServer(byte[] script)
    {
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _received = ServeAsync(script);
    }

    public ScriptedMailServer(params string[] lines)
        : this(Encoding.Latin1.GetBytes(string.Concat(lines.Select(l => l + "\r\n"))))
    {
    }

    /// <summary>Gets the host of the server.</summary>
    public static string Host => "127.0.0.1";

    /// <summary>Gets the port the server listens on.</summary>
    public int Port { get; }

    /// <summary>Gets what the client wrote, once it has closed the connection.</summary>
    /// <returns>The text.</returns>
    public Task<string> ReceivedAsync() => _received.WaitAsync(TimeSpan.FromSeconds(30));

    public void Dispose() => _listener.Dispose();

    private async Task<string> ServeAsync(byte[] script)
    {
        using var client = await _listener.AcceptTcpClientAsync();
        var stream = client.GetStream();
        await using var received = new MemoryStream();
        try
        {
            await stream.WriteAsync(script);
            client.Client.Shutdown(SocketShutdown.Send);
            await stream.CopyToAsync(received);
        }
        catch (Exception exception) when (exception is IOException or SocketException)
        {
            // The client hung up without reading the whole script.
        }

        return Encoding.Latin1.GetString(received.ToArray());
    }
}
