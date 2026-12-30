// <copyright file="PrintDesignerLogosTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PrintDesignerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The logos of the letterhead profiles (an addition to the Laravel contract): upload, list, download, delete and printing.</summary>
/// <param name="factory">The API host.</param>
public sealed class PrintDesignerLogosTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Logos = Letterheads + "/logos";

    private const string Jpeg = "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAMCAgMCAgMDAwMEAwMEBQgFBQQEBQoHBwYIDAoMDAsKCwsNDhIQDQ4RDgsLEBYQERMUFRUVDA8XGBYUGBIUFRT/2wBDAQMEBAUEBQkFBQkUDQsNFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBT/wAARCAAQABADASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD8qq/qor+Vev6qKAP/2Q==";

    private const string Gif = "R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7";

    private const string Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><rect width=\"10\" height=\"10\" fill=\"#102030\"/></svg>";

    private const string LogoLayout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"logo\",\"type\":\"image\",\"x\":10,\"y\":10,\"width\":40,\"height\":20,\"binding\":\"{{Brand.Logo}}\"}]}";

    [Fact]
    public async Task Logo_IsUploadedListedDownloadedAndDeleted()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogo");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var png = Png();

        using var created = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(png, "company.PNG"));
        var logo = (await created.ReadJsonAsync()).GetProperty("data");
        var name = logo.GetProperty("name").GetString()!;
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Matches("^[0-9a-f]{32}\\.png$", name);
        Assert.Equal("logos/" + name, logo.GetProperty("path").GetString());
        Assert.Equal("image/png", logo.GetProperty("content_type").GetString());
        Assert.Equal(png.Length, logo.GetProperty("size_bytes").GetInt64());
        Assert.False(logo.GetProperty("in_use").GetBoolean());

        using var list = await client.GetAtAsync(Logos);
        var rows = (await list.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(name, rows[0].GetProperty("name").GetString());

        using var download = await client.GetAtAsync($"{Logos}/{name}");
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("image/png", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal(png, await download.Content.ReadAsByteArrayAsync());
        Assert.Equal("nosniff", Assert.Single(download.Headers.GetValues("X-Content-Type-Options")));
        Assert.Contains("default-src 'none'", Assert.Single(download.Headers.GetValues("Content-Security-Policy")), StringComparison.Ordinal);

        using var deleted = await client.DeleteAtAsync($"{Logos}/{name}");
        using var gone = await client.GetAtAsync($"{Logos}/{name}");
        using var again = await client.DeleteAtAsync($"{Logos}/{name}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("logo_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Logo_AlsoAcceptsGifSvgAndJpeg()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogoTypes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var gif = Convert.FromBase64String(Gif);

        using var gifResponse = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(gif, "logo.gif"));
        using var svgResponse = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Encoding.UTF8.GetBytes(Svg), "logo.svg"));
        using var jpegResponse = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Convert.FromBase64String(Jpeg), "logo.jpeg"));

        var svg = (await svgResponse.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, gifResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, svgResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, jpegResponse.StatusCode);
        Assert.EndsWith(".gif", (await gifResponse.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString(), StringComparison.Ordinal);
        Assert.EndsWith(".jpg", (await jpegResponse.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString(), StringComparison.Ordinal);
        Assert.Equal("image/svg+xml", svg.GetProperty("content_type").GetString());
        using var shown = await client.GetAtAsync($"{Logos}/{svg.GetProperty("name").GetString()}");
        Assert.Equal("image/svg+xml", shown.Content.Headers.ContentType?.MediaType);
        Assert.Contains("default-src 'none'", Assert.Single(shown.Headers.GetValues("Content-Security-Policy")), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Logo_RefusesWhatIsNotAPicture()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogoBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        // A form without a single part is not a readable multipart body, so another field stands in for the missing file
        using var none = await client.PostAsync(new Uri(Logos, UriKind.Relative), new MultipartFormDataContent { { new StringContent("x"), "note" } });
        using var garbage = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload("not a picture"u8.ToArray(), "logo.png"));
        using var extension = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Png(), "logo.exe"));
        using var oversized = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(new byte[(2048 * 1024) + 1], "logo.png"));
        using var entity = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Encoding.UTF8.GetBytes("<!DOCTYPE svg [<!ENTITY a \"b\">]><svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1 1\"/>"), "logo.svg"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, garbage.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, extension.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, oversized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, entity.StatusCode);
        using var list = await client.GetAtAsync(Logos);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Logo_UsedByAProfileCannotBeDeleted_UntilTheProfileIsGone()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogoUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Png(), "logo.png"));
        var logo = (await created.ReadJsonAsync()).GetProperty("data");
        var name = logo.GetProperty("name").GetString()!;
        var profile = await client.CreateAsync(Letterheads, new { brand_name = "With logo", logo_asset_path = logo.GetProperty("path").GetString() });

        using var listed = await client.GetAtAsync(Logos);
        using var refused = await client.DeleteAtAsync($"{Logos}/{name}");
        Assert.True((await listed.ReadJsonAsync()).GetProperty("data")[0].GetProperty("in_use").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("logo_in_use", (await refused.ReadJsonAsync()).GetProperty("code").GetString());

        using var profileDeleted = await client.DeleteAtAsync($"{Letterheads}/{profile.Id()}");
        using var deleted = await client.DeleteAtAsync($"{Logos}/{name}");
        Assert.Equal(HttpStatusCode.OK, profileDeleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Logo_RespectsTheModuleAndTheCompany()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogoAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var other = await factory.SeedPrintWorldAsync("PrintLogoOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var created = await owner.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Png(), "logo.png"));
        var name = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString()!;

        using var readerList = await reader.GetAtAsync(Logos);
        using var readerShow = await reader.GetAtAsync($"{Logos}/{name}");
        using var readerUpload = await reader.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Png(), "logo.png"));
        using var readerDelete = await reader.DeleteAtAsync($"{Logos}/{name}");
        using var deniedList = await denied.GetAtAsync(Logos);
        using var strangerShow = await stranger.GetAtAsync($"{Logos}/{name}");
        using var strangerDelete = await stranger.DeleteAtAsync($"{Logos}/{name}");
        using var strangerList = await stranger.GetAtAsync(Logos);

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpload.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDelete.StatusCode);
        Assert.Equal(0, (await strangerList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Logo_IsPrintedInThePdfAndTheZplOfAPreview()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLogoPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsync(new Uri(Logos, UriKind.Relative), Upload(Encoding.UTF8.GetBytes(Svg), "logo.svg"));
        var path = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("path").GetString();
        _ = await client.CreateAsync(Letterheads, new { brand_name = "Printed", logo_asset_path = path });
        var template = (await client.CreateAsync(Root, TemplateBody("Logo template", "invoice", LogoLayout))).Id();

        using var pdf = await client.PostAsJsonAsync($"{Root}/{template}/preview", new { });
        using var zpl = await client.PostAsJsonAsync($"{Root}/{template}/preview", new { format = "zpl" });

        var pdfBytes = Convert.FromBase64String((await pdf.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString()!);
        var label = (await zpl.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString()!;
        Assert.Contains("/Subtype /Image", Encoding.Latin1.GetString(pdfBytes), StringComparison.Ordinal);
        Assert.Contains("^FO80,80^GFA,", label, StringComparison.Ordinal);
    }

    private static MultipartFormDataContent Upload(byte[] content, string fileName)
    {
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return new MultipartFormDataContent { { file, "file", fileName } };
    }

    private static byte[] Png()
    {
        // A 2 x 2 RGB picture: the header, one deflated image chunk and the end chunk (the decoder does not check the CRC).
        using var scanLines = new MemoryStream();
        foreach (var row in (byte[][])[[0, 255, 0, 0, 0, 255, 0], [0, 0, 0, 255, 255, 255, 0]])
        {
            scanLines.Write(row);
        }

        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Fastest, leaveOpen: true))
        {
            zlib.Write(scanLines.ToArray());
        }

        using var file = new MemoryStream();
        file.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        Chunk(file, "IHDR", [0, 0, 0, 2, 0, 0, 0, 2, 8, 2, 0, 0, 0]);
        Chunk(file, "IDAT", compressed.ToArray());
        Chunk(file, "IEND", []);
        return file.ToArray();
    }

    private static void Chunk(Stream file, string type, byte[] body)
    {
        file.Write([(byte)(body.Length >> 24), (byte)(body.Length >> 16), (byte)(body.Length >> 8), (byte)body.Length]);
        file.Write(Encoding.ASCII.GetBytes(type));
        file.Write(body);
        file.Write([0, 0, 0, 0]);
    }
}
