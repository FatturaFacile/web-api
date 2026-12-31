// <copyright file="MailConnection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using FatturaFacile.Application.CertifiedMail;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>
/// A TCP connection to a mail server: lines, counted blocks and the switch to TLS. Protocol failures are reported as
/// <see cref="CertifiedMailConnectionException"/>.
/// </summary>
public sealed class MailConnection : IAsyncDisposable
{
    private const int MaxLine = 1024 * 1024;

    private const int MaxBlock = 62 * 1024 * 1024;

    private readonly TcpClient _client = new();

    private readonly byte[] _buffer = new byte[16 * 1024];

    private readonly string _host;

#pragma warning disable IDISP008 // The stream over the socket is replaced by the TLS stream that owns it.
    private Stream _stream = Stream.Null;
#pragma warning restore IDISP008

    private int _start;

    private int _end;

    private MailConnection(string host)
    {
        _host = host;
    }

    /// <summary>Connects, with TLS from the start when asked.</summary>
    /// <param name="host">The server.</param>
    /// <param name="port">The port.</param>
    /// <param name="implicitTls">Whether TLS starts immediately.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The connection.</returns>
    public static async Task<MailConnection> OpenAsync(string host, int port, bool implicitTls, CancellationToken cancellationToken)
    {
        var connection = new MailConnection(host);
        try
        {
            await connection._client.ConnectAsync(host, port, cancellationToken).ConfigureAwait(false);
            connection._stream = connection._client.GetStream();
            if (implicitTls)
            {
                await connection.UpgradeAsync(cancellationToken).ConfigureAwait(false);
            }

            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>Switches to TLS, validating the certificate of the server.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task UpgradeAsync(CancellationToken cancellationToken)
    {
        var tls = new SslStream(_stream, leaveInnerStreamOpen: false);
        _stream = tls;
        await tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions { TargetHost = _host }, cancellationToken).ConfigureAwait(false);
        (_start, _end) = (0, 0);
    }

    /// <summary>Sends bytes as they are.</summary>
    /// <param name="data">The bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task WriteAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken)
    {
        await _stream.WriteAsync(data, cancellationToken).ConfigureAwait(false);
        await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a line.</summary>
    /// <param name="line">The line without line break.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task WriteLineAsync(string line, CancellationToken cancellationToken)
    {
        await _stream.WriteAsync(Encoding.UTF8.GetBytes(line + "\r\n"), cancellationToken).ConfigureAwait(false);
        await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a line.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line without line break.</returns>
    /// <exception cref="CertifiedMailConnectionException">The connection closed or the line is too long.</exception>
    public async Task<string> ReadLineAsync(CancellationToken cancellationToken)
    {
        var line = new List<byte>(256);
        while (line.Count < MaxLine)
        {
            await FillAsync(cancellationToken).ConfigureAwait(false);
            var value = _buffer[_start++];
            if (value == '\n')
            {
                return Encoding.Latin1.GetString([.. line]).TrimEnd('\r');
            }

            line.Add(value);
        }

        throw new CertifiedMailConnectionException("connection_unreachable");
    }

    /// <summary>Reads a block of a known length.</summary>
    /// <param name="length">The number of bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="CertifiedMailConnectionException">The connection closed or the block is too large.</exception>
    public async Task<byte[]> ReadBlockAsync(long length, CancellationToken cancellationToken)
    {
        if (length is < 0 or > MaxBlock)
        {
            throw new CertifiedMailConnectionException("connection_unreachable");
        }

        var block = new byte[length];
        var filled = 0;
        while (filled < block.Length)
        {
            await FillAsync(cancellationToken).ConfigureAwait(false);
            var count = Math.Min(_end - _start, block.Length - filled);
            Array.Copy(_buffer, _start, block, filled, count);
            _start += count;
            filled += count;
        }

        return block;
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        await _stream.DisposeAsync().ConfigureAwait(false);
        _client.Dispose();
    }

    private async Task FillAsync(CancellationToken cancellationToken)
    {
        if (_start < _end)
        {
            return;
        }

        _start = 0;
        _end = await _stream.ReadAsync(_buffer, cancellationToken).ConfigureAwait(false);
        if (_end == 0)
        {
            throw new CertifiedMailConnectionException("connection_unreachable");
        }
    }
}
