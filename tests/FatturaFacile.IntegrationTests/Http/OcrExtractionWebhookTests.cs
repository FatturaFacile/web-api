// <copyright file="OcrExtractionWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The inbound e-mail webhook over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OcrExtractionWebhookTests(OcrExtractionFactory factory) : IClassFixture<OcrExtractionFactory>
{
    /// <summary>The attachments of a signed message become jobs, the others are reported and a message is never stored twice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbound_QueuesTheAttachments()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrWebhook");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var address = await owner.InboundAddressAsync();
        var message = "msg-" + Guid.NewGuid().ToString("N");
        var body = OcrTestSupport.EmailBody(
            $"Accounts <{address.ToUpperInvariant()}>, other@x.test",
            message,
            ("one.xml", "application/xml", OcrTestSupport.Base64(OcrTestSupport.InvoiceText("webhook-1"))),
            ("tool.exe", null, OcrTestSupport.Base64("MZ")),
            ("big.xml", "application/xml", OcrTestSupport.Base64(new string('x', 2500))),
            ("zip.xml", "application/zip", OcrTestSupport.Base64("abc")),
            ("broken.xml", null, "***"),
            ("zero.xml", null, "AA=="));

        using var first = await anonymous.PostWebhookAsync(body);
        using var replay = await anonymous.PostWebhookAsync(body);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var reasons = data.GetProperty("skipped").EnumerateArray().ToDictionary(s => s.GetProperty("file_name").GetString()!, s => s.GetProperty("reason").GetString()!);
        var replayed = (await replay.ReadJsonAsync()).GetProperty("data");
        var detail = await owner.ShowAsync(data.GetProperty("job_ids")[0].GetGuid());

        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        Assert.Equal(1, data.GetProperty("accepted").GetInt32());
        Assert.Equal("unsupported_type", reasons["tool.exe"]);
        Assert.Equal("too_large", reasons["big.xml"]);
        Assert.Equal("unsupported_type", reasons["zip.xml"]);
        Assert.Equal("invalid_base64", reasons["broken.xml"]);
        Assert.Equal("unsupported_type", reasons["zero.xml"]);
        Assert.Equal(0, replayed.GetProperty("accepted").GetInt32());
        Assert.Equal("duplicate", replayed.GetProperty("skipped").EnumerateArray().First(s => string.Equals(s.GetProperty("file_name").GetString(), "one.xml", StringComparison.Ordinal)).GetProperty("reason").GetString());
        Assert.Equal("email", detail.GetProperty("job").GetProperty("source_channel").GetString());
        Assert.Equal("ready_for_review", detail.GetProperty("job").GetProperty("status").GetString());
        Assert.Equal("supplier@mail.test", detail.GetProperty("sender_email").GetString());
    }

    /// <summary>Only a call signed with the secret, in time, is accepted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbound_ChecksTheSignature()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrWebhookSignature");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var address = await owner.InboundAddressAsync();
        var seconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        string Body(string id) => OcrTestSupport.EmailBody(address, id, ("a.xml", "application/xml", OcrTestSupport.Base64(OcrTestSupport.InvoiceText("sig-" + id))));

        using var wrongSecret = await anonymous.PostWebhookAsync(Body("m1"), "other-secret");
        using var stale = await anonymous.PostWebhookAsync(Body("m2"), timestamp: (seconds - 3600).ToString(System.Globalization.CultureInfo.InvariantCulture));
        using var badStamp = await anonymous.PostWebhookAsync(Body("m3"), timestamp: "soon");
        using var stamped = await anonymous.PostWebhookAsync(Body("m4"), timestamp: seconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
        using var unsigned = await anonymous.PostAsync(new Uri("/api/v1/webhooks/inbound-email", UriKind.Relative), new StringContent(Body("m5"), Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, wrongSecret.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, stale.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, badStamp.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, stamped.StatusCode);
    }

    /// <summary>The message must name a company and carry attachments.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbound_ValidatesTheMessage()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var attachment = ("a.xml", "application/xml", OcrTestSupport.Base64("x"));

        var bodies = new[]
        {
            OcrTestSupport.EmailBody("nobody@inbox.test", "m1", attachment),
            OcrTestSupport.EmailBody("ocr-unknown@inbox.test", "m2", attachment),
            "{}",
            "[]",
            "not json",
            /*lang=json,strict*/ "{\"to\":\"ocr-a@b.test\",\"message_id\":\"m\",\"attachments\":\"x\"}",
            /*lang=json,strict*/ "{\"to\":\"ocr-a@b.test\",\"message_id\":\"m\",\"attachments\":[]}",
            /*lang=json,strict*/ "{\"to\":\"ocr-a@b.test\",\"message_id\":\"m\",\"attachments\":[{\"filename\":5}]}",
            string.Empty,
        };
        foreach (var body in bodies)
        {
            using var response = await anonymous.PostWebhookAsync(body);
            Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, body);
        }

        using var wrong = await anonymous.PostAsync(new Uri("/api/v1/webhooks/inbound-email", UriKind.Relative), new StringContent(JsonSerializer.Serialize(new { to = "x" }), Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
    }
}
