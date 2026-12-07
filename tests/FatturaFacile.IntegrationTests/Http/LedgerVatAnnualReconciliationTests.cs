// <copyright file="LedgerVatAnnualReconciliationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.VatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerVatAnnualReconciliationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_ReconcilesTheSettlementsOfTheYearWithTheLedger()
    {
        using var world = await factory.SeedVatWorldAsync("VarShow");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m);
        var march = await world.Client.CalculateMonthAsync(3);
        _ = await world.Client.PostAsJsonAsync($"{TaxSettlementsRoot}/{march.Id()}/post", new { });

        using var response = await world.Client.GetAtAsync(VatAnnualReconciliationRoot + "?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((2026, 12, 11, 1), (data.GetProperty("year").GetInt32(), data.GetProperty("expected_periods").GetInt32(), data.GetProperty("missing_periods").GetArrayLength(), data.GetProperty("periods").GetArrayLength()));
        Assert.Equal((220d, 110d, 220d, 110d, 0d, 0d, false), (data.GetProperty("output_vat").GetDouble(), data.GetProperty("input_vat").GetDouble(), data.GetProperty("ledger_output_vat").GetDouble(), data.GetProperty("ledger_input_vat").GetDouble(), data.GetProperty("output_difference").GetDouble(), data.GetProperty("input_difference").GetDouble(), data.GetProperty("reconciled").GetBoolean()));
        Assert.Equal("2026-03", data.GetProperty("periods")[0].GetProperty("settlement_period").GetString());
    }

    [Fact]
    public async Task Show_WithoutAYearReconcilesTheCurrentOne()
    {
        using var world = await factory.SeedVatWorldAsync("VarCurrent");

        using var response = await world.Client.GetAtAsync(VatAnnualReconciliationRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.InRange(data.GetProperty("year").GetInt32(), 2025, 2100);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("1999")]
    [InlineData("2101")]
    public async Task Show_RejectsAYearThatIsNotACalendarYear(string year)
    {
        using var world = await factory.SeedVatWorldAsync("VarInvalid" + year);

        using var response = await world.Client.GetAtAsync(VatAnnualReconciliationRoot + "?year=" + year);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("year", (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task Show_OnlyCountsTheSettlementsOfTheTenant()
    {
        using var world = await factory.SeedVatWorldAsync("VarIsolation");
        using var other = await factory.SeedVatWorldAsync("VarIsolationOther");
        _ = await other.Client.CalculateMonthAsync(3);

        using var response = await world.Client.GetAtAsync(VatAnnualReconciliationRoot + "?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Array, data.GetProperty("periods").ValueKind);
        Assert.Equal(0, data.GetProperty("periods").GetArrayLength());
    }

    [Fact]
    public async Task Show_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("VarAccess");
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousRead = await anonymous.GetAtAsync(VatAnnualReconciliationRoot);
        using var deniedRead = await denied.GetAtAsync(VatAnnualReconciliationRoot);
        using var readerRead = await reader.GetAtAsync(VatAnnualReconciliationRoot);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRead.StatusCode);
    }
}
