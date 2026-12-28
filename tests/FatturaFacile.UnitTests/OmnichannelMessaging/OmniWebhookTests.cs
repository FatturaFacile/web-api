// <copyright file="OmniWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Domain.OmnichannelMessaging;

namespace FatturaFacile.UnitTests.OmnichannelMessaging;

/// <summary>Parsing and verification of provider callbacks.</summary>
public sealed class OmniWebhookTests
{
    private const string Secret = "unit-webhook-secret";

    private static readonly DateTime Now = new(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>Meta receipts, texts and buttons become events.</summary>
    [Fact]
    public void WhatsApp_IsParsed()
    {
        var events = Parse(OmniChannelTypes.WhatsApp, string.Concat(
            """{"entry":[{"changes":[{"value":{"statuses":[""",
            """{"id":"w1","status":"failed","timestamp":"1700000000","errors":[{"code":131,"title":"Gone"}]},{"id":"w2","status":"unknown"}],"messages":[""",
            """{"from":"41790000000","id":"m1","type":"text","text":{"body":"Hi"}},""",
            """{"from":"41790000000","id":"m2","type":"interactive","context":{"id":"w1"},"interactive":{"button_reply":{"id":"CONFIRM_ORDER","title":"Ok"}}},""",
            """{"from":"41790000000","id":"m3","type":"button","button":{"payload":"P","text":"T"}},""",
            """{"from":"41790000000","id":"m4","type":"image"},{"type":"text"}]}}]}]}"""));

        Assert.Equal(5, events.Count);
        Assert.Equal((OmniInboundKinds.Status, "131 Gone"), (events[0].Kind, events[0].FailureReason));
        Assert.Equal(("+41790000000", "Hi"), (events[1].From, events[1].Text));
        Assert.Equal((OmniInboundKinds.Button, "CONFIRM_ORDER", "w1"), (events[2].Kind, events[2].ButtonId, events[2].ReferencedExternalId));
        Assert.Equal("P", events[3].ButtonId);
        Assert.Equal("[image]", events[4].Text);
    }

    /// <summary>Telegram identifiers are unique per chat.</summary>
    [Fact]
    public void Telegram_IsParsed()
    {
        var text = Assert.Single(Parse(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"message":{"message_id":7,"chat":{"id":555},"date":1700000000,"text":"Hi"}}"""));
        var file = Assert.Single(Parse(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"message":{"message_id":8,"chat":{"id":555},"document":{"mime_type":"application/pdf"}}}"""));
        var tap = Assert.Single(Parse(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"callback_query":{"id":"c1","data":"PAY","message":{"message_id":3,"chat":{"id":555}}}}"""));

        Assert.Equal(("555:7", "555"), (text.ExternalId, text.From));
        Assert.Equal("[application/pdf]", file.Text);
        Assert.Equal(("cb:c1", "PAY", "3"), (tap.ExternalId, tap.ButtonId, tap.ReferencedExternalId));
        Assert.Empty(Parse(OmniChannelTypes.Telegram, /*lang=json,strict*/ """{"edited_message":{}}"""));
        Assert.Empty(Parse(OmniChannelTypes.Telegram, "not json"));
    }

    /// <summary>The SMS gateways report receipts and texts in their own shapes.</summary>
    [Fact]
    public void Sms_IsParsed()
    {
        var failed = Assert.Single(Parse(OmniChannelTypes.SmsTwilio, "MessageSid=SM1&MessageStatus=undelivered&ErrorCode=30003"));
        var inbound = Assert.Single(Parse(OmniChannelTypes.SmsTwilio, "MessageSid=SM2&SmsStatus=received&From=%2B41790000000&Body=STOP+now"));
        var receipt = Assert.Single(Parse(OmniChannelTypes.SmsSkebby, /*lang=json,strict*/ """{"order_id":"o1","status":"DELIVRD"}"""));
        var text = Assert.Single(Parse(OmniChannelTypes.SmsSwisscom, /*lang=json,strict*/ """{"from":"+41790000000","text":"STOP"}"""));

        Assert.Equal((OmniDeliveryStatuses.Failed, "Twilio 30003"), (failed.Status, failed.FailureReason));
        Assert.Equal(("+41790000000", "STOP now"), (inbound.From, inbound.Text));
        Assert.Equal((OmniDeliveryStatuses.Delivered, "o1"), (receipt.Status, receipt.ExternalId));
        Assert.Equal((OmniInboundKinds.Message, "STOP"), (text.Kind, text.Text));
        Assert.Empty(Parse(OmniChannelTypes.SmsSwisscom, /*lang=json,strict*/ """{"type":"dlr","id":"x","status":"odd"}"""));
    }

    /// <summary>Each provider proves itself its own way, and nothing passes without a secret.</summary>
    [Fact]
    public void Signatures_AreVerified()
    {
        const string Body = /*lang=json,strict*/ "{\"a\":1}";
        var seconds = new DateTimeOffset(Now).ToUnixTimeSeconds();
        var stale = seconds - 3600;

        Assert.True(Valid(OmniChannelTypes.WhatsApp, Body, ("X-Hub-Signature-256", "sha256=" + Hmac(Body))));
        Assert.False(Valid(OmniChannelTypes.WhatsApp, Body, ("X-Hub-Signature-256", "sha256=" + Hmac(Body + " "))));
        Assert.True(Valid(OmniChannelTypes.Telegram, Body, ("X-Telegram-Bot-Api-Secret-Token", Secret)));
        Assert.False(Valid(OmniChannelTypes.Telegram, Body, ("X-Telegram-Bot-Api-Secret-Token", "other")));
        Assert.True(Valid(OmniChannelTypes.SmsSkebby, Body, ("X-Webhook-Token", Secret)));
        Assert.True(Valid(OmniChannelTypes.SmsSkebby, Body, ("X-Signature", Hmac(Body))));
        Assert.True(Valid(OmniChannelTypes.SmsSkebby, Body, ("X-Signature", Hmac(Text(seconds) + "." + Body)), ("X-Timestamp", Text(seconds))));
        Assert.False(Valid(OmniChannelTypes.SmsSkebby, Body, ("X-Signature", Hmac(Text(stale) + "." + Body)), ("X-Timestamp", Text(stale))));
        Assert.False(Valid(OmniChannelTypes.SmsSkebby, Body));
        Assert.False(OmniWebhookSignature.IsValid(OmniChannelTypes.Telegram, secret: null, Call(Body), Now));
    }

    private static string Text(long value) => value.ToString(CultureInfo.InvariantCulture);

    private static IReadOnlyList<OmniInboundEvent> Parse(string channel, string body) => OmniWebhookParser.Parse(channel, Encoding.UTF8.GetBytes(body));

    private static string Hmac(string data) => Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(data)));

    private static OmniWebhookCall Call(string body, params (string Name, string Value)[] headers) => new(
        Encoding.UTF8.GetBytes(body),
        headers.ToDictionary(h => h.Name, h => h.Value, StringComparer.OrdinalIgnoreCase),
        "https://erp.test/hook",
        new Uri("https://erp.test"));

    private static bool Valid(string channel, string body, params (string Name, string Value)[] headers) =>
        OmniWebhookSignature.IsValid(channel, Secret, Call(body, headers), Now);
}
