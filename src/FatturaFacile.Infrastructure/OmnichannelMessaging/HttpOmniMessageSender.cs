// <copyright file="HttpOmniMessageSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.OmnichannelMessaging;

/// <summary>
/// Sends texts and approved templates over HTTPS at the fixed provider addresses. Nothing sent or received is logged, and a
/// request is never repeated: a timed out send may already have reached the customer.
/// </summary>
/// <param name="clients">The HTTP clients.</param>
/// <param name="options">The provider addresses.</param>
public sealed class HttpOmniMessageSender(IHttpClientFactory clients, IOptions<OmnichannelOptions> options) : IOmniMessageSender
{
    private const int MaxErrorLength = 500;

    private const int MaxIdLength = 120;

    private const int MaxCaptionLength = 1024;

    private const int MaxCallbackDataBytes = 64;

    /// <inheritdoc/>
    public Task<OmniSendResult> SendAsync(OmniSendRequest message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        return SendCoreAsync(message, cancellationToken);
    }

    private static string? Value(OmniSendRequest message, string key) =>
        message.Account.Credentials.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    private static Dictionary<string, object> Fields(params (string Name, object? Value)[] members) =>
        members.Where(m => m.Value is not null).ToDictionary(m => m.Name, m => m.Value!, StringComparer.Ordinal);

    private static HttpRequestMessage Json(Uri url, object body) => new(HttpMethod.Post, url) { Content = JsonContent.Create(body) };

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
        element is { } parent && Member(parent, property) is { } value && value.ValueKind is JsonValueKind.String or JsonValueKind.Number
            ? value.ToString()
            : null;

    private static string? ExternalId(string channelType, JsonElement root) => channelType switch
    {
        OmniChannelTypes.WhatsApp => Member(root, "messages") is { ValueKind: JsonValueKind.Array } list && list.GetArrayLength() > 0 ? Text(list[0], "id") : null,
        OmniChannelTypes.Telegram => Text(Member(root, "result"), "message_id"),
        OmniChannelTypes.SmsTwilio => Text(root, "sid"),
        OmniChannelTypes.SmsSkebby => Text(root, "order_id") ?? Text(root, "internal_order_id"),
        _ => Text(root, "id") ?? Text(root, "message_id"),
    };

    private static bool Accepted(string channelType, HttpResponseMessage response, JsonElement root) => response.IsSuccessStatusCode && channelType switch
    {
        OmniChannelTypes.Telegram => Member(root, "ok") is { ValueKind: JsonValueKind.True },
        OmniChannelTypes.SmsSkebby => !string.Equals(Text(root, "result"), "ERROR", StringComparison.Ordinal),
        _ => true,
    };

    private static OmniSendResult Failure(OmniSendRequest message, HttpResponseMessage response, JsonElement root)
    {
        var reason = Text(Member(root, "error"), "message") ?? Text(root, "description") ?? Text(root, "message") ?? response.ReasonPhrase;
        var error = $"HTTP {((int)response.StatusCode).ToString(CultureInfo.InvariantCulture)}: {reason}";
        foreach (var secret in message.Account.Credentials.Values.Where(v => v.Length > 3))
        {
            error = error.Replace(secret, "***", StringComparison.Ordinal);
        }

        return new OmniSendResult(Ok: false, Error: error.Length > MaxErrorLength ? error[..MaxErrorLength] : error);
    }

    private static object Template(OmniSendRequest message)
    {
        List<object> components = [];
        if (message.DocumentUrl is { } document)
        {
            var media = new { type = "document", document = new { link = document.AbsoluteUri, filename = message.DocumentFilename } };
            components.Add(new { type = "header", parameters = new[] { media } });
        }

        if (message.TemplateParameters.Count > 0)
        {
            components.Add(new { type = "body", parameters = message.TemplateParameters.Select(v => new { type = "text", text = v }).ToArray() });
        }

        for (var index = 0; index < message.Buttons.Count; index++)
        {
            var button = message.Buttons[index];
            if (string.Equals(button.Type, "quick_reply", StringComparison.Ordinal) && button.Id is { Length: > 0 } id)
            {
                var position = index.ToString(CultureInfo.InvariantCulture);
                components.Add(new { type = "button", sub_type = "quick_reply", index = position, parameters = new[] { new { type = "payload", payload = id } } });
            }
        }

        return new { name = message.TemplateName, language = new { code = message.LanguageCode }, components };
    }

    private static object? Keyboard(IReadOnlyList<OmniButton> buttons)
    {
        List<Dictionary<string, object>[]> rows = [];
        foreach (var button in buttons)
        {
            if (button.Label is not { Length: > 0 } label)
            {
                continue;
            }

            if (button.Url is { Length: > 0 } url)
            {
                rows.Add([Fields(("text", label), ("url", url))]);
            }
            else if (button.Id is { Length: > 0 } id && Encoding.UTF8.GetByteCount(id) <= MaxCallbackDataBytes)
            {
                rows.Add([Fields(("text", label), ("callback_data", id))]);
            }
        }

        return rows.Count == 0 ? null : new { inline_keyboard = rows };
    }

    private static bool CaptionFits(OmniSendRequest message) => message.DocumentUrl is not null && message.Body.Length <= MaxCaptionLength;

    private async Task<OmniSendResult> SendCoreAsync(OmniSendRequest message, CancellationToken cancellationToken)
    {
        // An SMS carries no document: it travels as a link.
        if (message.DocumentUrl is { } link && OmniChannelTypes.IsSms(message.Account.ChannelType))
        {
            message = message with { Body = message.Body + "\n" + link.AbsoluteUri };
        }

        var result = await DeliverAsync(message, () => Build(message), cancellationToken).ConfigureAwait(false);
        if (result.Ok && OmniChannelTypes.IsTelegram(message.Account.ChannelType) && message.DocumentUrl is not null && !CaptionFits(message))
        {
            // The text is out already: a document Telegram refuses does not turn the message into a failure.
            _ = await DeliverAsync(message, () => Document(message, caption: null), cancellationToken).ConfigureAwait(false);
        }

        return result;
    }

    private async Task<OmniSendResult> DeliverAsync(OmniSendRequest message, Func<HttpRequestMessage?> build, CancellationToken cancellationToken)
    {
        using var request = build();
        if (request is null)
        {
            return new OmniSendResult(Ok: false, Error: "missing_credentials");
        }

        try
        {
            using var client = clients.CreateClient(HttpOmniProviderProbe.ClientName);
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var root = Parse(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false));
            var channel = message.Account.ChannelType;
            if (!Accepted(channel, response, root))
            {
                return Failure(message, response, root);
            }

            var id = ExternalId(channel, root);
            return new OmniSendResult(Ok: true, id?.Length > MaxIdLength ? id[..MaxIdLength] : id);
        }
        catch (HttpRequestException)
        {
            return new OmniSendResult(Ok: false, Error: "provider_unreachable");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new OmniSendResult(Ok: false, Error: "provider_timeout");
        }
    }

    private HttpRequestMessage? Build(OmniSendRequest message) => message.Account.ChannelType switch
    {
        OmniChannelTypes.WhatsApp => WhatsApp(message),
        OmniChannelTypes.Telegram => Telegram(message),
        OmniChannelTypes.SmsTwilio => Twilio(message),
        OmniChannelTypes.SmsSkebby => Skebby(message),
        OmniChannelTypes.SmsSwisscom => Swisscom(message),
        _ => null,
    };

    private HttpRequestMessage? WhatsApp(OmniSendRequest message)
    {
        if (Value(message, OmniCredentialKeys.AccessToken) is not { } token || message.Account.WabaPhoneNumberId is not { Length: > 0 } phone)
        {
            return null;
        }

        var to = message.Recipient.TrimStart('+');
        object body = message.TemplateName is null
            ? new { messaging_product = "whatsapp", to, type = "text", text = new { body = message.Body, preview_url = true } }
            : new { messaging_product = "whatsapp", to, type = "template", template = Template(message) };
        var request = Json(new Uri(options.Value.WhatsAppBaseUrl, Uri.EscapeDataString(phone) + "/messages"), body);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private HttpRequestMessage? Telegram(OmniSendRequest message) =>
        CaptionFits(message) ? Document(message, message.Body) : Chat(message);

    private HttpRequestMessage? Chat(OmniSendRequest message) =>
        Value(message, OmniCredentialKeys.BotToken) is { } token
            ? Json(
                new Uri(options.Value.TelegramBaseUrl, "./bot" + token + "/sendMessage"),
                Fields(("chat_id", message.Recipient), ("text", message.Body), ("reply_markup", Keyboard(message.Buttons))))
            : null;

    private HttpRequestMessage? Document(OmniSendRequest message, string? caption)
    {
        var keyboard = caption is null ? null : Keyboard(message.Buttons);
        return Value(message, OmniCredentialKeys.BotToken) is { } token
            ? Json(
                new Uri(options.Value.TelegramBaseUrl, "./bot" + token + "/sendDocument"),
                Fields(("chat_id", message.Recipient), ("document", message.DocumentUrl!.AbsoluteUri), ("caption", caption), ("reply_markup", keyboard)))
            : null;
    }

    private HttpRequestMessage? Twilio(OmniSendRequest message)
    {
        if (Value(message, OmniCredentialKeys.AccountSid) is not { } sid || Value(message, OmniCredentialKeys.AuthToken) is not { } token)
        {
            return null;
        }

        List<KeyValuePair<string, string>> form = [new("To", message.Recipient), new("Body", message.Body)];
        if (message.StatusCallbackUrl is { } callback)
        {
            form.Add(new("StatusCallback", callback.AbsoluteUri));
        }

        if (Value(message, OmniCredentialKeys.MessagingServiceSid) is { } service)
        {
            form.Add(new("MessagingServiceSid", service));
        }
        else if (message.Sender is { } sender)
        {
            form.Add(new("From", sender));
        }

        var url = new Uri(options.Value.TwilioBaseUrl, "2010-04-01/Accounts/" + Uri.EscapeDataString(sid) + "/Messages.json");
        return new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new FormUrlEncodedContent(form),
            Headers = { Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(sid + ":" + token))) },
        };
    }

    private HttpRequestMessage? Skebby(OmniSendRequest message)
    {
        if (Value(message, OmniCredentialKeys.UserKey) is not { } userKey || Value(message, OmniCredentialKeys.AccessToken) is not { } token)
        {
            return null;
        }

        var request = Json(
            new Uri(options.Value.SkebbyBaseUrl, "sms"),
            Fields(("message_type", "GP"), ("message", message.Body), ("recipient", new[] { message.Recipient }), ("sender", message.Sender), ("returnCredits", true)));
        _ = request.Headers.TryAddWithoutValidation("user_key", userKey);
        _ = request.Headers.TryAddWithoutValidation("Access_token", token);
        return request;
    }

    private HttpRequestMessage? Swisscom(OmniSendRequest message)
    {
        if (Value(message, OmniCredentialKeys.ApiKey) is not { } clientId || Value(message, OmniCredentialKeys.ApiSecret) is not { } secret)
        {
            return null;
        }

        var request = Json(
            options.Value.SwisscomUrl,
            Fields(("from", message.Sender), ("to", message.Recipient), ("text", message.Body), ("callback_url", message.StatusCallbackUrl?.AbsoluteUri)));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        _ = request.Headers.TryAddWithoutValidation("client_id", clientId);
        _ = request.Headers.TryAddWithoutValidation("SCS-Version", "2");
        return request;
    }
}
