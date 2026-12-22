// <copyright file="IntrastatExportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The files of the INTRASTAT declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatExportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Exports = IntrastatTestSupport.Root + "/exports";
    private const string Declarations = IntrastatTestSupport.Declarations;

    /// <summary>The declarations that are listed are downloaded in one file, drafts become validated and the name of the file is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_DownloadsTheDeclarationsInOneFile()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatExport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var april = await client.CreateReadyDeclarationAsync(b => b["period"] = 4);
        var march = await client.CreateReadyDeclarationAsync(b => (b["period"], b["flow"]) = (3, "purchases"));
        var submitted = await client.CreateReadyDeclarationAsync(b => b["period"] = 5);
        _ = await client.PostJsonAsync($"{Declarations}/{submitted}/validate", new { });
        _ = await client.PostJsonAsync($"{Declarations}/{submitted}/submit", new { protocol_number = "PROT-1" });

        using var response = await client.PostJsonAsync(Exports, new
        {
            declaration_ids = new[] { april, march, submitted },
            channel = "entratel",
            customs_section_code = "123456",
            sender_code = "XY9",
            transmission_date = "2026-05-01",
        });
        using var shown = await client.GetAtAsync($"{Declarations}/{april}");
        using var shownSubmitted = await client.GetAtAsync($"{Declarations}/{submitted}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("XY9_20260501_01.txt", FileNameOf(response));
        var text = await response.Content.ReadAsStringAsync();
        var records = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("HDR;entratel;123456;XY9;;;20260501;01;3", records[0]);
        Assert.Equal(new[] { "DEC", "LIN", "DEC", "LIN", "DEC", "LIN" }, records.Skip(1).Select(r => r[..3]).ToArray());
        Assert.StartsWith("DEC;INTRA-2;2026;M;3;", records[1], StringComparison.Ordinal);
        Assert.StartsWith("DEC;INTRA-1;2026;M;4;", records[3], StringComparison.Ordinal);
        Assert.StartsWith("LIN;1;1;DE;123456789;1000;;1;1;84713000;", records[2], StringComparison.Ordinal);
        var declaration = await shown.IntrastatDataAsync();
        Assert.Equal("validated", declaration.GetProperty("status").GetString());
        Assert.Equal("XY9_20260501_01.txt", declaration.GetProperty("last_export_file_name").GetString());
        var locked = await shownSubmitted.IntrastatDataAsync();
        Assert.Equal("submitted", locked.GetProperty("status").GetString());
        Assert.Equal("XY9_20260501_01.txt", locked.GetProperty("last_export_file_name").GetString());
    }

    /// <summary>The file for a customs office carries the user code and the site.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_BuildsTheFileForACustomsOffice()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatExportCustoms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();

        using var response = await client.PostJsonAsync(Exports, new
        {
            declaration_ids = new[] { id },
            channel = "customs",
            user_code = "u1u1",
            site_progressive = 12,
            customs_section_code = "9",
            sequence = "ab",
            transmission_date = "2026-05-01",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("U1U1012_20260501_AB.txt", FileNameOf(response));
        Assert.StartsWith("HDR;customs;9;;u1u1;012;20260501;ab;1", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    /// <summary>A declaration with issues, or that is not of the company, stops the export and nothing changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_RefusesIncompleteAndForeignDeclarations()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatExportRefused");
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ready = await client.CreateReadyDeclarationAsync();
        var incomplete = await client.CreateDeclarationAsync(b => b["period"] = 5);
        var deleted = await client.CreateDeclarationAsync(b => b["period"] = 6);
        using var removed = await client.DeleteAtAsync($"{Declarations}/{deleted}");

        using var response = await client.PostJsonAsync(Exports, new
        {
            declaration_ids = new[] { ready, incomplete, foreign.ToString(), deleted, Guid.NewGuid().ToString() },
            channel = "entratel",
            customs_section_code = "1",
        });
        using var shown = await client.GetAtAsync($"{Declarations}/{ready}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.True(body.HasError("declaration_ids.1.obligated_vat_number"));
        Assert.True(body.HasError("declaration_ids.1.lines"));
        Assert.True(body.HasError("declaration_ids.2"));
        Assert.True(body.HasError("declaration_ids.3"));
        Assert.True(body.HasError("declaration_ids.4"));
        Assert.False(body.HasError("declaration_ids.0"));
        Assert.Equal("draft", (await shown.IntrastatDataAsync()).GetProperty("status").GetString());
    }

    /// <summary>The body of an export is checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatExportBody");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();
        var many = Enumerable.Range(0, 1001).Select(_ => Guid.NewGuid().ToString()).ToArray();

        using var empty = await client.PostJsonAsync(Exports, new { });
        using var noIds = await client.PostJsonAsync(Exports, new { declaration_ids = Array.Empty<string>(), channel = "entratel", customs_section_code = "1" });
        using var tooMany = await client.PostJsonAsync(Exports, new { declaration_ids = many, channel = "entratel", customs_section_code = "1" });
        using var badIds = await client.PostJsonAsync(Exports, new { declaration_ids = new[] { id, id, "not-a-uuid" }, channel = "entratel", customs_section_code = "1" });
        using var notAList = await client.PostJsonAsync(Exports, new { declaration_ids = "x", channel = "entratel", customs_section_code = "1" });
        using var customs = await client.PostJsonAsync(Exports, new { declaration_ids = new[] { id }, channel = "customs", customs_section_code = "1" });
        using var wrongChannel = await client.PostJsonAsync(Exports, new { declaration_ids = new[] { id }, channel = "fax", customs_section_code = "1" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("declaration_ids"));
        Assert.True(emptyBody.HasError("channel"));
        Assert.True(emptyBody.HasError("customs_section_code"));
        Assert.True((await noIds.ReadJsonAsync()).HasError("declaration_ids"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("declaration_ids"));
        var badBody = await badIds.ReadJsonAsync();
        Assert.True(badBody.HasError("declaration_ids.1"));
        Assert.True(badBody.HasError("declaration_ids.2"));
        Assert.False(badBody.HasError("declaration_ids.0"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAList.StatusCode);
        var customsBody = await customs.ReadJsonAsync();
        Assert.True(customsBody.HasError("user_code"));
        Assert.True(customsBody.HasError("site_progressive"));
        Assert.True((await wrongChannel.ReadJsonAsync()).HasError("channel"));
    }

    /// <summary>Exports need a session, the module and write access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_IsProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatExportAccess");
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { declaration_ids = new[] { Guid.NewGuid().ToString() }, channel = "entratel", customs_section_code = "1" };

        using var unauthenticated = await anonymous.PostJsonAsync(Exports, body);
        using var forbidden = await denied.PostJsonAsync(Exports, body);
        using var readOnly = await reader.PostJsonAsync(Exports, body);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    private static string? FileNameOf(HttpResponseMessage response)
    {
        var disposition = response.Content.Headers.ContentDisposition;
        return (disposition?.FileNameStar ?? disposition?.FileName)?.Trim('"');
    }
}
