// <copyright file="DocumentTrustSealTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Sealing the journal book and the payslips in the preservation archive over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustSealTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Seal = DocumentTrustTestSupport.Root + "/preservation-seal";
    private const string Packages = DocumentTrustTestSupport.Root + "/preservation-packages";

    /// <summary>The journal book of a year is hashed, kept in a new package and sealed at once with the retention of its class.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task JournalBook_SealsTheCsvInANewPackage()
    {
        var world = await factory.SeedLedgerWorldAsync("TrustSealBook");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-04-02");
        using var export = await http.GetAtAsync($"{JournalBookRoot}/export?fiscal_year_id={accounts.Year}");
        var bytes = await export.Content.ReadAsByteArrayAsync();

        using var sealedBook = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year });
        var data = (await sealedBook.ReadJsonAsync()).GetProperty("data");
        var package = data.GetProperty("package");
        var item = Assert.Single(data.GetProperty("items").EnumerateArray().ToList());
        var stored = await factory.StoredPackageAsync(package.GetProperty("id").GetGuid());
        var files = await factory.StoredItemsAsync(stored.Id);

        Assert.Equal(HttpStatusCode.OK, sealedBook.StatusCode);
        Assert.True(data.GetProperty("sealed").GetBoolean());
        Assert.Equal("closed", package.GetProperty("status").GetString());
        Assert.Equal("journal_book", package.GetProperty("document_class").GetString());
        Assert.Equal("Journal book FY2026", package.GetProperty("name").GetString());
        Assert.Equal(10, package.GetProperty("retention_years").GetInt32());
        Assert.Equal(64, package.GetProperty("package_hash").GetString()!.Length);
        Assert.Equal(1, package.GetProperty("items_count").GetInt32());
        Assert.Equal("libro-giornale-FY2026.csv", item.GetProperty("file_name").GetString());
        Assert.StartsWith("text/csv", item.GetProperty("mime_type").GetString(), StringComparison.Ordinal);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(bytes)), item.GetProperty("sha256").GetString());
        Assert.Equal(bytes.Length, item.GetProperty("size").GetInt64());
        Assert.Equal("closed", item.GetProperty("package_status").GetString());
        Assert.Empty(data.GetProperty("document_ids").EnumerateArray());
        Assert.Equal(PreservationPackageStatuses.Closed, stored.Status);
        Assert.Equal(Guid.Parse(accounts.Year), files.Single().SourceId);
        Assert.Equal(PreservationSourceTypes.JournalBook, files.Single().SourceType);
        Assert.Equal("FY2026", files.Single().DocumentNumber);
        Assert.True(await factory.VaultFileExistsAsync(world.Tenant, files.Single().StoragePath));
    }

    /// <summary>A package that is given takes the file and stays open; it must be an open package of the class, and a file goes in once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task JournalBook_JoinsAnOpenPackage()
    {
        var world = await factory.SeedLedgerWorldAsync("TrustSealJoin");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");
        var open = await factory.SeedPackageAsync(world.Tenant, "Books", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.JournalBook);
        var wrongClass = await factory.SeedPackageAsync(world.Tenant, "Invoices", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.SalesInvoice);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Done", DocumentTrustTestSupport.Today.AddYears(1), PreservationPackageStatuses.Closed, PreservationDocumentClasses.JournalBook);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.JournalBook);

        using var joined = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, from = "2026-03-01", to = "2026-03-31", package_id = open });
        using var again = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, package_id = open });
        using var mismatch = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, package_id = wrongClass });
        using var finished = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, package_id = closed });
        using var other = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, package_id = foreign });
        using var missing = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, package_id = Guid.NewGuid() });
        var data = (await joined.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredPackageAsync(open);

        Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        Assert.False(data.GetProperty("sealed").GetBoolean());
        Assert.Equal("open", data.GetProperty("package").GetProperty("status").GetString());
        Assert.Equal("open", data.GetProperty("items")[0].GetProperty("package_status").GetString());
        Assert.Equal(1, stored.ItemsCount);
        Assert.True(stored.TotalBytes > 0);
        Assert.Null(stored.PackageHash);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("preservation_item_duplicate", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal("preservation_seal_class_mismatch", (await mismatch.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, finished.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var closedNow = await http.PostAtAsync($"{Packages}/{open}/close");
        Assert.Equal(HttpStatusCode.OK, closedNow.StatusCode);
    }

    /// <summary>A folder also receives the CSV as a document of the document manager.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task JournalBook_FilesTheCsvInAFolder()
    {
        var world = await factory.SeedLedgerWorldAsync("TrustSealFolder");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");
        var folder = await factory.SeedFolderAsync(world.Tenant, "Books");
        var foreignFolder = await factory.SeedFolderAsync(world.Foreign, "Foreign books");

        using var sealedBook = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, folder_id = folder });
        using var elsewhere = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, folder_id = foreignFolder });
        using var unknown = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year, folder_id = Guid.NewGuid() });
        var data = (await sealedBook.ReadJsonAsync()).GetProperty("data");
        var documentId = Assert.Single(data.GetProperty("document_ids").EnumerateArray().ToList()).GetGuid();
        using var document = await http.GetAtAsync($"{DmsTestSupport.Root}/documents/{documentId}");
        var shown = (await document.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, sealedBook.StatusCode);
        Assert.Equal(HttpStatusCode.OK, document.StatusCode);
        Assert.Equal(folder, shown.GetProperty("folder_id").GetGuid());
        Assert.Equal("libro-giornale-FY2026", shown.GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, elsewhere.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).GetProperty("errors").TryGetProperty("folder_id", out _));
    }

    /// <summary>The journal book needs a fiscal year of the company, a period in order and the modules document trust and ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task JournalBook_AppliesTheRules()
    {
        var world = await factory.SeedLedgerWorldAsync("TrustSealBookRules");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        var bad = new object[]
        {
            new { },
            new { fiscal_year_id = Guid.Empty },
            new { fiscal_year_id = "nope" },
            new { fiscal_year_id = accounts.Year, from = "2026-05-01", to = "2026-04-01" },
            new { fiscal_year_id = accounts.Year, from = "01/05/2026" },
            new { fiscal_year_id = accounts.Year, folder_id = Guid.Empty },
            new { fiscal_year_id = accounts.Year, package_id = Guid.Empty },
            new { fiscal_year_id = accounts.Year, package_id = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await http.PostAsJsonAsync($"{Seal}/journal-book", body);
            statuses.Add(response.StatusCode);
        }

        using var unknown = await http.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = Guid.NewGuid() });
        using var readOnly = await reader.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year });
        using var noLedger = await denied.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Seal}/journal-book", new { fiscal_year_id = accounts.Year });

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noLedger.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The payslips of a month are rendered, hashed and kept one by one in a new package that is sealed at once; other months and other companies are left out.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Payslips_SealTheMonth()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSealPayslips");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Bianchi");
        var luca = await factory.SeedEmployeeAsync(world.Tenant, "Luca", "Verdi");
        var other = await factory.SeedEmployeeAsync(world.Foreign, "Eva", "Rossi");
        var first = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 3), "approved", 5000m, ("1000", 5000m));
        var second = await factory.SeedPayslipAsync(world.Tenant, luca, (2026, 3), "approved", 4000m, ("1000", 4000m));
        _ = await factory.SeedPayslipAsync(world.Tenant, anna, (2026, 4), "approved", 5000m, ("1000", 5000m));
        _ = await factory.SeedPayslipAsync(world.Foreign, other, (2026, 3), "approved", 3000m, ("1000", 3000m));
        var folder = await factory.SeedFolderAsync(world.Tenant, "Payroll");

        using var sealedMonth = await owner.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 3, folder_id = folder });
        var data = (await sealedMonth.ReadJsonAsync()).GetProperty("data");
        var package = data.GetProperty("package");
        var items = data.GetProperty("items").EnumerateArray().ToList();
        var stored = await factory.StoredItemsAsync(package.GetProperty("id").GetGuid());

        Assert.Equal(HttpStatusCode.OK, sealedMonth.StatusCode);
        Assert.True(data.GetProperty("sealed").GetBoolean());
        Assert.Equal("payslip", package.GetProperty("document_class").GetString());
        Assert.Equal("Payslips 2026-03", package.GetProperty("name").GetString());
        Assert.Equal("2026-03-01", package.GetProperty("period_from").GetString());
        Assert.Equal("2026-03-31", package.GetProperty("period_to").GetString());
        Assert.Equal("closed", package.GetProperty("status").GetString());
        Assert.Equal("2036-03-31", package.GetProperty("retention_until").GetString());
        Assert.Equal(2, items.Count);
        Assert.Equal(2, data.GetProperty("document_ids").GetArrayLength());
        Assert.All(items, item => Assert.StartsWith("application/pdf", item.GetProperty("mime_type").GetString(), StringComparison.Ordinal));
        Assert.Equal(new[] { first, second }.Order(), stored.Select(i => i.SourceId).Order());
        Assert.All(stored, item => Assert.Equal(PreservationSourceTypes.Payslip, item.SourceType));
        Assert.All(stored, item => Assert.Equal("2026-03", item.DocumentNumber));
        Assert.Equal(new DateOnly(2026, 3, 31), stored[0].DocumentDate);
    }

    /// <summary>A month without payslips, a bad month and a missing role are refused, and a given payslip package takes the files and stays open.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Payslips_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSealPayslipRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var employee = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Bianchi");
        var payslip = await factory.SeedPayslipAsync(world.Tenant, employee, (2026, 5), "approved", 5000m, ("1000", 5000m));
        var open = await factory.SeedPackageAsync(world.Tenant, "Payroll", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Payslip);
        var bad = new object[]
        {
            new { },
            new { year = 2026 },
            new { month = 3 },
            new { year = 1999, month = 3 },
            new { year = 2101, month = 3 },
            new { year = 2026, month = 0 },
            new { year = 2026, month = 13 },
            new { year = "x", month = 3 },
            new { year = 2026, month = 3, folder_id = Guid.Empty },
            new { year = 2026, month = 3, package_id = Guid.Empty },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync($"{Seal}/payslips", body);
            statuses.Add(response.StatusCode);
        }

        using var empty = await owner.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 6 });
        using var joined = await owner.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5, package_id = open });
        using var again = await owner.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5, package_id = open });
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        using var noPayroll = await accountant.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5 });
        using var readOnly = await reader.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5 });
        using var denied = await member.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5 });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Seal}/payslips", new { year = 2026, month = 5 });
        var stored = await factory.StoredPackageAsync(open);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal("preservation_seal_nothing", (await empty.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        Assert.False((await joined.ReadJsonAsync()).GetProperty("data").GetProperty("sealed").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(1, stored.ItemsCount);
        Assert.Equal(PreservationPackageStatuses.Open, stored.Status);
        Assert.Equal(payslip, (await factory.StoredItemsAsync(open)).Single().SourceId);
        Assert.Equal(HttpStatusCode.Forbidden, noPayroll.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
