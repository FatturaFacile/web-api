// <copyright file="DocumentTrustPreservationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The preservation records, the access log and the search of the preserved documents over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustPreservationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation";

    /// <summary>A document is hashed and recorded once per content; a new version gets a new record.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preserve_RecordsTheHashOfTheCurrentFile()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPreserve");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Contract", "trust-preserve-1");
        var expected = Convert.ToHexStringLower(SHA256.HashData(DmsDocumentTestSupport.Pdf("trust-preserve-1")));

        using var first = await owner.PostAsJsonAsync(Route, new { document_id = id });
        using var again = await owner.PostAsJsonAsync(Route, new { document_id = id, document_type = "dms_document" });
        using var version = await owner.PostAsync(new Uri($"{DmsTestSupport.Root}/documents/{id}/versions", UriKind.Relative), DmsDocumentTestSupport.Form("v2.pdf", DmsDocumentTestSupport.Pdf("trust-preserve-2")));
        using var next = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var record = (await first.ReadJsonAsync()).GetProperty("data");
        var list = (await (await owner.GetAtAsync($"{Route}?document_id={id}")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(expected, record.GetProperty("content_sha256").GetString());
        Assert.Equal("dms_document", record.GetProperty("document_type").GetString());
        Assert.Equal(id, record.GetProperty("document_id").GetGuid());
        Assert.Equal("internal", record.GetProperty("provider").GetString());
        Assert.Equal("preserved", record.GetProperty("status").GetString());
        Assert.Equal("v1", record.GetProperty("reference").GetString());
        Assert.Equal(JsonValueKind.String, record.GetProperty("created_at").ValueKind);
        Assert.Equal(record.GetProperty("id").GetGuid(), (await again.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.Created, version.StatusCode);
        Assert.NotEqual(expected, (await next.ReadJsonAsync()).GetProperty("data").GetProperty("content_sha256").GetString());
        Assert.Equal(2, list.Count);
        Assert.Equal("v2", list[0].GetProperty("reference").GetString());
    }

    /// <summary>A document needs an id, a known type, a visible document with a file and a role that writes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preserve_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPreserveRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var empty = await factory.SeedDocumentAsync(world.Tenant, "Without a file");
        var foreign = await factory.SeedDocumentAsync(world.Foreign, "Foreign");
        var id = await owner.UploadedAsync("Visible", "trust-preserve-rules");

        var bad = new object[]
        {
            new { },
            new { document_id = Guid.Empty },
            new { document_id = "not-a-uuid" },
            new { document_id = id, document_type = "invoice" },
            new { document_id = id, document_type = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Route, body);
            statuses.Add(response.StatusCode);
        }

        using var noFile = await owner.PostAsJsonAsync(Route, new { document_id = empty });
        using var missing = await owner.PostAsJsonAsync(Route, new { document_id = Guid.NewGuid() });
        using var other = await owner.PostAsJsonAsync(Route, new { document_id = foreign });
        using var readOnly = await reader.PostAsJsonAsync(Route, new { document_id = id });
        using var denied = await member.PostAsJsonAsync(Route, new { document_id = id });
        using var unauthorized = await anonymous.PostAsJsonAsync(Route, new { document_id = id });

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The records of a document need its id and are private to the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_NeedTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustRecords");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = await owner.UploadedAsync("Recorded", "trust-records");
        using var preserved = await owner.PostAsJsonAsync(Route, new { document_id = id });

        using var none = await reader.GetAtAsync(Route);
        using var invalid = await reader.GetAtAsync($"{Route}?document_id=nope");
        using var empty = await reader.GetAtAsync($"{Route}?document_id={Guid.Empty}");
        var listed = (await (await reader.GetAtAsync($"{Route}?document_id={id}&per_page=1")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var other = (await (await reader.GetAtAsync($"{Route}?document_id={Guid.NewGuid()}")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var denied = await member.GetAtAsync($"{Route}?document_id={id}");

        Assert.Equal(HttpStatusCode.OK, preserved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Single(listed);
        Assert.Empty(other);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>The search narrows the preserved documents, shows the state of the package and is written in the access log.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Items_AreSearchedAndLogged()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustItems");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Invoices 2020", DocumentTrustTestSupport.Today.AddYears(5));
        var open = await factory.SeedPackageAsync(world.Tenant, "Payslips", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Payslip);
        var foreignPackage = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        var first = await factory.SeedItemAsync(world.Tenant, closed, 1, "inv-1.xml", i =>
        {
            i.DocumentNumber = "FT-001";
            i.CounterpartName = "Acme Spa";
            i.CounterpartVatNumber = "IT01234567890";
            i.OwnVatNumber = "IT99999999999";
            i.DocumentDate = new DateOnly(2020, 3, 1);
            i.Sha256 = new string('a', 64);
        });
        _ = await factory.SeedItemAsync(world.Tenant, closed, 2, "inv-2.xml", i =>
        {
            i.DocumentNumber = "FT-002";
            i.CounterpartName = "Globex";
            i.DocumentDate = new DateOnly(2020, 6, 1);
        });
        _ = await factory.SeedItemAsync(world.Tenant, open, 1, "slip.pdf", i =>
        {
            i.DocumentClass = PreservationDocumentClasses.Payslip;
            i.DocumentDate = new DateOnly(2021, 1, 1);
        });
        _ = await factory.SeedItemAsync(world.Foreign, foreignPackage, 1, "foreign.xml");
        const string route = DocumentTrustTestSupport.Root + "/preservation-items";

        var all = (await (await reader.GetAtAsync(route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var byClass = await NamesAsync(reader, $"{route}?document_class=payslip");
        var byPackage = await NamesAsync(reader, $"{route}?package_id={closed}");
        var byNumber = await NamesAsync(reader, $"{route}?number=ft-002");
        var byCounterpart = await NamesAsync(reader, $"{route}?counterpart=ACME");
        var byOwnVat = await NamesAsync(reader, $"{route}?vat_number=99999");
        var byCounterpartVat = await NamesAsync(reader, $"{route}?vat_number=0123456");
        var byDates = await NamesAsync(reader, $"{route}?date_from=2020-05-01&date_to=2020-12-31");
        var byHash = await NamesAsync(reader, $"{route}?sha256={new string('A', 64)}");
        var paged = await (await reader.GetAtAsync($"{route}?per_page=2&page=2")).ReadJsonAsync();
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);
        var filtered = logs.Single(l => PackageOf(l) == closed);

        Assert.Equal(3, all.Count);
        Assert.Equal(["slip.pdf"], byClass);
        Assert.Equal(["inv-1.xml", "inv-2.xml"], byPackage.Order(StringComparer.Ordinal));
        Assert.Equal(["inv-2.xml"], byNumber);
        Assert.Equal(["inv-1.xml"], byCounterpart);
        Assert.Equal(["inv-1.xml"], byOwnVat);
        Assert.Equal(["inv-1.xml"], byCounterpartVat);
        Assert.Equal(["inv-2.xml"], byDates);
        Assert.Equal(["inv-1.xml"], byHash);
        Assert.Single(paged.GetProperty("data").EnumerateArray());
        Assert.Equal(3, paged.GetProperty("meta").GetProperty("total").GetInt32());
        var item = all.Single(i => i.GetProperty("id").GetGuid() == first);
        Assert.Equal("closed", item.GetProperty("package_status").GetString());
        Assert.Equal("open", all.Single(i => string.Equals(i.GetProperty("file_name").GetString(), "slip.pdf", StringComparison.Ordinal)).GetProperty("package_status").GetString());
        Assert.Equal("FT-001", item.GetProperty("document_number").GetString());
        Assert.Equal("2020-03-01", item.GetProperty("document_date").GetString());
        Assert.Equal(101, item.GetProperty("size").GetInt64());
        Assert.Equal("invoice", item.GetProperty("source_type").GetString());
        Assert.All(logs, l => Assert.Equal("search", l.Action));
        Assert.Equal(10, logs.Count);
        Assert.All(logs, l => Assert.NotNull(l.UserId));
        Assert.Contains("\"total\":2", filtered.DetailsJson, StringComparison.Ordinal);
    }

    /// <summary>The search checks its filters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Items_CheckTheFilters()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustItemsRules");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        const string route = DocumentTrustTestSupport.Root + "/preservation-items";
        var bad = new[]
        {
            "document_class=letters",
            "package_id=nope",
            $"package_id={Guid.Empty}",
            "number=" + new string('n', 101),
            "counterpart=" + new string('c', 256),
            "vat_number=" + new string('v', 41),
            "date_from=01/02/2020",
            "date_from=2020-02-02&date_to=2020-02-01",
            "sha256=abc",
            "per_page=101",
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var query in bad)
        {
            using var response = await reader.GetAtAsync($"{route}?{query}");
            statuses.Add(response.StatusCode);
        }

        using var denied = await member.GetAtAsync(route);
        using var values = await reader.GetAtAsync($"{route}?grid_values=document_class");

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    /// <summary>The access log lists the lines newest first and narrows them by package and action.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccessLogs_AreListedAndFiltered()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustAccessLog");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Logged", DocumentTrustTestSupport.Today.AddYears(1));
        const string items = DocumentTrustTestSupport.Root + "/preservation-items";
        const string route = DocumentTrustTestSupport.Root + "/preservation-access-logs";
        using var one = await reader.GetAtAsync($"{items}?package_id={package}&number=A1");
        using var two = await reader.GetAtAsync(items);

        var all = (await (await reader.GetAtAsync(route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var forPackage = (await (await reader.GetAtAsync($"{route}?package_id={package}")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var none = (await (await reader.GetAtAsync($"{route}?action=export")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var paged = (await (await reader.GetAtAsync($"{route}?per_page=1")).ReadJsonAsync()).GetProperty("meta");
        using var longAction = await reader.GetAtAsync($"{route}?action={new string('a', 31)}");
        using var badPackage = await reader.GetAtAsync($"{route}?package_id=nope");
        using var emptyPackage = await reader.GetAtAsync($"{route}?package_id={Guid.Empty}");
        using var bigPage = await reader.GetAtAsync($"{route}?per_page=201");
        using var denied = await member.GetAtAsync(route);

        Assert.Equal(2, all.Count);
        Assert.Single(forPackage);
        Assert.Equal(package, forPackage[0].GetProperty("package_id").GetGuid());
        Assert.Equal("search", forPackage[0].GetProperty("action").GetString());
        Assert.Equal("A1", forPackage[0].GetProperty("details").GetProperty("number").GetString());
        Assert.Equal(JsonValueKind.String, forPackage[0].GetProperty("created_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, all[0].GetProperty("package_id").ValueKind);
        Assert.Empty(none);
        Assert.Equal(2, paged.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, one.StatusCode);
        Assert.Equal(HttpStatusCode.OK, two.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longAction.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPackage.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyPackage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bigPage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    private static Guid? PackageOf(PreservationAccessLog log) => log.PackageId;

    private static async Task<string[]> NamesAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).Strings("file_name");
    }
}
