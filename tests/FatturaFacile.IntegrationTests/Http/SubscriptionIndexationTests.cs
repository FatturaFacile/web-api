// <copyright file="SubscriptionIndexationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The inflation indices of subscription billing: recording a month, replacing it, listing and filtering, the validation, the access
/// and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionIndexationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Indices = "/api/v1/subscriptions/indexation/indices";

    [Fact]
    public async Task Store_RecordsAMonth_AndRecordingAgainReplacesTheValue()
    {
        var world = await factory.SeedInvoicingWorldAsync("IxStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = "2027-03", index_value = 120.123456, base_period = "2015=100", source = "ISTAT" });
        using var again = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = "2027-03", index_value = 121.5 });
        using var listed = await client.GetAtAsync(Indices);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var data = await first.ReportDataAsync();
        Assert.Equal(("istat_foi", "2027-03", 120.1235m, "2015=100", "ISTAT"), (data.GetProperty("index_type").GetString(), data.GetProperty("reference_month").GetString(), data.GetProperty("index_value").GetDecimal(), data.GetProperty("base_period").GetString(), data.GetProperty("source").GetString()));
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        var replaced = await again.ReportDataAsync();
        Assert.Equal(data.GetProperty("id").GetString(), replaced.GetProperty("id").GetString());
        Assert.Equal((121.5m, JsonValueKind.Null, JsonValueKind.Null), (replaced.GetProperty("index_value").GetDecimal(), replaced.GetProperty("base_period").ValueKind, replaced.GetProperty("source").ValueKind));
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsTheLatestMonthFirst_AndFiltersByIndex()
    {
        var world = await factory.SeedInvoicingWorldAsync("IxIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var (type, month, value) in new[] { ("istat_foi", "2027-01", 100), ("lik", "2027-03", 105), ("istat_foi", "2027-02", 101) })
        {
            using var recorded = await client.PostAsJsonAsync(Indices, new { index_type = type, reference_month = month, index_value = value });
            Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        }

        using var all = await client.GetAtAsync(Indices);
        using var foi = await client.GetAtAsync(Indices + "?index_type=istat_foi");
        using var lik = await client.GetAtAsync(Indices + "?index_type=lik");

        Assert.Equal(["2027-03", "2027-02", "2027-01"], await MonthsAsync(all));
        Assert.Equal(["2027-02", "2027-01"], await MonthsAsync(foi));
        Assert.Equal(["2027-03"], await MonthsAsync(lik));
    }

    [Fact]
    public async Task Index_RefusesAnUnknownIndex()
    {
        var world = await factory.SeedInvoicingWorldAsync("IxUnknown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Indices + "?index_type=cpi");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        (await response.ReadJsonAsync()).AssertErrors("index_type");
    }

    [Fact]
    public async Task Store_RefusesMissingAndInvalidFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("IxInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Indices, new { });
        using var invalid = await client.PostAsJsonAsync(Indices, new { index_type = "cpi", reference_month = "2027-3", index_value = 0, base_period = new string('b', 31), source = new string('s', 121) });
        using var high = await client.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = "2027-03", index_value = 1_000_001 });
        using var typed = await client.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = 202703, index_value = "high" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("index_type", "reference_month", "index_value");
        (await invalid.ReadJsonAsync()).AssertErrors("index_type", "reference_month", "index_value", "base_period", "source");
        (await high.ReadJsonAsync()).AssertErrors("index_value");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("reference_month", "index_value");
    }

    [Fact]
    public async Task Indices_AreIsolatedBetweenCompanies_AndNeedAccessToTheSubscriptionsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("IxAccess");
        var other = await factory.SeedInvoicingWorldAsync("IxAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "IxDenied", TenantRoles.Member, "deny:subscriptions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var recorded = await client.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = "2027-05", index_value = 110 });

        using var elsewhere = await foreign.GetAtAsync(Indices);
        using var sameMonth = await foreign.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = "2027-05", index_value = 999 });
        using var deniedList = await denied.GetAtAsync(Indices);
        using var readerList = await reader.GetAtAsync(Indices);
        using var readerStore = await reader.PostAsJsonAsync(Indices, new { });
        using var anonymousList = await anonymous.GetAtAsync(Indices);

        Assert.Empty((await elsewhere.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, sameMonth.StatusCode);
        Assert.NotEqual((await recorded.ReportDataAsync()).GetProperty("id").GetString(), (await sameMonth.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(1, (await readerList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<string[]> MonthsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(i => i.GetProperty("reference_month").GetString()!)];
    }
}
