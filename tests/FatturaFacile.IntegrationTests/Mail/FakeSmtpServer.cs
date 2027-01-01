// <copyright file="FakeSmtpServer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Sockets;
using System.Text;

namespace FatturaFacile.IntegrationTests.Mail;

/// <summary>A one-connection SMTP server on the loopback interface, enough to receive one message.</summary>
internal sealed class FakeSmtpServer : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    public FakeSmtpServer(string recipientReply = "250 OK")
    {
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        Completed = ServeAsync(recipientReply);
    }

    public int Port { get; }

    /// <summary>Gets the task that yields the received message, headers included.</summary>
    public Task<string> Completed { get; }

    public void Dispose() => _listener.Dispose();

    private async Task<string> ServeAsync(string recipientReply)
    {
        using var client = await _listener.AcceptTcpClientAsync();
        var stream = client.GetStream();
        await using (stream)
        {
            using var reader = new StreamReader(stream, Encoding.ASCII, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            var writer = new StreamWriter(stream, Encoding.ASCII, leaveOpen: true) { NewLine = "\r\n", AutoFlush = true };
            await using (writer)
            {
                var data = new StringBuilder();
                await writer.WriteLineAsync("220 fake");
                while (await reader.ReadLineAsync() is { } line)
                {
                    if (line.StartsWith("DATA", StringComparison.OrdinalIgnoreCase))
                    {
                        await writer.WriteLineAsync("354 go");
                        while (await reader.ReadLineAsync() is { } content && !string.Equals(content, ".", StringComparison.Ordinal))
                        {
                            _ = data.AppendLine(content);
                        }

                        await writer.WriteLineAsync("250 OK");
                    }
                    else if (line.StartsWith("RCPT", StringComparison.OrdinalIgnoreCase))
                    {
                        await writer.WriteLineAsync(recipientReply);
                    }
                    else if (line.StartsWith("QUIT", StringComparison.OrdinalIgnoreCase))
                    {
                        await writer.WriteLineAsync("221 bye");
                        break;
                    }
                    else
                    {
                        await writer.WriteLineAsync("250 OK");
                    }
                }

                return data.ToString();
            }
        }
    }
}
