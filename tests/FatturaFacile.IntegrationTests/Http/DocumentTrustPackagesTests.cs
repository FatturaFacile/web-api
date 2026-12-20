// <copyright file="DocumentTrustPackagesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Opening, listing, reading and deleting the preservation packages over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustPackagesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation-packages";

    /// <summary>A package starts open and empty and is private to its company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_OpensAnEmptyPackage()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPackageStore");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await owner.PostAsJsonAsync(Route, new { document_class = "dms_document", name = "  Contracts 2024 ", period_from = "2024-01-01", period_to = "2024-12-31" });
        using var minimal = await owner.PostAsJsonAsync(Route, new { document_class = "payslip", name = "Payslips" });
        var package = (await created.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredPackageAsync(package.GetProperty("id").GetGuid());

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        Assert.Equal("Contracts 2024", package.GetProperty("name").GetString());
        Assert.Equal("dms_document", package.GetProperty("document_class").GetString());
        Assert.Equal("open", package.GetProperty("status").GetString());
        Assert.Equal("2024-01-01", package.GetProperty("period_from").GetString());
        Assert.Equal("2024-12-31", package.GetProperty("period_to").GetString());
        Assert.Equal(0, package.GetProperty("items_count").GetInt32());
        Assert.Equal(0, package.GetProperty("total_bytes").GetInt64());
        Assert.Equal(JsonValueKind.Null, package.GetProperty("package_hash").ValueKind);
        Assert.Equal(JsonValueKind.Null, package.GetProperty("closedNamesat").ValueKind);
        Assert.Equal(JsonValueKind.Null, package.GetProperty("last_verification").ValueKind);
        Assert.Equal(JsonValueKind.String, package.GetProperty("created_at").ValueKind);
        Assert.False(package.GetProperty("on_legal_hold").GetBoolean());
        Assert.Equal(world.Tenant, stored.TenantId);
    }

    /// <summary>A package needs a known class, a name of at most 200 characters and a period that does not end before it starts.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPackageRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var bad = new object[]
        {
            new { },
            new { name = "No class" },
            new { document_class = "letters", name = "Unknown class" },
            new { document_class = "payslip" },
            new { document_class = "payslip", name = " " },
            new { document_class = "payslip", name = new string('n', 201) },
            new { document_class = "payslip", name = 5 },
            new { document_class = "payslip", name = "Dates", period_from = "01/01/2024" },
            new { document_class = "payslip", name = "Dates", period_to = "2024-13-01" },
            new { document_class = "payslip", name = "Dates", period_from = "2024-02-02", period_to = "2024-02-01" },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Route, body);
            statuses.Add(response.StatusCode);
        }

        using var longest = await owner.PostAsJsonAsync(Route, new { document_class = "other", name = new string('n', 200), period_from = "2024-02-01", period_to = "2024-02-01" });
        using var readOnly = await reader.PostAsJsonAsync(Route, new { document_class = "other", name = "Nope" });
        using var denied = await member.PostAsJsonAsync(Route, new { document_class = "other", name = "Nope" });
        using var unauthorized = await anonymous.PostAsJsonAsync(Route, new { document_class = "other", name = "Nope" });

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.Created, longest.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The list is newest first, narrowed by class and state, private to the company and written in the access log.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Index_ListsAndFiltersAndLogs()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPackageIndex");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var today = DocumentTrustTestSupport.Today;
        var open = await factory.SeedPackageAsync(world.Tenant, "A open", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Payslip);
        var closed = await factory.SeedPackageAsync(world.Tenant, "B closed", today.AddYears(3));
        var disposed = await factory.SeedPackageAsync(world.Tenant, "C disposed", today.AddYears(-1), PreservationPackageStatuses.Disposed);
        _ = await factory.SeedPackageAsync(world.Foreign, "D foreign", today);
        await factory.SeedHoldAsync(world.Tenant, closed);
        await factory.SeedVerificationAsync(world.Tenant, closed, PreservationVerificationResults.Failed, minutesAgo: 10);
        await factory.SeedVerificationAsync(world.Tenant, closed, PreservationVerificationResults.Passed);

        var all = (await (await reader.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var openNames = (await (await reader.GetAtAsync(Route + "?status=open")).ReadJsonAsync()).Strings("name");
        var closedNames = (await (await reader.GetAtAsync(Route + "?status=closed")).ReadJsonAsync()).Strings("name");
        var payslips = (await (await reader.GetAtAsync(Route + "?document_class=payslip")).ReadJsonAsync()).Strings("name");
        var paged = (await (await reader.GetAtAsync(Route + "?per_page=1&page=2")).ReadJsonAsync()).GetProperty("meta");
        using var values = await reader.GetAtAsync(Route + "?grid_values=status");
        var bad = new[] { "status=disposed", "status=nope", "document_class=letters", "per_page=101" };
        var statuses = new List<HttpStatusCode>();
        foreach (var query in bad)
        {
            using var response = await reader.GetAtAsync($"{Route}?{query}");
            statuses.Add(response.StatusCode);
        }

        using var denied = await member.GetAtAsync(Route);
        var byName = all.ToDictionary(r => r.GetProperty("name").GetString()!);
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal(3, all.Count);
        Assert.Equal(["A open"], openNames);
        Assert.Equal(["B closed"], closedNames);
        Assert.Equal(["A open"], payslips);
        Assert.Equal(3, paged.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(open, byName["A open"].GetProperty("id").GetGuid());
        Assert.Equal(disposed, byName["C disposed"].GetProperty("id").GetGuid());
        Assert.True(byName["B closed"].GetProperty("on_legal_hold").GetBoolean());
        Assert.Equal("passed", byName["B closed"].GetProperty("last_verification").GetProperty("result").GetString());
        Assert.Equal(JsonValueKind.Null, byName["A open"].GetProperty("last_verification").ValueKind);
        Assert.Equal(JsonValueKind.Null, byName["A open"].GetProperty("disposed_at").ValueKind);
        Assert.Contains(logs, l => string.Equals(l.Action, "list", StringComparison.Ordinal));
        Assert.All(logs.Where(l => string.Equals(l.Action, "list", StringComparison.Ordinal)), l => Assert.Null(l.PackageId));
    }

    /// <summary>A package is read with its documents and the reading is written in the access log; another company's package is not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsThePackageWithItsDocuments()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPackageShow");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Shown", DocumentTrustTestSupport.Today.AddYears(1));
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", DocumentTrustTestSupport.Today);
        _ = await factory.SeedItemAsync(world.Tenant, package, 2, "second.xml");
        _ = await factory.SeedItemAsync(world.Tenant, package, 1, "first.xml");

        var body = (await (await reader.GetAtAsync($"{Route}/{package}")).ReadJsonAsync()).GetProperty("data");
        using var missing = await reader.GetAtAsync($"{Route}/{Guid.NewGuid()}");
        using var other = await reader.GetAtAsync($"{Route}/{foreign}");
        using var denied = await member.GetAtAsync($"{Route}/{package}");
        using var badId = await reader.GetAtAsync($"{Route}/nope");
        var logs = await factory.StoredAccessLogsAsync(world.Tenant);

        Assert.Equal("Shown", body.GetProperty("name").GetString());
        Assert.Equal(["first.xml", "second.xml"], body.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("file_name").GetString()));
        Assert.All(body.GetProperty("items").EnumerateArray(), i => Assert.Equal("closed", i.GetProperty("package_status").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, badId.StatusCode);
        var view = Assert.Single(logs, l => string.Equals(l.Action, "view", StringComparison.Ordinal));
        Assert.Equal(package, view.PackageId);
        Assert.Contains("\"items\":2", view.DetailsJson, StringComparison.Ordinal);
    }

    /// <summary>Deleting a package removes its documents and their copies; a closed or held package stays.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Destroy_DeletesOnlyAnOpenPackageThatIsNotHeld()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustPackageDestroy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        var held = await factory.SeedPackageAsync(world.Tenant, "Held", retentionUntil: null, PreservationPackageStatuses.Open);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Closed", DocumentTrustTestSupport.Today);
        var foreign = await factory.SeedPackageAsync(world.Foreign, "Foreign", retentionUntil: null, PreservationPackageStatuses.Open);
        var path = await factory.StoreVaultFileAsync(world.Tenant, "to be destroyed");
        _ = await factory.SeedItemAsync(world.Tenant, open, 1, "gone.pdf", i => i.StoragePath = path);
        await factory.SeedHoldAsync(world.Tenant, held);

        using var removed = await owner.DeleteAtAsync($"{Route}/{open}");
        using var again = await owner.DeleteAtAsync($"{Route}/{open}");
        using var isHeld = await owner.DeleteAtAsync($"{Route}/{held}");
        using var isClosed = await owner.DeleteAtAsync($"{Route}/{closed}");
        using var other = await owner.DeleteAtAsync($"{Route}/{foreign}");
        using var readOnly = await reader.DeleteAtAsync($"{Route}/{held}");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await removed.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, isHeld.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, isClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.All(await factory.StoredItemsAsync(open), i => Assert.True(i.IsDeleted));
        Assert.False(await factory.VaultFileExistsAsync(world.Tenant, path));
    }
}
