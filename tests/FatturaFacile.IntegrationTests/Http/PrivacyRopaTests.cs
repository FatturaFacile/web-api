// <copyright file="PrivacyRopaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyRopaTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    [Fact]
    public async Task Store_RegistersTheActivity()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-store");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await client.CreateAsync(PrivacyTestSupport.Ropa, new { activity_code = "ROPA-1", activity_name = "Payroll", purpose = "Pay", legal_basis = RopaLegalBases.Contract, retention_period_months = 60, data_subject_categories = new[] { "Employees" }, cross_border_transfers = new[] { new { country_code = "US", adequacy_decision = false, safeguard_mechanism = "SCC" } } });

        Assert.Equal("ROPA-1", data.GetProperty("activity_code").GetString());
        Assert.Equal("Employees", data.GetProperty("data_subject_categories")[0].GetString());
        Assert.Equal("US", data.GetProperty("cross_border_transfers")[0].GetProperty("country_code").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());
    }

    [Fact]
    public async Task Store_WithInvalidValues_ReturnsEveryError()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("DUP"));

        using var empty = await client.PostAsJsonAsync(PrivacyTestSupport.Ropa, new { });
        using var duplicate = await client.PostAsJsonAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("DUP"));
        using var transfers = await client.PostAsJsonAsync(PrivacyTestSupport.Ropa, new { activity_code = "T", activity_name = "n", purpose = "p", legal_basis = "magic", retention_period_months = 5000, cross_border_transfers = new[] { new { country_code = string.Empty, safeguard_mechanism = string.Empty } } });
        var emptyBody = await empty.ReadJsonAsync();
        var transferBody = await transfers.ReadJsonAsync();

        foreach (var key in new[] { "activity_code", "activity_name", "purpose", "legal_basis", "retention_period_months" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("activity_code"));
        Assert.True(transferBody.HasError("legal_basis"));
        Assert.True(transferBody.HasError("retention_period_months"));
        Assert.True(transferBody.HasError("cross_border_transfers.0.country_code"));
        Assert.True(transferBody.HasError("cross_border_transfers.0.adequacy_decision"));
        Assert.True(transferBody.HasError("cross_border_transfers.0.safeguard_mechanism"));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-update");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("UPD"));

        using var response = await client.PutJsonAsync($"{PrivacyTestSupport.Ropa}/{created.Id()}", new { activity_code = "UPD", activity_name = "Renamed", is_active = false });
        using var unknown = await client.PutJsonAsync($"{PrivacyTestSupport.Ropa}/{Guid.CreateVersion7()}", new { activity_name = "x" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Renamed", data.GetProperty("activity_name").GetString());
        Assert.Equal("Pay the employees", data.GetProperty("purpose").GetString());
        Assert.False(data.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Destroy_RemovesTheActivity()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-destroy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("DEL"));

        using var deleted = await client.DeleteAtAsync($"{PrivacyTestSupport.Ropa}/{created.Id()}");
        using var again = await client.DeleteAtAsync($"{PrivacyTestSupport.Ropa}/{created.Id()}");
        using var index = await client.GetAtAsync(PrivacyTestSupport.Ropa);

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Index_FiltersAndPaginates()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-index");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("A"));
        _ = await client.CreateAsync(PrivacyTestSupport.Ropa, new { activity_code = "B", activity_name = "n", purpose = "p", legal_basis = RopaLegalBases.Consent, retention_period_months = 6, cross_border_transfers = new[] { new { country_code = "US", adequacy_decision = false, safeguard_mechanism = "SCC" } } });
        var inactive = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("C"));
        using var deactivate = await client.PutJsonAsync($"{PrivacyTestSupport.Ropa}/{inactive.Id()}", new { is_active = false });

        using var byBasis = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}?legal_basis={RopaLegalBases.Consent}");
        using var crossBorder = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}?cross_border=true");
        using var active = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}?is_active=false");
        using var page = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}?sort_by=activity_code&sort_dir=asc&per_page=2&page=2");
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(["B"], (await byBasis.ReadJsonAsync()).Strings("activity_code"));
        Assert.Equal(["B"], (await crossBorder.ReadJsonAsync()).Strings("activity_code"));
        Assert.Equal(["C"], (await active.ReadJsonAsync()).Strings("activity_code"));
        Assert.Equal(["C"], pageBody.Strings("activity_code"));
        Assert.Equal(3, pageBody.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task SeedDefaults_IsIdempotent()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-seed");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");
        var second = await client.PostDataAsync($"{PrivacyTestSupport.Ropa}/seed-defaults");

        Assert.True(first.GetProperty("ropa_created").GetInt32() > 0);
        Assert.Equal(0, first.GetProperty("ropa_existing").GetInt32());
        Assert.Equal(0, second.GetProperty("ropa_created").GetInt32());
        Assert.Equal(first.GetProperty("ropa_created").GetInt32(), second.GetProperty("ropa_existing").GetInt32());
        Assert.Equal(0, second.GetProperty("rules_created").GetInt32());
    }

    [Fact]
    public async Task Export_RendersTheRegisterInTheRequestedFormat()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-export");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("EXP"));

        using var pdf = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}/export");
        using var xlsx = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}/export?format=xlsx");
        using var invalid = await client.GetAtAsync($"{PrivacyTestSupport.Ropa}/export?format=docx");
        var pdfText = await pdf.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.EndsWith("|EXP", pdfText, StringComparison.Ordinal);
        Assert.StartsWith("pdf|", pdfText, StringComparison.Ordinal);
        Assert.StartsWith("xlsx|", await xlsx.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("format"));
    }

    [Fact]
    public async Task Records_OfAnotherTenant_AreInvisible_AndCodesAreUniquePerTenant()
    {
        var world = await factory.SeedPrivacyWorldAsync("ropa-tenancy");
        var foreignId = await factory.AddForeignRopaIdAsync(world.Foreign, "SAME");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var index = await client.GetAtAsync(PrivacyTestSupport.Ropa);
        using var update = await client.PutJsonAsync($"{PrivacyTestSupport.Ropa}/{foreignId}", new { activity_name = "x" });
        using var delete = await client.DeleteAtAsync($"{PrivacyTestSupport.Ropa}/{foreignId}");
        var own = await client.CreateAsync(PrivacyTestSupport.Ropa, PrivacyTestSupport.RopaBody("SAME"));

        Assert.Empty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("SAME", own.GetProperty("activity_code").GetString());
    }
}
