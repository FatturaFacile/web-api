// <copyright file="CommunicationTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Infrastructure.Mail;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Communication;

/// <summary>
/// The drivers of the channels. The "mail" driver uses the installation mail server when one is configured; without it,
/// and for the local driver, nothing is sent and the result is "simulated". Nothing sent or received is logged, and a
/// request is never repeated.
/// </summary>
/// <param name="clients">The HTTP clients.</param>
/// <param name="hosts">The public host check.</param>
/// <param name="options">The provider addresses.</param>
/// <param name="installation">The installation mail server.</param>
public sealed class CommunicationTransport(IHttpClientFactory clients, IPublicHostChecker hosts, IOptions<CommunicationOptions> options, IMailTransport? installation = null) : ICommunicationTransport
{
    /// <summary>The name of the HTTP client.</summary>
    public const string ClientName = "communication-provider";

    private const int DefaultSmtpPort = 587;

    private const int SmtpTimeoutMilliseconds = 15_000;

    private const int MaxErrorLength = 300;

    /// <inheritdoc/>
    public Task<TransportResult> SendAsync(TransportMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return message.Driver switch
        {
            CommunicationDrivers.Mail => InstallationMailAsync(message, cancellationToken),
            CommunicationDrivers.Local => Task.FromResult(new TransportResult(DeliveryStatuses.Simulated, "LOCAL-" + Guid.CreateVersion7().ToString("D"))),
            CommunicationDrivers.Smtp => SmtpAsync(message, cancellationToken),
            CommunicationDrivers.Twilio => TwilioAsync(message, cancellationToken),
            CommunicationDrivers.Telegram => TelegramAsync(message, cancellationToken),
            _ => Task.FromResult(Failed("The driver is not available.")),
        };
    }

    private static TransportResult Failed(string error) => new(DeliveryStatuses.Failed, Reference: null, error);

    private static string? Value(TransportMessage message, string key) =>
        message.Credentials.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    private static string Scrub(string error, TransportMessage message)
    {
        foreach (var secret in message.Credentials.Where(p => CommunicationCredentials.Secrets.Contains(p.Key, StringComparer.Ordinal) && p.Value.Length > 3))
        {
            error = error.Replace(secret.Value, "***", StringComparison.Ordinal);
        }

        return error.Length > MaxErrorLength ? error[..MaxErrorLength] : error;
    }

    private static JsonElement Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            // A body that is not JSON carries no detail.
            return default;
        }
    }

    private static JsonElement? Member(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(property, out var value) ? value : null;

    private static string? Text(JsonElement? element, string property) =>
        element is { } parent && Member(parent, property) is { ValueKind: JsonValueKind.String or JsonValueKind.Number } value ? value.ToString() : null;

    private async Task<TransportResult> HttpAsync(
        TransportMessage message,
        string provider,
        HttpRequestMessage request,
        Func<HttpResponseMessage, JsonElement, TransportResult> read,
        CancellationToken cancellationToken)
    {
        try
        {
            using var client = clients.CreateClient(ClientName);
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var result = read(response, Parse(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false)));
            return result.Error is { } error ? result with { Error = Scrub(error, message) } : result;
        }
        catch (HttpRequestException)
        {
            return Failed(provider + " cannot be reached.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failed(provider + " did not answer in time.");
        }
    }

    private async Task<TransportResult> TwilioAsync(TransportMessage message, CancellationToken cancellationToken)
    {
        if (Value(message, CommunicationCredentials.AccountSid) is not { } sid
            || Value(message, CommunicationCredentials.AuthToken) is not { } token
            || Value(message, CommunicationCredentials.From) is not { } from)
        {
            return Failed("The Twilio credentials are not configured.");
        }

        var prefix = string.Equals(message.Channel, CommunicationChannelCodes.WhatsApp, StringComparison.Ordinal) ? "whatsapp:" : string.Empty;
        var url = new Uri(options.Value.TwilioBaseUrl, "2010-04-01/Accounts/" + Uri.EscapeDataString(sid) + "/Messages.json");
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("To", prefix + message.Recipient),
                new KeyValuePair<string, string>("From", prefix + from),
                new KeyValuePair<string, string>("Body", message.Body),
            ]),
            Headers = { Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(sid + ":" + token))) },
        };
        return await HttpAsync(
            message,
            "Twilio",
            request,
            (response, root) => response.IsSuccessStatusCode
                ? new TransportResult(DeliveryStatuses.Sent, Text(root, "sid"))
                : Failed(Text(root, "message") ?? "Twilio refused the message."),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<TransportResult> TelegramAsync(TransportMessage message, CancellationToken cancellationToken)
    {
        if (Value(message, CommunicationCredentials.BotToken) is not { } token)
        {
            return Failed("The Telegram bot token is not configured.");
        }

        // The colon of a bot token is part of the path; everything else is escaped so the token cannot change the path.
        var path = "./bot" + Uri.EscapeDataString(token).Replace("%3A", ":", StringComparison.Ordinal) + "/sendMessage";
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(options.Value.TelegramBaseUrl, path))
        {
            Content = JsonContent.Create(new { chat_id = message.Recipient, text = message.Body }),
        };
        return await HttpAsync(
            message,
            "Telegram",
            request,
            (response, root) => response.IsSuccessStatusCode && Member(root, "ok") is { ValueKind: JsonValueKind.True }
                ? new TransportResult(DeliveryStatuses.Sent, Text(Member(root, "result"), "message_id"))
                : Failed(Text(root, "description") ?? "Telegram refused the message."),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<TransportResult> InstallationMailAsync(TransportMessage message, CancellationToken cancellationToken)
    {
        if (installation is not { IsConfigured: true } || !string.Equals(message.Channel, CommunicationChannelCodes.Email, StringComparison.Ordinal))
        {
            return new TransportResult(DeliveryStatuses.Simulated);
        }

        var outgoing = new OutgoingMail(message.Recipient, message.Subject, message.Body)
        {
            IsHtml = message.IsHtml,
            Attachments = message.Attachment is { } file ? [new MailAttachment(file.FileName, file.ContentType, file.Content)] : [],
        };
        return await installation.TrySendAsync(outgoing, cancellationToken).ConfigureAwait(false)
            ? new TransportResult(DeliveryStatuses.Sent)
            : Failed("The installation mail server did not accept the message.");
    }

    private async Task<TransportResult> SmtpAsync(TransportMessage message, CancellationToken cancellationToken)
    {
        if (Value(message, CommunicationCredentials.Host) is not { } host || Value(message, CommunicationCredentials.FromAddress) is not { } from)
        {
            return Failed("The SMTP server or the sender address is not configured.");
        }

        // Checked again at send time: the name may resolve elsewhere than when it was saved.
        if (!await hosts.IsAllowedAsync(host, cancellationToken).ConfigureAwait(false))
        {
            return Failed("The SMTP server must be a public host.");
        }

        var port = int.TryParse(Value(message, CommunicationCredentials.Port), NumberStyles.None, CultureInfo.InvariantCulture, out var sent) ? sent : DefaultSmtpPort;
        try
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(from, Value(message, CommunicationCredentials.FromName)),
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = message.IsHtml,
            };
            mail.To.Add(message.Recipient);
            if (message.Attachment is { } file)
            {
                mail.Attachments.Add(new Attachment(new MemoryStream(file.Content.ToArray()), file.FileName, file.ContentType));
            }

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Timeout = SmtpTimeoutMilliseconds,
            };
            if (Value(message, CommunicationCredentials.Username) is { } user)
            {
                client.Credentials = new NetworkCredential(user, Value(message, CommunicationCredentials.Password) ?? string.Empty);
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(SmtpTimeoutMilliseconds);
            await client.SendMailAsync(mail, timeout.Token).ConfigureAwait(false);
            return new TransportResult(DeliveryStatuses.Sent);
        }
        catch (Exception exception) when (exception is SmtpException or FormatException or InvalidOperationException or ArgumentException)
        {
            return Failed(Scrub("The mail server refused the message or cannot be reached: " + exception.Message, message));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Failed("The mail server did not answer in time.");
        }
    }
}
