// <copyright file="ImapSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.CertifiedMail;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>
/// The few IMAP commands the reading needs: login, selection of the inbox, search by unique identifier and fetch.
/// </summary>
/// <param name="connection">The open connection.</param>
public sealed class ImapSession(MailConnection connection)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(2);

    private int _tag;

    /// <summary>Reads the greeting, secures the connection when needed and logs in.</summary>
    /// <param name="settings">The mailbox.</param>
    /// <param name="startTls">Whether TLS is negotiated with STARTTLS.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LoginAsync(MailboxSettings settings, bool startTls, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return LoginCoreAsync(settings, startTls, cancellationToken);
    }

    /// <summary>Selects the inbox.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Its UIDVALIDITY.</returns>
    public async Task<long?> SelectInboxAsync(CancellationToken cancellationToken)
    {
        var (lines, _) = await CommandAsync("SELECT INBOX", cancellationToken).ConfigureAwait(false);
        var match = lines.Select(l => Regex.Match(l, "UIDVALIDITY (?<v>\\d+)", RegexOptions.ExplicitCapture, Timeout)).FirstOrDefault(m => m.Success);
        return match is null ? null : long.Parse(match.Groups["v"].Value, CultureInfo.InvariantCulture);
    }

    /// <summary>The identifiers above the cursor, ascending.</summary>
    /// <param name="after">The last identifier read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers.</returns>
    public async Task<IReadOnlyList<long>> SearchAsync(long after, CancellationToken cancellationToken)
    {
        var command = string.Create(CultureInfo.InvariantCulture, $"UID SEARCH UID {after + 1}:*");
        var (lines, _) = await CommandAsync(command, cancellationToken).ConfigureAwait(false);
        return lines
            .Where(l => l.StartsWith("* SEARCH", StringComparison.OrdinalIgnoreCase))
            .SelectMany(l => l[8..].Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Select(v => long.Parse(v, CultureInfo.InvariantCulture))

            // "n:*" also returns the last message when nothing is newer.
            .Where(v => v > after)
            .Order()
            .ToList();
    }

    /// <summary>One raw message, left unread on the server.</summary>
    /// <param name="uid">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message, or null when it is gone.</returns>
    public async Task<byte[]?> FetchAsync(long uid, CancellationToken cancellationToken)
    {
        var command = string.Create(CultureInfo.InvariantCulture, $"UID FETCH {uid} BODY.PEEK[]");
        var (_, blocks) = await CommandAsync(command, cancellationToken).ConfigureAwait(false);
        return blocks.Count == 0 ? null : blocks[0];
    }

    private static string Quote(string? value)
    {
        var text = value ?? string.Empty;
        return text.AsSpan().ContainsAny('\r', '\n', '\0')
            ? throw new CertifiedMailConnectionException("connection_refused")
            : "\"" + text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";
    }

    private async Task LoginCoreAsync(MailboxSettings settings, bool startTls, CancellationToken cancellationToken)
    {
        _ = await connection.ReadLineAsync(cancellationToken).ConfigureAwait(false);
        if (startTls)
        {
            _ = await CommandAsync("STARTTLS", cancellationToken).ConfigureAwait(false);
            await connection.UpgradeAsync(cancellationToken).ConfigureAwait(false);
        }

        _ = await CommandAsync($"LOGIN {Quote(settings.Username)} {Quote(settings.Password)}", cancellationToken, "connection_refused").ConfigureAwait(false);
    }

    private async Task<(List<string> Lines, List<byte[]> Blocks)> CommandAsync(string command, CancellationToken cancellationToken, string failure = "connection_unreachable")
    {
        var tag = string.Create(CultureInfo.InvariantCulture, $"A{++_tag}");
        await connection.WriteLineAsync($"{tag} {command}", cancellationToken).ConfigureAwait(false);
        var lines = new List<string>();
        var blocks = new List<byte[]>();
        while (true)
        {
            var line = await connection.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (line.StartsWith(tag + " ", StringComparison.Ordinal))
            {
                return line[(tag.Length + 1)..].StartsWith("OK", StringComparison.OrdinalIgnoreCase)
                    ? (lines, blocks)
                    : throw new CertifiedMailConnectionException(failure);
            }

            lines.Add(line);
            var literal = Regex.Match(line, "\\{(?<n>\\d{1,10})\\}$", RegexOptions.ExplicitCapture, Timeout);
            if (literal.Success)
            {
                blocks.Add(await connection.ReadBlockAsync(long.Parse(literal.Groups["n"].Value, CultureInfo.InvariantCulture), cancellationToken).ConfigureAwait(false));
            }
        }
    }
}
