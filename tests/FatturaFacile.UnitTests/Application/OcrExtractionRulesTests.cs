// <copyright file="OcrExtractionRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Domain.OcrExtraction;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of the document extraction: pages, JSON, addresses, signatures and the in-process engine.</summary>
public sealed class OcrExtractionRulesTests
{
    private static readonly IReadOnlyDictionary<string, string> Fields = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["invoice_number"] = "FA-1",
        ["document_date"] = "2026-03-01",
        ["total_amount"] = "122.00",
        ["currency"] = "CHF",
        ["net_amount"] = "100.00",
        ["vat_amount"] = "22.00",
        ["vat_number"] = "CHE-123.456.789",
        ["iban"] = "CH9300762011623852957",
    };

    /// <summary>A JPEG picture is read for its size and embedded as it is.</summary>
    [Fact]
    public void Bundler_EmbedsJpegAndPngPictures()
    {
        var jpeg = new DmsUpload("a.jpg", Jpeg(width: 32, height: 16, components: 3));
        var png = new DmsUpload("b.png", Png(width: 10, height: 20, depth: 8, colorType: 0, interlace: 0, withData: true));

        Assert.True(OcrPageBundler.TryDescribe(jpeg, out var first));
        Assert.True(OcrPageBundler.TryDescribe(png, out var second));
        var pdf = Encoding.ASCII.GetString(OcrPageBundler.ToPdf([first!, second!]));

        Assert.Equal((32, 16, 3, true), (first!.Width, first.Height, first.Components, first.IsJpeg));
        Assert.Equal((10, 20, 1, false), (second!.Width, second.Height, second.Components, second.IsJpeg));
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.Contains("/Count 2", pdf, StringComparison.Ordinal);
        Assert.Contains("/DCTDecode", pdf, StringComparison.Ordinal);
        Assert.Contains("/FlateDecode", pdf, StringComparison.Ordinal);
        Assert.Contains("/DeviceGray", pdf, StringComparison.Ordinal);
        Assert.Contains("/DeviceRGB", pdf, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", pdf, StringComparison.Ordinal);
    }

    /// <summary>Pictures that cannot be embedded without decoding are refused.</summary>
    [Fact]
    public void Bundler_RefusesPicturesItCannotEmbed()
    {
        byte[][] refused =
        [
            [1, 2, 3],
            Jpeg(width: 4, height: 4, components: 4),
            Jpeg(width: 0, height: 4, components: 3),
            [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00],
            [0xFF, 0xD8, 0xFF, 0xAA, 0x00, 0x04, 0x00, 0x00, 0xFF, 0xFF, 0xFF, 0xD0, 0xFF, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00],
            Png(width: 4, height: 4, depth: 16, colorType: 2, interlace: 0, withData: true),
            Png(width: 4, height: 4, depth: 8, colorType: 6, interlace: 0, withData: true),
            Png(width: 4, height: 4, depth: 8, colorType: 2, interlace: 1, withData: true),
            Png(width: 4, height: 4, depth: 8, colorType: 2, interlace: 0, withData: false),
            Png(width: 0, height: 4, depth: 8, colorType: 2, interlace: 0, withData: true),
            [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0xFF, 0xFF, 0xFF, 0xFF, 0x49, 0x48, 0x44, 0x52, 0, 0, 0, 0],
        ];

        Assert.All(refused, bytes => Assert.False(OcrPageBundler.TryDescribe(new DmsUpload("x", bytes), out _)));
        Assert.True(OcrPageBundler.TryDescribe(new DmsUpload("x", Jpeg(width: 4, height: 4, components: 1)), out var gray));
        Assert.Equal(1, gray!.Components);
        Assert.Throws<ArgumentNullException>(() => OcrPageBundler.TryDescribe(null!, out _));
        Assert.Throws<ArgumentNullException>(() => OcrPageBundler.ToPdf(null!));
    }

    /// <summary>The extracted document has the shape of a review and the confidence counts the key fields.</summary>
    [Fact]
    public void Json_BuildsTheExtractedDocument()
    {
        var result = new OcrProviderResult("native", new string('x', 2500), Fields, 80m, 1, 0, null);

        var json = System.Text.Json.Nodes.JsonNode.Parse(OcrJson.BuildExtracted(result))!;

        Assert.Equal("FA-1", json["header"]!["number"]!.GetValue<string>());
        Assert.Equal("CHF", json["header"]!["currency"]!.GetValue<string>());
        Assert.Null(json["header"]!["due_date"]);
        Assert.Equal(122.00m, json["totals"]!["gross"]!.GetValue<decimal>());
        Assert.Equal("CHE-123.456.789", json["vendor"]!["vat_number"]!.GetValue<string>());
        Assert.Empty(json["lines"]!.AsArray());
        Assert.Equal(2000, json["text_excerpt"]!.GetValue<string>().Length);
        Assert.Equal(80m, OcrJson.Confidence(result));
        Assert.Equal(40m, OcrJson.Confidence(result with { Fields = new Dictionary<string, string> { ["invoice_number"] = "1", ["currency"] = "CHF" } }));
        Assert.Equal(0m, OcrJson.Confidence(result with { Fields = new Dictionary<string, string> { ["invoice_number"] = " " } }));
        Assert.Equal(100m, OcrJson.Confidence(result with { Confidence = 400m }));
        Assert.Equal("CHE-123.456.789", OcrJson.VendorVatNumber(result));
        Assert.Null(OcrJson.VendorVatNumber(result with { Fields = new Dictionary<string, string>() }));
        var plain = System.Text.Json.Nodes.JsonNode.Parse(OcrJson.BuildExtracted(OcrProviderResult.Failed("x", "y") with { Fields = new Dictionary<string, string> { ["net_amount"] = "abc" } }))!;
        Assert.Null(plain["totals"]!["net"]);
        Assert.Equal(string.Empty, plain["text_excerpt"]!.GetValue<string>());
    }

    /// <summary>A reviewed document is written with every field and read back.</summary>
    [Fact]
    public void Json_WritesTheReviewedDocument()
    {
        var id = Guid.NewGuid();
        var document = new OcrReviewedDocument(
            "supplier_invoice",
            id,
            new OcrReviewedHeader("N1", new DateOnly(2026, 3, 1), null, "chf", "RF1"),
            new OcrReviewedTotals(1m, 2m, null),
            [new OcrReviewedLine("Item", 1m, 2m, 3m, 8.1m, id, null, null, null, null, 4)],
            [id],
            null,
            "reason",
            null,
            null,
            null);

        var json = System.Text.Json.Nodes.JsonNode.Parse(OcrJson.WriteReviewed(document))!;

        Assert.Equal("CHF", json["header"]!["currency"]!.GetValue<string>());
        Assert.Equal("2026-03-01", json["header"]!["issue_date"]!.GetValue<string>());
        Assert.Null(json["header"]!["due_date"]);
        Assert.Equal(4, json["lines"]![0]!["source_line_index"]!.GetValue<int>());
        Assert.Equal(id.ToString("D"), json["purchase_order_ids"]![0]!.GetValue<string>());
        Assert.Null(json["goods_receipt_ids"]);
        var minimal = System.Text.Json.Nodes.JsonNode.Parse(OcrJson.WriteReviewed(new OcrReviewedDocument(null, null, null, null, null, null, null, null, null, null, null)))!;
        Assert.Empty(minimal["lines"]!.AsArray());
        Assert.IsType<System.Text.Json.Nodes.JsonObject>(OcrJson.Parse(null));
        Assert.IsType<System.Text.Json.Nodes.JsonObject>(OcrJson.Parse(" "));
        Assert.IsType<System.Text.Json.Nodes.JsonObject>(OcrJson.Parse("{}"));
        Assert.Null(OcrJson.ParseOptional(null));
        Assert.NotNull(OcrJson.ParseOptional("{}"));
    }

    /// <summary>The inbound address is found in a list of recipients.</summary>
    [Fact]
    public void InboundAddress_ReadsTheTokens()
    {
        Assert.Equal("ocr-abc@inbox.test", OcrInboundAddress.Build("abc", "inbox.test").Replace("ocr-ocr-", "ocr-", StringComparison.Ordinal));
        Assert.Equal(["abc", "def"], OcrInboundAddress.Tokens("Team <OCR-ABC@inbox.test>, ocr-def@x.test; other@x.test; ocr-@x.test"));
        Assert.Empty(OcrInboundAddress.Tokens("nobody@x.test"));
        Assert.Throws<ArgumentNullException>(() => OcrInboundAddress.Tokens(null!));
    }

    /// <summary>The settings of the engines survive their JSON column.</summary>
    [Fact]
    public void SettingsStore_RoundTrips()
    {
        var written = OcrProviderSettingsStore.Write(new Dictionary<string, OcrStoredProviderSettings>
        {
            ["tesseract"] = new("https://ocr.test", "m", "secret", "ita+deu"),
            ["aws_textract"] = new(null, null, null, null),
        });

        var read = OcrProviderSettingsStore.Read(written);

        Assert.Equal("secret", read["tesseract"].ProtectedApiKey);
        Assert.Null(read["aws_textract"].Endpoint);
        Assert.Empty(OcrProviderSettingsStore.Read(null));
        Assert.Empty(OcrProviderSettingsStore.Read("[]"));
        Assert.Empty(OcrProviderSettingsStore.Read(/*lang=json,strict*/ "{\"x\":1}"));
        Assert.Throws<ArgumentNullException>(() => OcrProviderSettingsStore.Write(null!));
    }

    /// <summary>The signature of the mail gateway is checked in constant time, with or without a timestamp.</summary>
    [Fact]
    public void Verifier_ChecksTheSignature()
    {
        var now = new DateTime(2026, 5, 1, 12, 0, 0, DateTimeKind.Utc);
        var seconds = new DateTimeOffset(now).ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(now);
        var verifier = new OcrInboundSignatureVerifier(Options.Create(new OcrExtractionOptions { InboundWebhookSecret = "s3cret" }), clock.Object);
        var body = /*lang=json,strict*/ "{\"a\":1}"u8.ToArray();
        var plain = Hex("s3cret", body);
        var stamped = Hex("s3cret", [.. Encoding.UTF8.GetBytes(seconds + "."), .. body]);

        Assert.True(verifier.IsGenuine(body, plain, null));
        Assert.True(verifier.IsGenuine(body, "sha256=" + plain.ToUpperInvariant(), " "));
        Assert.True(verifier.IsGenuine(body, stamped, seconds));
        Assert.False(verifier.IsGenuine(body, stamped, "abc"));
        Assert.False(verifier.IsGenuine(body, stamped, (long.Parse(seconds, System.Globalization.CultureInfo.InvariantCulture) - 1000).ToString(System.Globalization.CultureInfo.InvariantCulture)));
        Assert.False(verifier.IsGenuine(body, plain, seconds));
        Assert.False(verifier.IsGenuine(body, null, null));
        Assert.False(verifier.IsGenuine(body, "  ", null));
        Assert.False(verifier.IsGenuine("{}"u8, plain, null));
        var open = new OcrInboundSignatureVerifier(Options.Create(new OcrExtractionOptions()), clock.Object);
        Assert.False(open.IsGenuine(body, plain, null));
    }

    /// <summary>The in-process engine reads the text and the fields, and reports why it could not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task NativeProvider_ReadsAndFails()
    {
        var engine = new Mock<IDmsOcrEngine>();
        var driver = new Mock<IDmsExtractionDriver>();
        _ = driver.Setup(d => d.ProposeAsync("text", It.IsAny<CancellationToken>())).ReturnsAsync(new DmsExtractionProposal("rules", Fields));
        var provider = new NativeOcrProvider(engine.Object, driver.Object);
        var request = new OcrProviderRequest(new byte[] { 1 }, "text/plain", "a.txt", new OcrProviderSettings(null, null, null, null));
        _ = engine.SetupSequence(e => e.ReadAsync(It.IsAny<ReadOnlyMemory<byte>>(), "text/plain", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DmsOcrResult("plain", 2, 90m, "text", null))
            .ReturnsAsync(new DmsOcrResult("plain", 0, 0m, null, "unsupported"))
            .ReturnsAsync(new DmsOcrResult("plain", 1, 50m, "  ", null));

        var read = await provider.ExtractAsync(request, CancellationToken.None);
        var unsupported = await provider.ExtractAsync(request, CancellationToken.None);
        var empty = await provider.ExtractAsync(request, CancellationToken.None);

        Assert.Equal(OcrProviders.Native, provider.Name);
        Assert.Equal((2, 90m, 0), (read.PageCount, read.Confidence, read.TokensUsed));
        Assert.Equal("FA-1", read.Fields["invoice_number"]);
        Assert.Equal("unsupported", unsupported.FailureReason);
        Assert.Equal(NativeOcrProvider.NoTextReason, empty.FailureReason);
        await Assert.ThrowsAsync<ArgumentNullException>(() => provider.ExtractAsync(null!, CancellationToken.None));
    }

    /// <summary>The VAT number is compared without its punctuation.</summary>
    [Fact]
    public void VendorMatcher_NormalizesTheVatNumber()
    {
        Assert.Equal("CHE123456789", OcrVendorMatcher.Normalize("che-123.456.789"));
        Assert.Throws<ArgumentNullException>(() => OcrVendorMatcher.Normalize(null!));
    }

    /// <summary>The provider exception keeps its reason.</summary>
    [Fact]
    public void ProviderException_KeepsTheReason()
    {
        Assert.Equal("provider_error", new OcrProviderException().Message);
        Assert.Equal("down", new OcrProviderException("down").Message);
        Assert.IsType<InvalidOperationException>(new OcrProviderException("down", new InvalidOperationException()).InnerException);
    }

    /// <summary>The status lists agree with each other.</summary>
    [Fact]
    public void Statuses_AreConsistent()
    {
        Assert.All(OcrJobStatuses.Inbox, status => Assert.Contains(status, OcrJobStatuses.All));
        Assert.All(OcrJobStatuses.Reviewable, status => Assert.Contains(status, OcrJobStatuses.Inbox));
        Assert.DoesNotContain(OcrJobStatuses.Confirmed, OcrJobStatuses.Inbox);
        Assert.Contains(OcrProviders.Native, OcrProviders.All);
        Assert.Contains(OcrDocumentCategories.Other, OcrDocumentCategories.All);
        Assert.True(OcrJobStatuses.IsFinal(OcrJobStatuses.Confirmed));
        Assert.True(OcrJobStatuses.IsFinal(OcrJobStatuses.Rejected));
        Assert.False(OcrJobStatuses.IsFinal(OcrJobStatuses.Failed));
    }

    private static string Hex(string secret, byte[] data) => Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), data));

    private static byte[] Jpeg(int width, int height, int components) =>
    [
        0xFF, 0xD8,
        0xFF, 0xE0, 0x00, 0x04, 0x00, 0x00,
        0xFF, 0xC0, 0x00, 0x11, 0x08, (byte)(height >> 8), (byte)height, (byte)(width >> 8), (byte)width, (byte)components,
        0x01, 0x22, 0x00, 0x02, 0x11, 0x01, 0x03, 0x11, 0x01,
        0xFF, 0xD9,
    ];

    private static byte[] Png(int width, int height, int depth, int colorType, int interlace, bool withData)
    {
        var bytes = new List<byte> { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        var header = new List<byte>();
        header.AddRange(Be(width));
        header.AddRange(Be(height));
        header.AddRange([(byte)depth, (byte)colorType, 0, 0, (byte)interlace]);
        Chunk(bytes, "IHDR", [.. header]);
        if (withData)
        {
            Chunk(bytes, "IDAT", [1, 2, 3, 4]);
            Chunk(bytes, "IDAT", [5, 6]);
        }

        Chunk(bytes, "IEND", []);
        return [.. bytes];
    }

    private static byte[] Be(int value) => [(byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value];

    private static void Chunk(List<byte> bytes, string type, byte[] body)
    {
        bytes.AddRange(Be(body.Length));
        bytes.AddRange(Encoding.ASCII.GetBytes(type));
        bytes.AddRange(body);
        bytes.AddRange([0, 0, 0, 0]);
    }
}
