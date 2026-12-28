// <copyright file="AssociationsCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of catalogs, certificates, campaigns, area links and printable books (T2-10).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsCatalogTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Admin = "/api/v1/associations";

    /// <summary>Every route needs a user, writes need the write level and stay inside the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Routes_EnforceAccessAndTenant()
    {
        var seed = await factory.SeedCatalogRecordsAsync();
        var other = await factory.SeedCatalogRecordsAsync();
        using var anonymous = factory.CreateHttpsClient();
        foreach (var path in new[] { "catalogs/families", "certificates/expired", "certificates/expiring", $"campaigns/{seed.CampaignId}/report", "books/members/pdf" })
        {
            using var response = await anonymous.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var reader = await factory.CreateBearerClientAsync(seed.Base.World.ReaderEmail);
        using var write = await reader.PostAsJsonAsync($"{Admin}/catalogs/families", new { name = "Rossi" });
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        foreach (var path in new[] { "certificates/expired", "certificates/expiring", $"certificates/{seed.ExpiredId}/download", "catalogs/privacy-subjects", "catalogs/data-assets" })
        {
            using var response = await reader.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        foreach (var path in new[] { $"certificates/{other.ExpiredId}/download", $"campaigns/{other.CampaignId}/report", "catalogs/unknown", "books/secrets/pdf", $"catalogs/families/{Guid.NewGuid()}" })
        {
            using var response = await owner.GetAsync($"{Admin}/{path}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        using var foreignCertificate = await owner.DeleteAsync($"{Admin}/certificates/{other.ExpiredId}");
        Assert.Equal(HttpStatusCode.NotFound, foreignCertificate.StatusCode);
        using var foreignContact = await owner.PostAsync($"{Admin}/contacts/{other.ContactId}/area-link", content: null);
        Assert.Equal(HttpStatusCode.NotFound, foreignContact.StatusCode);
    }

    /// <summary>An entry is created, validated, partially updated and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_RunsItsCycle()
    {
        var seed = await factory.SeedCatalogRecordsAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var shifts = $"{Admin}/catalogs/years";

        using var empty = await owner.PostAsJsonAsync(shifts, new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        using var backwards = await owner.PostAsJsonAsync(shifts, new { code = "Y2", name = "Next", starts_on = "2031-02-01", ends_on = "2031-01-01" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        using var taken = await owner.PostAsJsonAsync(shifts, new { code = "Y1", name = "Twice", starts_on = "2031-01-01", ends_on = "2031-12-31" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);

        using var created = await owner.PostAsJsonAsync(shifts, new { code = "Y2", name = "Next", starts_on = "2031-01-01", ends_on = "2031-12-31" });
        var year = await created.DataAsync(HttpStatusCode.Created);
        var entry = $"{shifts}/{year.GetProperty("id").GetString()}";
        using var updated = await owner.PutAsJsonAsync(entry, new { code = "Y2", name = "Renamed", starts_on = "2031-01-01", ends_on = "2031-06-30" });
        Assert.Equal("Renamed", (await updated.DataAsync()).GetProperty("name").GetString());
        using var shown = await owner.GetAsync(entry);
        Assert.Equal("2031-06-30", (await shown.DataAsync()).GetProperty("ends_on").GetString());
        using var list = await owner.GetAsync($"{shifts}?sort_by=code&sort_dir=asc");
        Assert.Equal(2, (await list.DataAsync()).GetArrayLength());
        using var deleted = await owner.DeleteAsync(entry);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        using var gone = await owner.GetAsync(entry);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Personal data of donors and privacy subjects comes back readable; references are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_ProtectsPersonalDataAndChecksReferences()
    {
        var seed = await factory.SeedCatalogRecordsAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);

        using var donor = await owner.PostAsJsonAsync($"{Admin}/catalogs/donors", new { name = "Anna Neri", tax_code = "NRA1", email = "anna@example.com" });
        var given = await donor.DataAsync(HttpStatusCode.Created);
        Assert.Equal("Anna Neri", given.GetProperty("name").GetString());
        Assert.False(given.TryGetProperty("tax_code_hash", out _));

        using var subject = await owner.PostAsJsonAsync($"{Admin}/catalogs/privacy-subjects", new { role = "dpo", name = "Office" });
        Assert.Equal("Office", (await subject.DataAsync(HttpStatusCode.Created)).GetProperty("name").GetString());

        using var asset = await owner.PostAsJsonAsync($"{Admin}/catalogs/data-assets", new { name = "Server", kind = "digital", confidentiality = 2, integrity = 4, availability = 1 });
        Assert.Equal(4, (await asset.DataAsync(HttpStatusCode.Created)).GetProperty("rating").GetInt32());

        using var orphan = await owner.PostAsJsonAsync($"{Admin}/catalogs/sponsor-contracts", new { sponsor_id = Guid.NewGuid(), title = "Deal", starts_on = "2031-01-01", amount = "10.00" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, orphan.StatusCode);
    }

    /// <summary>Certificates are listed, downloaded and withdrawn.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificates_AreListedDownloadedAndRevoked()
    {
        var seed = await factory.SeedCatalogRecordsAsync();
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);

        using var expired = await owner.GetAsync($"{Admin}/certificates/expired");
        var row = (await expired.DataAsync())[0];
        Assert.Equal(seed.ExpiredId, row.GetProperty("id").GetGuid());
        Assert.True(row.GetProperty("is_expired").GetBoolean());
        using var expiring = await owner.GetAsync($"{Admin}/certificates/expiring?days=15");
        Assert.Equal(seed.ExpiringId, (await expiring.DataAsync())[0].GetProperty("id").GetGuid());
        using var none = await owner.GetAsync($"{Admin}/certificates/expiring?days=1");
        Assert.Equal(0, (await none.DataAsync()).GetArrayLength());

        using var scan = await owner.GetAsync($"{Admin}/certificates/{seed.ExpiredId}/download");
        Assert.Equal(HttpStatusCode.OK, scan.StatusCode);
        using var noScan = await owner.GetAsync($"{Admin}/certificates/{seed.ExpiringId}/download");
        Assert.Equal(HttpStatusCode.NotFound, noScan.StatusCode);

        using var revoked = await owner.DeleteAsync($"{Admin}/certificates/{seed.ExpiredId}");
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        using var after = await owner.GetAsync($"{Admin}/certificates/expired");
        Assert.Equal(0, (await after.DataAsync()).GetArrayLength());
    }

    /// <summary>A campaign cost is posted and shows in the account; the books print and links are sent and revoked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CampaignsBooksAndLinks_Work()
    {
        var seed = await factory.SeedCatalogRecordsAsync();
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seed.Base.World.Tenant, year, year);
        using var owner = await factory.CreateBearerClientAsync(seed.Base.World.OwnerEmail);
        var expenses = $"{Admin}/campaigns/{seed.CampaignId}/expenses";
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        using var invalid = await owner.PostAsJsonAsync(expenses, new { amount = 0 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var noAccount = await owner.PostAsJsonAsync(expenses, new { incurred_on = today, description = "Tiles", amount = "30.00" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAccount.StatusCode);

        using var accounts = await owner.PostAsJsonAsync($"{Admin}/catalogs/sections", new { code = "S", name = "Section", cost_center_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, accounts.StatusCode);
        var account = (await factory.PostingAccountsAsync(seed.Base.World.Tenant)).Values.First();
        using var recorded = await owner.PostAsJsonAsync(expenses, new { incurred_on = today, description = "Tiles", amount = "30.00", expense_account_id = account, payment_method = "cash" });
        Assert.NotEqual(JsonValueKind.Null, (await recorded.DataAsync(HttpStatusCode.Created)).GetProperty("journal_entry_id").ValueKind);

        using var report = await owner.GetAsync($"{Admin}/campaigns/{seed.CampaignId}/report");
        Assert.Equal(70m, (await report.DataAsync()).GetProperty("result").GetDecimal());

        using var pdf = await owner.GetAsync($"{Admin}/books/members/pdf");
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);

        var link = $"{Admin}/contacts/{seed.ContactId}/area-link";
        using var sent = await owner.PostAsync(link, content: null);
        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);
        using var revoked = await owner.DeleteAsync(link);
        Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
    }
}
