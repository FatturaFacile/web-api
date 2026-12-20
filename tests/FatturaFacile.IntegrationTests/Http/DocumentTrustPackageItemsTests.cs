// <copyright file="DocumentTrustPackageItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Filling an open package with documents of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustPackageItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/preservation-packages";

    /// <summary>A document is hashed and copied into the vault, takes the next position and updates the totals; removing it destroys the copy.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Items_AreAddedAndRemoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustItemsAdd");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var package = await factory.SeedPackageAsync(world.Tenant, "Contracts", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Document);
        var first = await owner.UploadedAsync("First", "trust-items-1");
        var second = await owner.UploadedAsync("Second", "trust-items-2");
        var expected = Convert.ToHexStringLower(SHA256.HashData(DmsDocumentTestSupport.Pdf("trust-items-1")));

        using var added = await owner.PostAsJsonAsync($"{Route}/{package}/items", new
        {
            source_id = first,
            document_date = "2024-05-06",
            document_number = "C-1",
            counterpart_name = "Acme",
            counterpart_vat_number = "IT01234567890",
        });
        using var next = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = second });
        var item = (await added.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredItemsAsync(package);
        var shown = (await (await owner.GetAtAsync($"{Route}/{package}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, added.StatusCode);
        Assert.Equal(HttpStatusCode.Created, next.StatusCode);
        Assert.Equal(1, item.GetProperty("sequence").GetInt32());
        Assert.Equal(2, (await next.ReadJsonAsync()).GetProperty("data").GetProperty("sequence").GetInt32());
        Assert.Equal(package, item.GetProperty("package_id").GetGuid());
        Assert.Equal("open", item.GetProperty("package_status").GetString());
        Assert.Equal("dms_document", item.GetProperty("document_class").GetString());
        Assert.Equal("dms_document", item.GetProperty("source_type").GetString());
        Assert.Equal(first, item.GetProperty("source_id").GetGuid());
        Assert.Equal(expected, item.GetProperty("sha256").GetString());
        Assert.Equal(DmsDocumentTestSupport.Pdf("trust-items-1").Length, item.GetProperty("size").GetInt64());
        Assert.Equal("2024-05-06", item.GetProperty("document_date").GetString());
        Assert.Equal("C-1", item.GetProperty("document_number").GetString());
        Assert.Equal("Acme", item.GetProperty("counterpart_name").GetString());
        Assert.Equal("IT01234567890", item.GetProperty("counterpart_vat_number").GetString());
        Assert.Equal(2, shown.GetProperty("items_count").GetInt32());
        Assert.Equal(stored.Sum(i => i.SizeBytes), shown.GetProperty("total_bytes").GetInt64());
        Assert.All(stored, i => Assert.True(i.StoragePath.Length > 0));
        foreach (var row in stored)
        {
            Assert.True(await factory.VaultFileExistsAsync(world.Tenant, row.StoragePath));
        }

        var removedItem = stored[1];
        using var removed = await owner.DeleteAtAsync($"{Route}/{package}/items/{removedItem.Id}");
        using var again = await owner.DeleteAtAsync($"{Route}/{package}/items/{removedItem.Id}");
        using var readded = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = second });
        var after = (await (await owner.GetAtAsync($"{Route}/{package}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, readded.StatusCode);
        Assert.Equal(2, (await readded.ReadJsonAsync()).GetProperty("data").GetProperty("sequence").GetInt32());
        Assert.False(await factory.VaultFileExistsAsync(world.Tenant, removedItem.StoragePath));
        Assert.Equal(2, after.GetProperty("items_count").GetInt32());
    }

    /// <summary>A document must exist and be visible, appear once, and fit a package of the document manager that is still open.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AddItem_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustItemsRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var package = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Document);
        var invoices = await factory.SeedPackageAsync(world.Tenant, "Invoices", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.SalesInvoice);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Closed", DocumentTrustTestSupport.Today, PreservationPackageStatuses.Closed, PreservationDocumentClasses.Document);
        var foreignPackage = await factory.SeedPackageAsync(world.Foreign, "Foreign", retentionUntil: null, PreservationPackageStatuses.Open, PreservationDocumentClasses.Document);
        var id = await owner.UploadedAsync("Visible", "trust-items-rules");
        var empty = await factory.SeedDocumentAsync(world.Tenant, "Without a file");
        var foreign = await factory.SeedDocumentAsync(world.Foreign, "Foreign");

        using var first = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = id });
        using var twice = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = id });
        using var unsupported = await owner.PostAsJsonAsync($"{Route}/{invoices}/items", new { source_id = id });
        using var isClosed = await owner.PostAsJsonAsync($"{Route}/{closed}/items", new { source_id = id });
        using var noFile = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = empty });
        using var other = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = foreign });
        using var missing = await owner.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = Guid.NewGuid() });
        using var missingPackage = await owner.PostAsJsonAsync($"{Route}/{Guid.NewGuid()}/items", new { source_id = id });
        using var foreignOwner = await owner.PostAsJsonAsync($"{Route}/{foreignPackage}/items", new { source_id = id });
        using var readOnly = await reader.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = id });
        using var denied = await member.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = id });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Route}/{package}/items", new { source_id = id });
        var bad = new object[]
        {
            new { },
            new { source_id = Guid.Empty },
            new { source_id = "nope" },
            new { source_id = id, document_date = "06/05/2024" },
            new { source_id = id, document_number = new string('n', 101) },
            new { source_id = id, counterpart_name = new string('c', 256) },
            new { source_id = id, counterpart_vat_number = new string('v', 41) },
            new { source_id = id, document_number = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync($"{Route}/{package}/items", body);
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal("preservation_item_duplicate", (await twice.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal("preservation_source_unsupported", (await unsupported.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, isClosed.StatusCode);
        Assert.Equal("preservation_package_not_open", (await isClosed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPackage.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Single(await factory.StoredItemsAsync(package));
    }

    /// <summary>A document leaves only an open package it belongs to.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RemoveItem_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustItemsRemove");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var open = await factory.SeedPackageAsync(world.Tenant, "Open", retentionUntil: null, PreservationPackageStatuses.Open);
        var otherOpen = await factory.SeedPackageAsync(world.Tenant, "Other", retentionUntil: null, PreservationPackageStatuses.Open);
        var closed = await factory.SeedPackageAsync(world.Tenant, "Closed", DocumentTrustTestSupport.Today);
        var inOpen = await factory.SeedItemAsync(world.Tenant, open, 1, "a.xml");
        var inOther = await factory.SeedItemAsync(world.Tenant, otherOpen, 1, "b.xml");
        var inClosed = await factory.SeedItemAsync(world.Tenant, closed, 1, "c.xml");

        using var wrongPackage = await owner.DeleteAtAsync($"{Route}/{open}/items/{inOther}");
        using var isClosed = await owner.DeleteAtAsync($"{Route}/{closed}/items/{inClosed}");
        using var missingPackage = await owner.DeleteAtAsync($"{Route}/{Guid.NewGuid()}/items/{inOpen}");
        using var readOnly = await reader.DeleteAtAsync($"{Route}/{open}/items/{inOpen}");
        using var removed = await owner.DeleteAtAsync($"{Route}/{open}/items/{inOpen}");
        var shown = (await (await owner.GetAtAsync($"{Route}/{open}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.NotFound, wrongPackage.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, isClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPackage.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(0, shown.GetProperty("items_count").GetInt32());
        Assert.Equal(JsonValueKind.Array, shown.GetProperty("items").ValueKind);
        Assert.Empty(shown.GetProperty("items").EnumerateArray());
    }
}
