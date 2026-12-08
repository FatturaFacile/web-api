// <copyright file="PecProtocol.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Infrastructure.Sdi;

/// <summary>
/// The few SMTP and IMAP commands a login check needs, over an already open stream. No message is ever sent or read.
/// </summary>
internal static class PecProtocol
{
    private const int MaxLineLength = 4096;
    private const int MaxResponseLines = 200;

    /// <summary>
    /// Logs in to an SMTP server with "AUTH LOGIN".
    /// </summary>
    /// <param name="channel">The connection, before the greeting.</param>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><see langword="true"/> when the login is accepted.</returns>
    public static async Task<bool> SmtpLoginAsync(
        PecChannel channel,
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        if (!await SmtpReplyAsync(channel.Stream, "220", cancellationToken).ConfigureAwait(false)
            || !await SmtpCommandAsync(channel.Stream, "EHLO fatturafacile", "250", cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        if (channel.NeedsUpgrade)
        {
            if (!await SmtpCommandAsync(channel.Stream, "STARTTLS", "220", cancellationToken).ConfigureAwait(false))
            {
                return false;
            }

            await channel.UpgradeAsync(cancellationToken).ConfigureAwait(false);
            if (!await SmtpCommandAsync(channel.Stream, "EHLO fatturafacile", "250", cancellationToken).ConfigureAwait(false))
            {
                return false;
            }
        }

        var accepted = await SmtpCommandAsync(channel.Stream, "AUTH LOGIN", "334", cancellationToken).ConfigureAwait(false)
            && await SmtpCommandAsync(channel.Stream, Base64(username), "334", cancellationToken).ConfigureAwait(false)
            && await SmtpCommandAsync(channel.Stream, Base64(password), "235", cancellationToken).ConfigureAwait(false);
        await WriteLineAsync(channel.Stream, "QUIT", cancellationToken).ConfigureAwait(false);
        return accepted;
    }

    /// <summary>
    /// Logs in to an IMAP server and opens the inbox.
    /// </summary>
    /// <param name="channel">The connection, before the greeting.</param>
    /// <param name="username">The user name.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><see langword="true"/> when the inbox opens.</returns>
    public static async Task<bool> ImapOpenInboxAsync(
        PecChannel channel,
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        var greeting = await ReadLineAsync(channel.Stream, cancellationToken).ConfigureAwait(false);
        if (greeting?.StartsWith("* OK", StringComparison.OrdinalIgnoreCase) != true)
        {
            return false;
        }

        if (channel.NeedsUpgrade)
        {
            if (!await ImapCommandAsync(channel.Stream, "a0", "STARTTLS", cancellationToken).ConfigureAwait(false))
            {
                return false;
            }

            await channel.UpgradeAsync(cancellationToken).ConfigureAwait(false);
        }

        var opened = await ImapCommandAsync(channel.Stream, "a1", $"LOGIN {Quote(username)} {Quote(password)}", cancellationToken).ConfigureAwait(false)
            && await ImapCommandAsync(channel.Stream, "a2", "SELECT INBOX", cancellationToken).ConfigureAwait(false);
        await WriteLineAsync(channel.Stream, "a3 LOGOUT", cancellationToken).ConfigureAwait(false);
        return opened;
    }

    private static string Base64(string value) => Convert.ToBase64String(Encoding.UTF8.GetBytes(value));

    private static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";

    private static async Task<bool> SmtpCommandAsync(Stream stream, string command, string expected, CancellationToken cancellationToken)
    {
        await WriteLineAsync(stream, command, cancellationToken).ConfigureAwait(false);
        return await SmtpReplyAsync(stream, expected, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<bool> SmtpReplyAsync(Stream stream, string expected, CancellationToken cancellationToken)
    {
        for (var count = 0; count < MaxResponseLines; count++)
        {
            var line = await ReadLineAsync(stream, cancellationToken).ConfigureAwait(false);
            if (line is null)
            {
                return false;
            }

            // A hyphen after the code announces more lines of the same reply.
            if (line.Length < 4 || line[3] != '-')
            {
                return line.StartsWith(expected, StringComparison.Ordinal);
            }
        }

        return false;
    }

    private static async Task<bool> ImapCommandAsync(Stream stream, string tag, string command, CancellationToken cancellationToken)
    {
        await WriteLineAsync(stream, $"{tag} {command}", cancellationToken).ConfigureAwait(false);
        var prefix = tag + " ";
        for (var count = 0; count < MaxResponseLines; count++)
        {
            var line = await ReadLineAsync(stream, cancellationToken).ConfigureAwait(false);
            if (line is null)
            {
                return false;
            }

            if (line.StartsWith(prefix, StringComparison.Ordinal))
            {
                return line.AsSpan(prefix.Length).StartsWith("OK", StringComparison.OrdinalIgnoreCase);
            }
        }

        return false;
    }

    private static async Task WriteLineAsync(Stream stream, string line, CancellationToken cancellationToken)
    {
        await stream.WriteAsync(Encoding.UTF8.GetBytes(line + "\r\n"), cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one byte at a time: nothing may be buffered past the line where the connection turns into TLS.
    /// </summary>
    /// <param name="stream">The connection.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The line, or <see langword="null"/> at the end of the stream or past the length limit.</returns>
    private static async Task<string?> ReadLineAsync(Stream stream, CancellationToken cancellationToken)
    {
        var buffer = new byte[1];
        var line = new StringBuilder();
        while (line.Length < MaxLineLength)
        {
            if (await stream.ReadAsync(buffer, cancellationToken).ConfigureAwait(false) == 0)
            {
                return null;
            }

            if (buffer[0] == '\n')
            {
                return line.ToString().TrimEnd('\r');
            }

            _ = line.Append((char)buffer[0]);
        }

        return null;
    }
}
