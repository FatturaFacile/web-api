// <copyright file="LedgerAccountsExportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountsExportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string ExportRoot = AccountsRoot + "/export";

    [Fact]
    public async Task Export_DefaultsToAnExcelWorkbook()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpXlsx");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await http.CreateAccountAsync("1000");
        _ = await http.CreateMappingAsync(MappingBody(account.Id()));

        using var response = await http.GetAtAsync(ExportRoot);
        var bytes = await response.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("no-store", response.Headers.CacheControl?.ToString(), StringComparison.Ordinal);
        Assert.EndsWith(".xlsx", response.Content.Headers.ContentDisposition?.FileName?.Trim('"'), StringComparison.Ordinal);
        await using var archive = new ZipArchive(new MemoryStream(bytes));
        Assert.NotNull(archive.GetEntry("xl/worksheets/sheet1.xml"));
        Assert.NotNull(archive.GetEntry("xl/worksheets/sheet2.xml"));
    }

    [Fact]
    public async Task Export_AnUnknownFormatFallsBackToExcel()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpFallback");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(ExportRoot + "?format=pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Export_WritesCsvWithABomAndTheHeader()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpCsv");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("1000");
        _ = await http.CreateAccountAsync("=2000", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_active"] = false });

        using var all = await http.GetAtAsync(ExportRoot + "?format=csv");
        using var inactive = await http.GetAtAsync(ExportRoot + "?format=csv&active=false");
        var bytes = await all.Content.ReadAsByteArrayAsync();
        var inactiveText = await inactive.Content.ReadAsStringAsync();

        Assert.Equal("text/csv", all.Content.Headers.ContentType?.MediaType);
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        var text = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        Assert.StartsWith("\"account_code\";\"account_name\"", text, StringComparison.Ordinal);
        Assert.Contains("\"1000\"", text, StringComparison.Ordinal);
        Assert.Contains("\"'=2000\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"1000\";", inactiveText, StringComparison.Ordinal);
        Assert.Contains("'=2000", inactiveText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_WritesTheAuditXmlWithTheTemplateFilter()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpXml");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await http.CreateAccountAsync("1000", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["template_code"] = "ch_kmu_pme" });
        _ = await http.CreateAccountAsync("2000");
        _ = await http.CreateMappingAsync(MappingBody(account.Id()));

        using var response = await http.GetAtAsync(ExportRoot + "?format=xml&template_code=ch_kmu_pme");
        var root = XDocument.Parse(await response.Content.ReadAsStringAsync()).Root!;

        Assert.Equal("application/xml", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("ChartOfAccountsAuditExport", root.Name.LocalName);
        Assert.Equal(world.Tenant.ToString(), root.Element("Metadata")!.Element("TenantId")!.Value);
        Assert.Equal("ch_kmu_pme", root.Element("Metadata")!.Element("TemplateFilter")!.Value);
        Assert.Equal("1000", Assert.Single(root.Element("Accounts")!.Elements("Account")).Element("Code")!.Value);
        Assert.Single(root.Element("Mappings")!.Elements("Mapping"));
    }

    [Fact]
    public async Task Export_DoesNotIncludeTheAccountsOfAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpIsolation");
        var other = await factory.SeedLedgerWorldAsync("ExpIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await otherHttp.CreateAccountAsync("9999");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateAccountAsync("1000");

        using var response = await http.GetAtAsync(ExportRoot + "?format=csv");
        var text = await response.Content.ReadAsStringAsync();

        Assert.Contains("\"1000\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("9999", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Export_IsOpenToTheReadOnlyAccountantButNotWithoutAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("ExpAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousExport = await anonymous.GetAtAsync(ExportRoot);
        using var deniedExport = await denied.GetAtAsync(ExportRoot);
        using var readerExport = await reader.GetAtAsync(ExportRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedExport.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerExport.StatusCode);
    }
}
