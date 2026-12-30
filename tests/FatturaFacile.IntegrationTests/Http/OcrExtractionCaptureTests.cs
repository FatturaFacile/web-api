// <copyright file="OcrExtractionCaptureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The capture of documents with the camera of a device over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OcrExtractionCaptureTests(OcrExtractionFactory factory) : IClassFixture<OcrExtractionFactory>
{
    private const string Route = OcrTestSupport.Inbox + "/capture";

    /// <summary>A picture is filed and queued; the same client reference returns the same job.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_FilesThePictureOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrCapture");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var files = new[] { ("file", "receipt.jpg", OcrTestSupport.Jpeg(1)) };
        var fields = new[] { ("client_reference", "dev-1"), ("device", "Pixel"), ("captured_at", "2026-03-01T10:00:00Z"), ("document_category", "expense_receipt") };

        using var first = await owner.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm(files, fields));
        using var again = await owner.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm([("file", "other.jpg", OcrTestSupport.Jpeg(2))], fields));
        var job = (await first.ReadJsonAsync()).GetProperty("data");
        var detail = await owner.ShowAsync(job.GetProperty("id").GetGuid());

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("capture", job.GetProperty("source_channel").GetString());
        Assert.Equal("expense_receipt", job.GetProperty("document_category").GetString());
        Assert.Equal("failed", job.GetProperty("status").GetString());
        Assert.Equal(job.GetProperty("id").GetGuid(), (await again.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal("dev-1", detail.GetProperty("client_reference").GetString());
        Assert.Equal("Pixel", detail.GetProperty("device").GetString());
        Assert.Equal(JsonValueKind.String, detail.GetProperty("captured_at").ValueKind);
        Assert.Equal("receipt.jpg", detail.GetProperty("file_name").GetString());
    }

    /// <summary>The pictures of several pages become one PDF file.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_JoinsThePages()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrPages");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var pages = new[] { ("pages[]", "1.jpg", OcrTestSupport.Jpeg(3)), ("pages[]", "2.jpg", OcrTestSupport.Jpeg(4)) };

        using var response = await owner.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm(pages));
        var detail = await owner.ShowAsync((await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", detail.GetProperty("mime_type").GetString());
        Assert.StartsWith("capture-", detail.GetProperty("file_name").GetString(), StringComparison.Ordinal);
    }

    /// <summary>A capture needs a picture of the right type and refuses a picture that is already filed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Capture_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("OcrCaptureRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        // Every member captures pictures unless the membership says otherwise
        var excluded = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"ocr-excluded-{Guid.NewGuid():N}@api.test", activeTenantId: world.Tenant);
            _ = await TestData.AddMembershipAsync(ctx, world.Tenant, user.Id, TenantRoles.Member, "deny:ocr_capture");
            return user.Email!;
        });
        using var member = await factory.CreateBearerClientAsync(excluded);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var picture = new[] { ("file", "a.jpg", OcrTestSupport.Jpeg(5)) };
        using var ok = await owner.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm(picture));

        var bad = new[]
        {
            OcrTestSupport.CaptureForm([]),
            OcrTestSupport.CaptureForm([("file", "a.txt", "text"u8.ToArray())]),
            OcrTestSupport.CaptureForm([("pages", "a.png", [0x89, 0x50, 0x4E, 0x47, 0x00])]),
            OcrTestSupport.CaptureForm([("pages[0]", "a.gif", "GIF8"u8.ToArray())]),
            OcrTestSupport.CaptureForm([("file", "b.jpg", OcrTestSupport.Jpeg(6))], ("document_category", "nope")),
            OcrTestSupport.CaptureForm([("file", "c.jpg", OcrTestSupport.Jpeg(7))], ("device", new string('d', 121))),
            OcrTestSupport.CaptureForm([("file", "d.jpg", OcrTestSupport.Jpeg(8))], ("captured_at", "not a date")),
        };
        foreach (var form in bad)
        {
            using var response = await owner.PostAsync(new Uri(Route, UriKind.Relative), form);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        using var duplicate = await owner.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm(picture, ("client_reference", "other")));
        using var readOnly = await reader.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm([("file", "e.jpg", OcrTestSupport.Jpeg(9))]));
        using var denied = await member.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm([("file", "f.jpg", OcrTestSupport.Jpeg(10))]));
        using var unauthorized = await anonymous.PostAsync(new Uri(Route, UriKind.Relative), OcrTestSupport.CaptureForm([("file", "g.jpg", OcrTestSupport.Jpeg(11))]));

        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
