// <copyright file="OmniWebhookParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Turns the verified body of a provider callback into events. Unknown or malformed content gives no events.</summary>
public static class OmniWebhookParser
{
    private const int TextLength = 4096;

    /// <summary>Parses a callback.</summary>
    /// <param name="channelType">The channel type of the account.</param>
    /// <param name="body">The body.</param>
    /// <returns>The events.</returns>
    public static IReadOnlyList<OmniInboundEvent> Parse(string channelType, ReadOnlySpan<byte> body)
    {
        ArgumentNullException.ThrowIfNull(channelType);
        if (string.Equals(channelType, OmniChannelTypes.SmsTwilio, StringComparison.Ordinal))
        {
            return Twilio(OmniForm.Parse(Encoding.UTF8.GetString(body)));
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(body.ToArray());
        }
        catch (JsonException)
        {
            return [];
        }

        using (document)
        {
            var root = document.RootElement;
            return channelType switch
            {
                OmniChannelTypes.WhatsApp => WhatsApp(root),
                OmniChannelTypes.Telegram => Telegram(root),
                _ => Sms(root),
            };
        }
    }

    private static JsonElement? Member(JsonElement? element, string name) =>
        element is { ValueKind: JsonValueKind.Object } parent && parent.TryGetProperty(name, out var value) ? value : null;

    private static IEnumerable<JsonElement> Items(JsonElement? element) =>
        element is { ValueKind: JsonValueKind.Array } list ? [.. list.EnumerateArray()] : [];

    private static string? Text(JsonElement? element, string name) =>
        Member(element, name) is { ValueKind: JsonValueKind.String or JsonValueKind.Number } value && value.ToString() is { Length: > 0 } text ? text : null;

    private static string? Cut(string? text) => text is { Length: > TextLength } ? text[..TextLength] : text;

    private static DateTime? Time(string? seconds) =>
        long.TryParse(seconds, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value is > 0 and < 253_402_300_799
            ? DateTimeOffset.FromUnixTimeSeconds(value).UtcDateTime
            : null;

    private static List<OmniInboundEvent> WhatsApp(JsonElement root)
    {
        List<OmniInboundEvent> events = [];
        foreach (var value in Items(Member(root, "entry")).SelectMany(e => Items(Member(e, "changes"))).Select(c => Member(c, "value")))
        {
            events.AddRange(Items(Member(value, "statuses")).Select(WhatsAppStatus).OfType<OmniInboundEvent>());
            events.AddRange(Items(Member(value, "messages")).Select(WhatsAppMessage).OfType<OmniInboundEvent>());
        }

        return events;
    }

    private static OmniInboundEvent? WhatsAppStatus(JsonElement status)
    {
        var mapped = Text(status, "status") switch
        {
            "sent" => OmniDeliveryStatuses.Sent,
            "delivered" => OmniDeliveryStatuses.Delivered,
            "read" => OmniDeliveryStatuses.Read,
            "failed" => OmniDeliveryStatuses.Failed,
            _ => null,
        };
        if (mapped is null || Text(status, "id") is not { } id)
        {
            return null;
        }

        var error = Items(Member(status, "errors")).Cast<JsonElement?>().FirstOrDefault();
        var reason = $"{Text(error, "code")} {Text(error, "title") ?? Text(error, "message")}".Trim();
        return new OmniInboundEvent(OmniInboundKinds.Status)
        {
            ExternalId = id,
            Status = mapped,
            FailureReason = string.Equals(mapped, OmniDeliveryStatuses.Failed, StringComparison.Ordinal) && reason.Length > 0 ? reason : null,
            At = Time(Text(status, "timestamp")),
        };
    }

    private static OmniInboundEvent? WhatsAppMessage(JsonElement message)
    {
        if (Text(message, "from") is not { } from)
        {
            return null;
        }

        var type = Text(message, "type") ?? "text";
        var reply = new OmniInboundEvent(OmniInboundKinds.Message)
        {
            From = "+" + from.TrimStart('+'),
            ExternalId = Text(message, "id"),
            ReferencedExternalId = Text(Member(message, "context"), "id"),
            At = Time(Text(message, "timestamp")),
        };
        if (string.Equals(type, "button", StringComparison.Ordinal))
        {
            var button = Member(message, "button");
            return reply with { Kind = OmniInboundKinds.Button, Text = Cut(Text(button, "text")), ButtonId = Text(button, "payload") };
        }

        if (string.Equals(type, "interactive", StringComparison.Ordinal))
        {
            var interactive = Member(message, "interactive");
            var choice = Member(interactive, "button_reply") ?? Member(interactive, "list_reply");
            return reply with { Kind = OmniInboundKinds.Button, Text = Cut(Text(choice, "title")), ButtonId = Text(choice, "id") };
        }

        return reply with { Text = string.Equals(type, "text", StringComparison.Ordinal) ? Cut(Text(Member(message, "text"), "body")) : "[" + type + "]" };
    }

    private static IReadOnlyList<OmniInboundEvent> Telegram(JsonElement root)
    {
        if (Member(root, "callback_query") is { } callback && Text(callback, "data") is { } data)
        {
            var source = Member(callback, "message");
            var chatId = Text(Member(source, "chat"), "id") ?? Text(Member(callback, "from"), "id");
            return
            [
                new OmniInboundEvent(OmniInboundKinds.Button)
                {
                    ExternalId = Text(callback, "id") is { } id ? "cb:" + id : null,
                    From = chatId,
                    Text = Cut(data),
                    ButtonId = data,
                    ReferencedExternalId = Text(source, "message_id"),
                },
            ];
        }

        var message = Member(root, "message");
        if (Text(Member(message, "chat"), "id") is not { } chat)
        {
            return [];
        }

        // Telegram numbers messages per chat.
        var external = Text(message, "message_id") is { } number ? chat + ":" + number : null;
        var text = Cut(Text(message, "text") ?? Text(message, "caption") ?? Attachment(message));
        return [new OmniInboundEvent(OmniInboundKinds.Message) { ExternalId = external, From = chat, Text = text, At = Time(Text(message, "date")) }];
    }

    private static string Attachment(JsonElement? message) => "[" + (Text(Member(message, "document"), "mime_type") ?? "attachment") + "]";

    private static IReadOnlyList<OmniInboundEvent> Twilio(IReadOnlyDictionary<string, string> form)
    {
        var sid = form.GetValueOrDefault("MessageSid") ?? form.GetValueOrDefault("SmsSid");
        var state = form.GetValueOrDefault("MessageStatus") ?? form.GetValueOrDefault("SmsStatus");
        if (state is { Length: > 0 } && !string.Equals(state, "received", StringComparison.OrdinalIgnoreCase))
        {
            var reason = $"Twilio {form.GetValueOrDefault("ErrorCode")} {form.GetValueOrDefault("ErrorMessage")}".Trim();
            return Receipt(sid, SmsStatus(state), reason);
        }

        return form.TryGetValue("From", out var from) && form.TryGetValue("Body", out var text)
            ? [new OmniInboundEvent(OmniInboundKinds.Message) { ExternalId = sid, From = from, Text = Cut(text) }]
            : [];
    }

    private static IReadOnlyList<OmniInboundEvent> Sms(JsonElement root)
    {
        // Swisscom and Skebby: {"type": "dlr", "id", "status", "reason"} and {"type": "mo", "id", "from", "text"}.
        var id = Text(root, "id") ?? Text(root, "order_id") ?? Text(root, "message_id");
        var reported = Text(root, "status");
        var type = Text(root, "type") ?? (reported is null ? "mo" : "dlr");
        if (string.Equals(type, "dlr", StringComparison.OrdinalIgnoreCase))
        {
            return Receipt(id, SmsStatus(reported), Text(root, "reason") ?? reported);
        }

        var from = Text(root, "from") ?? Text(root, "sender");
        var text = Text(root, "text") ?? Text(root, "message");
        return from is null || text is null ? [] : [new OmniInboundEvent(OmniInboundKinds.Message) { ExternalId = id, From = from, Text = Cut(text) }];
    }

    private static IReadOnlyList<OmniInboundEvent> Receipt(string? id, string? status, string? reason)
    {
        if (status is null || id is null)
        {
            return [];
        }

        var failed = string.Equals(status, OmniDeliveryStatuses.Failed, StringComparison.Ordinal);
        return [new OmniInboundEvent(OmniInboundKinds.Status) { ExternalId = id, Status = status, FailureReason = failed ? reason : null }];
    }

    private static string? SmsStatus(string? state) => state?.ToUpperInvariant() switch
    {
        "SENT" or "ACCEPTED" => OmniDeliveryStatuses.Sent,
        "DELIVERED" or "DELIVRD" => OmniDeliveryStatuses.Delivered,
        "READ" => OmniDeliveryStatuses.Read,
        "FAILED" or "UNDELIVERED" or "REJECTED" or "EXPIRED" => OmniDeliveryStatuses.Failed,
        _ => null,
    };
}
