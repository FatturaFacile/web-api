// <copyright file="MailboxConnector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.CertifiedMail;

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>
/// Reads the mailboxes: PEC providers and Swiss platforms without API over IMAP and SMTP, Swiss platforms with an API
/// over HTTPS. Only public hosts are contacted, checked again at every connection.
/// </summary>
/// <param name="hosts">The public host check.</param>
/// <param name="clients">The HTTP clients.</param>
public sealed class MailboxConnector(IPublicHostChecker hosts, IHttpClientFactory clients) : ICertifiedMailConnector
{
    /// <summary>The name of the HTTP client of the platform APIs.</summary>
    public const string HttpClientName = "certified-mail";

    private const int BatchSize = 200;

    private const int ApiBatchSize = 100;

    private static readonly TimeSpan Limit = TimeSpan.FromMinutes(5);

    private static readonly TimeSpan TestLimit = TimeSpan.FromSeconds(30);

    private static readonly Type[] TransportFailures =
    [
        typeof(SocketException), typeof(IOException), typeof(AuthenticationException), typeof(HttpRequestException),
        typeof(JsonException), typeof(FormatException), typeof(KeyNotFoundException), typeof(InvalidOperationException),
    ];

    /// <inheritdoc/>
    public Task<ConnectionCheck> TestAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return GuardAsync(token => UsesApi(settings) ? PingAsync(settings, token) : TestMailAsync(settings, token), TestLimit, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MailboxFetch> FetchAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return GuardAsync(token => UsesApi(settings) ? FetchApiAsync(settings, token) : FetchImapAsync(settings, token), Limit, cancellationToken);
    }

    /// <inheritdoc/>
    public Task SendAsync(MailboxSettings settings, OutboundMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(mail);
        return GuardAsync(
            async token =>
            {
                if (UsesApi(settings))
                {
                    await PostAsync(settings, mail, token).ConfigureAwait(false);
                }
                else
                {
                    await SmtpSendAsync(settings, mail, token).ConfigureAwait(false);
                }

                return true;
            },
            Limit,
            cancellationToken);
    }

    private static bool UsesApi(MailboxSettings settings) =>
        CertifiedMailVocabulary.IsSwissPlatform(settings.ProviderType) && !string.IsNullOrEmpty(settings.ApiBaseUrl);

    private static async Task<T> GuardAsync<T>(Func<CancellationToken, Task<T>> work, TimeSpan limit, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(limit);
        try
        {
            return await work(timeout.Token).ConfigureAwait(false);
        }
        catch (Exception exception) when (Array.Exists(TransportFailures, type => type.IsInstanceOfType(exception)))
        {
            throw new CertifiedMailConnectionException("connection_unreachable", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new CertifiedMailConnectionException("connection_unreachable", exception);
        }
    }

    private static List<PlatformReceipt> Receipts(JsonElement message)
    {
        var receipts = new List<PlatformReceipt>();
        if (!message.TryGetProperty("receipts", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            return receipts;
        }

#pragma warning disable IDISP004 // The array enumerators hold nothing to release.
        foreach (var item in items.EnumerateArray())
        {
            var issued = DateTimeOffset.TryParse(Text(item, "issued_at"), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at)
                ? at.UtcDateTime
                : (DateTime?)null;
            receipts.Add(new PlatformReceipt(Text(item, "type") ?? string.Empty, issued, Text(item, "token"), Text(item, "reference")));
        }
#pragma warning restore IDISP004

        return receipts;
    }

    private static string? Text(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>Opens an SMTP session and signs in; the caller disposes the connection.</summary>
    /// <param name="settings">The mailbox.</param>
    /// <param name="host">The SMTP host.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signed-in connection.</returns>
    private static async Task<MailConnection> SmtpOpenAsync(MailboxSettings settings, string host, CancellationToken cancellationToken)
    {
        var startTls = string.Equals(settings.SmtpEncryption, "tls", StringComparison.Ordinal);
        var connection = await MailConnection.OpenAsync(host, settings.SmtpPort ?? MailboxPresets.SmtpPort, !startTls, cancellationToken).ConfigureAwait(false);
        try
        {
            await ReplyAsync(connection, "220", cancellationToken).ConfigureAwait(false);
            await SendAsync(connection, "EHLO fatturafacile", "250", cancellationToken).ConfigureAwait(false);
            if (startTls)
            {
                await SendAsync(connection, "STARTTLS", "220", cancellationToken).ConfigureAwait(false);
                await connection.UpgradeAsync(cancellationToken).ConfigureAwait(false);
                await SendAsync(connection, "EHLO fatturafacile", "250", cancellationToken).ConfigureAwait(false);
            }

            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"\0{settings.Username}\0{settings.Password}"));
            await SendAsync(connection, "AUTH PLAIN " + credentials, "235", cancellationToken).ConfigureAwait(false);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    /// <summary>Transparency of RFC 5321: a line starting with a dot gets a second one.</summary>
    /// <param name="source">The message source.</param>
    /// <returns>The data to send, ended by the final dot.</returns>
    private static byte[] Stuffed(ReadOnlySpan<byte> source)
    {
        var data = new List<byte>(source.Length + 64);
        var lineStart = true;
        foreach (var value in source)
        {
            if (lineStart && value == (byte)'.')
            {
                data.Add(value);
            }

            data.Add(value);
            lineStart = value == (byte)'\n';
        }

        if (!lineStart)
        {
            data.AddRange("\r\n"u8);
        }

        data.AddRange(".\r\n"u8);
        return [.. data];
    }

    private static async Task SendAsync(MailConnection connection, string command, string expected, CancellationToken cancellationToken)
    {
        await connection.WriteLineAsync(command, cancellationToken).ConfigureAwait(false);
        await ReplyAsync(connection, expected, cancellationToken).ConfigureAwait(false);
    }

    private static async Task ReplyAsync(MailConnection connection, string expected, CancellationToken cancellationToken)
    {
        string line;
        do
        {
            line = await connection.ReadLineAsync(cancellationToken).ConfigureAwait(false);
        }
        while (line.Length > 3 && line[3] == '-');

        if (!line.StartsWith(expected, StringComparison.Ordinal))
        {
            throw new CertifiedMailConnectionException("connection_refused");
        }
    }

    private async Task RequirePublicAsync(string host, CancellationToken cancellationToken)
    {
        if (!await hosts.IsAllowedAsync(host, cancellationToken).ConfigureAwait(false))
        {
            throw new CertifiedMailConnectionException("connection_host_not_public");
        }
    }

    private async Task SmtpSendAsync(MailboxSettings settings, OutboundMail mail, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(settings.SmtpHost) || string.IsNullOrEmpty(settings.Username))
        {
            throw new CertifiedMailConnectionException("connection_not_configured");
        }

        await RequirePublicAsync(settings.SmtpHost, cancellationToken).ConfigureAwait(false);
        var connection = await SmtpOpenAsync(settings, settings.SmtpHost, cancellationToken).ConfigureAwait(false);
        await using (connection.ConfigureAwait(false))
        {
            await SendAsync(connection, $"MAIL FROM:<{mail.From}>", "250", cancellationToken).ConfigureAwait(false);
            foreach (var recipient in mail.To)
            {
                await SendAsync(connection, $"RCPT TO:<{recipient}>", "25", cancellationToken).ConfigureAwait(false);
            }

            await SendAsync(connection, "DATA", "354", cancellationToken).ConfigureAwait(false);
            await connection.WriteAsync(Stuffed(mail.Source.Span), cancellationToken).ConfigureAwait(false);
            await ReplyAsync(connection, "250", cancellationToken).ConfigureAwait(false);
            await connection.WriteLineAsync("QUIT", cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task PostAsync(MailboxSettings settings, OutboundMail mail, CancellationToken cancellationToken)
    {
        var address = await ApiAddressAsync(settings, "/messages", cancellationToken).ConfigureAwait(false);
        using var client = clients.CreateClient(HttpClientName);
        using var request = new HttpRequestMessage(HttpMethod.Post, address);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
        request.Content = JsonContent.Create(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["message_id"] = mail.MessageId,
            ["from"] = mail.From,
            ["to"] = mail.To,
            ["subject"] = mail.Subject,
            ["body"] = mail.Body,
            ["attachments"] = mail.Attachments
                .Select(a => new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["name"] = a.Name,
                    ["mime"] = a.MimeType,
                    ["content_base64"] = Convert.ToBase64String(a.Content.Span),
                })
                .ToList(),
        });
        using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new CertifiedMailConnectionException("connection_refused");
        }
    }

    private async Task<Uri> ApiAddressAsync(MailboxSettings settings, string path, CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(settings.ApiBaseUrl!.TrimEnd('/') + path, UriKind.Absolute, out var address) || !string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            throw new CertifiedMailConnectionException("connection_not_configured");
        }

        await RequirePublicAsync(address.Host, cancellationToken).ConfigureAwait(false);
        return address;
    }

    private async Task<(MailConnection Connection, ImapSession Session)> ImapAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(settings.ImapHost) || string.IsNullOrEmpty(settings.Username))
        {
            throw new CertifiedMailConnectionException("connection_not_configured");
        }

        await RequirePublicAsync(settings.ImapHost, cancellationToken).ConfigureAwait(false);
        var startTls = string.Equals(settings.ImapEncryption, "tls", StringComparison.Ordinal);
        var connection = await MailConnection.OpenAsync(settings.ImapHost, settings.ImapPort ?? MailboxPresets.ImapPort, !startTls, cancellationToken).ConfigureAwait(false);
        try
        {
            var session = new ImapSession(connection);
            await session.LoginAsync(settings, startTls, cancellationToken).ConfigureAwait(false);
            return (connection, session);
        }
        catch
        {
            await connection.DisposeAsync().ConfigureAwait(false);
            throw;
        }
    }

    private async Task<ConnectionCheck> TestMailAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        var (connection, session) = await ImapAsync(settings, cancellationToken).ConfigureAwait(false);
        long? validity;
        await using (connection.ConfigureAwait(false))
        {
            validity = await session.SelectInboxAsync(cancellationToken).ConfigureAwait(false);
        }

        var smtp = false;
        if (!string.IsNullOrEmpty(settings.SmtpHost))
        {
            await RequirePublicAsync(settings.SmtpHost, cancellationToken).ConfigureAwait(false);
            var outgoing = await SmtpOpenAsync(settings, settings.SmtpHost, cancellationToken).ConfigureAwait(false);
            await using (outgoing.ConfigureAwait(false))
            {
                await outgoing.WriteLineAsync("QUIT", cancellationToken).ConfigureAwait(false);
                smtp = true;
            }
        }

        return new ConnectionCheck(new Dictionary<string, object?>(StringComparer.Ordinal) { ["uid_validity"] = validity, ["smtp"] = smtp });
    }

    private async Task<MailboxFetch> FetchImapAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        var (connection, session) = await ImapAsync(settings, cancellationToken).ConfigureAwait(false);
        await using (connection.ConfigureAwait(false))
        {
            var validity = await session.SelectInboxAsync(cancellationToken).ConfigureAwait(false);

            // A new UIDVALIDITY renumbers the mailbox: read it again, stored messages are skipped.
            var after = settings.UidValidity is not null && validity != settings.UidValidity ? 0 : settings.LastUid;
            var messages = new List<FetchedMessage>();
            foreach (var uid in (await session.SearchAsync(after, cancellationToken).ConfigureAwait(false)).Take(BatchSize))
            {
                if (await session.FetchAsync(uid, cancellationToken).ConfigureAwait(false) is { } raw)
                {
                    messages.Add(new FetchedMessage(raw, uid, []));
                }

                after = uid;
            }

            return new MailboxFetch(messages, after, validity, Watermark: null);
        }
    }

    private async Task<HttpResponseMessage> GetAsync(MailboxSettings settings, string path, CancellationToken cancellationToken)
    {
        var address = await ApiAddressAsync(settings, path, cancellationToken).ConfigureAwait(false);
        using var client = clients.CreateClient(HttpClientName);
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
        var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        var key = response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ? "connection_refused" : "connection_unreachable";
#pragma warning disable IDISP017 // Only a failed response is disposed here; a successful one belongs to the caller.
        response.Dispose();
#pragma warning restore IDISP017
        throw new CertifiedMailConnectionException(key);
    }

    private async Task<ConnectionCheck> PingAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        using var response = await GetAsync(settings, "/ping", cancellationToken).ConfigureAwait(false);
        return new ConnectionCheck(new Dictionary<string, object?>(StringComparer.Ordinal) { ["mode"] = "api", ["platform"] = settings.ProviderType });
    }

    private async Task<MailboxFetch> FetchApiAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        var path = string.Create(CultureInfo.InvariantCulture, $"/messages?since={Uri.EscapeDataString(settings.ApiWatermark ?? string.Empty)}&limit={ApiBatchSize}");
        using var response = await GetAsync(settings, path, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
        var messages = new List<FetchedMessage>();
#pragma warning disable IDISP004 // The array enumerators hold nothing to release.
        foreach (var item in body.GetProperty("messages").EnumerateArray())
        {
            var raw = Text(item, "raw_eml_base64") is { Length: > 0 } encoded ? Convert.FromBase64String(encoded) : [];
            messages.Add(new FetchedMessage(raw, Uid: null, Receipts(item)));
        }
#pragma warning restore IDISP004

        return new MailboxFetch(messages, settings.LastUid, settings.UidValidity, Text(body, "watermark"));
    }
}
