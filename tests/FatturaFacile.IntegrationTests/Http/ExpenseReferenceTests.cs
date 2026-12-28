// <copyright file="ExpenseReferenceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable S107

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The reference data, previews and checks of expense management over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ExpenseReferenceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ExpenseTestSupport.Root;

    /// <summary>The lookups give the categories, enumerations and employees: a manager sees every member, the others only themselves.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookups_AreServed_PerRole()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLookups");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var ownerResponse = await owner.GetAsync(Root + "/lookups");
        using var memberResponse = await member.GetAsync(Root + "/lookups");
        using var unauthorized = await anonymous.GetAsync(Root + "/lookups");
        var data = (await ownerResponse.ReadJsonAsync()).GetProperty("data");
        var memberData = (await memberResponse.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, ownerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        var categories = data.GetProperty("categories").EnumerateArray().ToArray();
        Assert.Equal(9, categories.Length);
        Assert.Equal("meals", categories[0].GetProperty("code").GetString());
        Assert.Equal("expenseManagement.category.meals", categories[0].GetProperty("name_key").GetString());
        Assert.True(categories[0].GetProperty("is_meal").GetBoolean());
        Assert.False(categories.Single(c => string.Equals(c.GetProperty("code").GetString(), "mileage", StringComparison.Ordinal)).GetProperty("requires_receipt").GetBoolean());
        Assert.Equal(8, data.GetProperty("statuses").GetArrayLength());
        Assert.Equal(["employee_out_of_pocket", "corporate_card"], data.GetProperty("payment_methods").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["CH_TCS", "CH_SPESENREGLEMENT", "IT_ACI_TABLE"], data.GetProperty("calculation_sources").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["municipality", "domestic", "international"], data.GetProperty("destination_types").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["flat_rate", "mixed", "analytic"], data.GetProperty("allowance_methods").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(4, data.GetProperty("reconciliation_statuses").GetArrayLength());
        Assert.Equal("IT", data.GetProperty("jurisdiction").GetString());
        Assert.Equal("EUR", data.GetProperty("base_currency").GetString());
        Assert.Contains("it_art51_tuir", data.GetProperty("fiscal_notice_codes").EnumerateArray().Select(x => x.GetString()));
        Assert.True(data.GetProperty("employees").GetArrayLength() > 1);
        Assert.Single(memberData.GetProperty("employees").EnumerateArray());
        Assert.False(string.IsNullOrEmpty(memberData.GetProperty("employees")[0].GetProperty("name").GetString()));
    }

    /// <summary>A Swiss company gets the Swiss jurisdiction and notices.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lookups_FollowTheCountryOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseLookupsCh");
        await factory.SetCountryAsync(world.Tenant, "CH", "CHF");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.GetAsync(Root + "/lookups");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("CH", data.GetProperty("jurisdiction").GetString());
        Assert.Equal("CHF", data.GetProperty("base_currency").GetString());
        Assert.Equal(["ch_spesenreglement", "ch_tcs_mileage"], data.GetProperty("fiscal_notice_codes").EnumerateArray().Select(x => x.GetString()));
    }

    /// <summary>The vehicle rates are listed and narrowed by every filter.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AciRates_AreListed_AndFiltered()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseAciRates");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        Assert.Equal(26, (await ListAsync(member, Root + "/aci-rates")).Length);
        Assert.Equal(24, (await ListAsync(member, Root + "/aci-rates?source=IT_ACI_TABLE")).Length);
        Assert.Equal(2, (await ListAsync(member, Root + "/aci-rates?source=CH_TCS")).Length);
        Assert.Equal(6, (await ListAsync(member, Root + "/aci-rates?vehicle_code=VW-GOLF-TDI")).Length);
        Assert.Equal(6, (await ListAsync(member, Root + "/aci-rates?fuel=electric")).Length);
        Assert.Equal(6, (await ListAsync(member, Root + "/aci-rates?vehicle_class=city")).Length);
        Assert.Equal(6, (await ListAsync(member, Root + "/aci-rates?q=tesla")).Length);
        Assert.Equal(6, (await ListAsync(member, Root + "/aci-rates?q=model-3")).Length);
        Assert.Equal(26, (await ListAsync(member, Root + "/aci-rates?q=%20")).Length);
        Assert.Equal(10, (await ListAsync(member, Root + "/aci-rates?on_date=2028-03-10")).Length);
        Assert.Equal(8, (await ListAsync(member, Root + "/aci-rates?on_date=2027-09-01&source=IT_ACI_TABLE")).Length);
        Assert.Equal(26, (await ListAsync(member, Root + "/aci-rates?on_date=not-a-date")).Length);

        var panda = (await ListAsync(member, Root + "/aci-rates?vehicle_code=FIAT-PANDA-HYBRID&on_date=2028-03-10")).Select(x => x).ToArray();
        Assert.Equal([15000, 30000], panda.Select(x => x.GetProperty("annual_km_bracket").GetInt32()));
        Assert.Equal(0.3962m, panda[0].GetProperty("rate_per_km").AsDecimal());
        Assert.Equal("2028-H1", panda[0].GetProperty("rate_period").GetString());
        Assert.Equal("2028-01-01", panda[0].GetProperty("valid_from").GetString());
        Assert.Equal(JsonValueKind.Null, panda[0].GetProperty("valid_to").ValueKind);
        Assert.Equal("EUR", panda[0].GetProperty("currency").GetString());

        using var tooLong = await member.GetAsync(Root + "/aci-rates?q=" + new string('x', 101));
        using var unauthorized = await anonymous.GetAsync(Root + "/aci-rates");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("q"));
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The policies come with their rules.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Policies_AreListed_WithTheirRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpensePolicies");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var rows = await ListAsync(member, Root + "/policies");

        Assert.Equal(["CH_STANDARD", "IT_STANDARD"], rows.Select(x => x.GetProperty("code").GetString()));
        var swiss = rows[0];
        Assert.Equal("CH", swiss.GetProperty("jurisdiction").GetString());
        Assert.Equal(25m, swiss.GetProperty("receipt_threshold").AsDecimal());
        Assert.Equal(0.7m, swiss.GetProperty("mileage_rate_per_km").AsDecimal());
        Assert.Equal(120m, swiss.GetProperty("per_diem_daily_limit").AsDecimal());
        Assert.True(swiss.GetProperty("duplicate_detection").GetBoolean());
        Assert.False(swiss.GetProperty("block_non_traceable").GetBoolean());
        Assert.Equal(4, swiss.GetProperty("rules").GetArrayLength());
        var italy = rows[1];
        Assert.Equal(JsonValueKind.Null, italy.GetProperty("mileage_rate_per_km").ValueKind);
        var blocking = italy.GetProperty("rules").EnumerateArray().Single(r => string.Equals(r.GetProperty("severity").GetString(), "blocking", StringComparison.Ordinal));
        Assert.Equal(2000m, blocking.GetProperty("limit_amount").AsDecimal());
        Assert.Equal("max_per_item", blocking.GetProperty("rule_type").GetString());
        Assert.Equal(JsonValueKind.Null, blocking.GetProperty("category_code").ValueKind);
    }

    /// <summary>The balance adds the open reports, the unpaid approvals, the taxable per diem of the year and the advances not yet settled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Balance_AddsWhatTheEmployeeHasOpen()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseBalance");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.SeedReportAsync(world.Tenant, memberId, "draft", number: "ER-2028-0001", total: 50m, periodStart: today);
        _ = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0002", total: 30m, periodStart: today);
        var approved = await factory.SeedReportAsync(world.Tenant, memberId, "approved", number: "ER-2028-0003", total: 100m, approved: 80m, periodStart: today);
        _ = await factory.SeedReportAsync(world.Tenant, memberId, "posted", number: "ER-2028-0004", total: 10m, approved: 10m, periodStart: today.AddYears(-3));
        var cancelled = await factory.SeedReportAsync(world.Tenant, memberId, "cancelled", number: "ER-2028-0005", total: 999m, periodStart: today);
        await factory.SeedPerDiemAsync(world.Tenant, approved, 5m);
        await factory.SeedPerDiemAsync(world.Tenant, cancelled, 7m);
        await factory.SeedAdvanceAsync(world.Tenant, memberId, 200m);
        await factory.SeedAdvanceAsync(world.Tenant, memberId, 300m, reconciled: true);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var own = await BalanceAsync(member, Root + "/balance");
        var asked = await BalanceAsync(owner, Root + $"/balance?employee_id={memberId}");
        var ownersOwn = await BalanceAsync(owner, Root + "/balance");
        var ignored = await BalanceAsync(member, Root + $"/balance?employee_id={Guid.NewGuid()}");
        using var invalid = await member.GetAsync(Root + "/balance?employee_id=nope");

        foreach (var balance in new[] { own, asked, ignored })
        {
            Assert.Equal(2, balance.GetProperty("open_reports").GetInt32());
            Assert.Equal(80m, balance.GetProperty("open_amount").AsDecimal());
            Assert.Equal(90m, balance.GetProperty("approved_unpaid_amount").AsDecimal());
            Assert.Equal(200m, balance.GetProperty("advances_outstanding").AsDecimal());
            Assert.Equal(5m, balance.GetProperty("per_diem_taxable_ytd").AsDecimal());
            Assert.Equal("EUR", balance.GetProperty("currency").GetString());
        }

        Assert.Equal(0, ownersOwn.GetProperty("open_reports").GetInt32());
        Assert.Equal(0m, ownersOwn.GetProperty("advances_outstanding").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("employee_id"));
    }

    /// <summary>The violations are listed for the lines of the reports the user may see and narrowed by the filters.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PolicyViolations_AreListed_Filtered_AndPaged()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseViolations");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var ownerId = await factory.TravelUserIdAsync(world.OwnerEmail);
        const string Warning = /*lang=json,strict*/ "[{\"code\":\"vat_not_recoverable\",\"severity\":\"warning\",\"params\":{}}]";
        const string Both = /*lang=json,strict*/ "[{\"code\":\"receipt_required\",\"severity\":\"blocking\",\"params\":{\"threshold\":\"0.00\"}},{\"code\":\"vat_not_recoverable\",\"severity\":\"warning\",\"params\":{}}]";
        var mine = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var others = await factory.SeedReportAsync(world.Tenant, ownerId, number: "ER-2028-0002");
        var cancelled = await factory.SeedReportAsync(world.Tenant, memberId, "cancelled", number: "ER-2028-0003");
        var first = await factory.SeedLineAsync(world.Tenant, mine, 10m, day: "2028-03-11", violationsJson: Both);
        _ = await factory.SeedLineAsync(world.Tenant, mine, 20m, day: "2028-03-10", violationsJson: Warning);
        _ = await factory.SeedLineAsync(world.Tenant, mine, 30m, day: "2028-03-09");
        _ = await factory.SeedLineAsync(world.Tenant, others, 40m, day: "2028-03-12", violationsJson: Warning);
        _ = await factory.SeedLineAsync(world.Tenant, cancelled, 50m, violationsJson: Warning);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var allBody = await BodyAsync(owner, Root + "/policy-violations");
        var mineBody = await BodyAsync(member, Root + "/policy-violations");
        var blocking = await BodyAsync(owner, Root + "/policy-violations?severity=blocking");
        var byReport = await BodyAsync(owner, Root + $"/policy-violations?report_id={others}");
        var byEmployee = await BodyAsync(owner, Root + $"/policy-violations?employee_id={memberId}");
        var memberAsksOwner = await BodyAsync(member, Root + $"/policy-violations?employee_id={ownerId}");
        var paged = await BodyAsync(owner, Root + "/policy-violations?per_page=2&page=2");

        Assert.Equal(["2028-03-12", "2028-03-11", "2028-03-10"], allBody.GetProperty("data").EnumerateArray().Select(x => x.GetProperty("expense_date").GetString()));
        Assert.Equal(3, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, mineBody.GetProperty("data").GetArrayLength());
        var row = mineBody.GetProperty("data")[0];
        Assert.Equal(first.ToString(), row.GetProperty("line_id").GetString());
        Assert.Equal(mine.ToString(), row.GetProperty("report_id").GetString());
        Assert.Equal("ER-2028-0001", row.GetProperty("report_number").GetString());
        Assert.Equal(10m, row.GetProperty("amount").AsDecimal());
        Assert.Equal("Trattoria da Mario", row.GetProperty("merchant_name").GetString());
        Assert.Equal(memberId.ToString(), row.GetProperty("employee").GetProperty("id").GetString());
        Assert.Equal(["receipt_required", "vat_not_recoverable"], row.GetProperty("violations").EnumerateArray().Select(v => v.GetProperty("code").GetString()));
        Assert.Equal("0.00", row.GetProperty("violations")[0].GetProperty("params").GetProperty("threshold").GetString());
        var onlyBlocking = Assert.Single(blocking.GetProperty("data").EnumerateArray());
        Assert.Equal("receipt_required", Assert.Single(onlyBlocking.GetProperty("violations").EnumerateArray()).GetProperty("code").GetString());
        Assert.Single(byReport.GetProperty("data").EnumerateArray());
        Assert.Equal(2, byEmployee.GetProperty("data").GetArrayLength());
        Assert.Equal(0, memberAsksOwner.GetProperty("data").GetArrayLength());
        Assert.Single(paged.GetProperty("data").EnumerateArray());
        Assert.Equal(2, paged.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Equal(2, paged.GetProperty("meta").GetProperty("per_page").GetInt32());

        using var badSeverity = await owner.GetAsync(Root + "/policy-violations?severity=bogus");
        using var badPage = await owner.GetAsync(Root + "/policy-violations?page=0&per_page=101&report_id=x&employee_id=y");
        using var notNumbers = await owner.GetAsync(Root + "/policy-violations?page=x&per_page=y");
        Assert.True((await badSeverity.ReadJsonAsync()).HasError("severity"));
        var errors = await badPage.ReadJsonAsync();
        foreach (var key in new[] { "page", "per_page", "report_id", "employee_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notNumbers.StatusCode);
    }

    /// <summary>A mileage quote prices a journey with the ACI table of the day, honouring the bracket and the round trip.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageQuote_UsesTheAciTable()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseQuoteIt");
        await factory.SetCountryAsync(world.Tenant, "IT", "EUR");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var bracket = await QuoteAsync(member, new { distance_km = 100, is_round_trip = true, vehicle_class_code = "FIAT-PANDA-HYBRID", expense_date = "2028-03-10", annual_km_bracket = 30000 });
        var lowest = await QuoteAsync(member, new { distance_km = 12.5, vehicle_class_code = "FIAT-PANDA-HYBRID", on_date = "2028-03-10" });
        var older = await QuoteAsync(member, new { distance_km = 10, vehicle_class_code = "FIAT-PANDA-HYBRID", expense_date = "2025-05-05" });
        var today = await QuoteAsync(member, new { distance_km = 10, vehicle_class_code = "FIAT-PANDA-HYBRID" });

        Assert.Equal(0.3105m, bracket.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(200m, bracket.GetProperty("total_km").AsDecimal());
        Assert.Equal(62.10m, bracket.GetProperty("calculated_amount").AsDecimal());
        Assert.Equal("IT_ACI_TABLE", bracket.GetProperty("calculation_source").GetString());
        Assert.Equal("2028-H1", bracket.GetProperty("rate_period").GetString());
        Assert.Equal("2028-01-01", bracket.GetProperty("rate_effective_date").GetString());
        Assert.Equal("EUR", bracket.GetProperty("currency").GetString());
        Assert.Equal(0.3962m, lowest.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(12.5m, lowest.GetProperty("total_km").AsDecimal());
        Assert.Equal(4.95m, lowest.GetProperty("calculated_amount").AsDecimal());
        Assert.Equal(0.3862m, older.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal("2024-2027H1", older.GetProperty("rate_period").GetString());
        Assert.NotEmpty(today.GetProperty("rate_period").GetString()!);

        using var unknown = await member.PostAsJsonAsync(Root + "/mileage-claims/quote", new { distance_km = 10, vehicle_class_code = "NOPE", expense_date = "2028-03-10" });
        using var empty = await member.PostAsJsonAsync(Root + "/mileage-claims/quote", new { });
        using var wrongType = await member.PostAsJsonAsync(Root + "/mileage-claims/quote", new { distance_km = "far", vehicle_class_code = 7 });
        using var readOnly = await reader.PostAsJsonAsync(Root + "/mileage-claims/quote", new { distance_km = 10, vehicle_class_code = "FIAT-PANDA-HYBRID" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("vehicle_class_code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await empty.ReadJsonAsync();
        Assert.True(errors.HasError("distance_km"));
        Assert.True(errors.HasError("vehicle_class_code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    /// <summary>A Swiss company is quoted with the TCS table when asked for, otherwise with the rate of its regulation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MileageQuote_UsesTheSwissRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseQuoteCh");
        await factory.SetCountryAsync(world.Tenant, "CH", "CHF");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var tcs = await QuoteAsync(member, new { distance_km = 100, vehicle_class_code = "TCS-COMPACT", expense_date = "2028-03-10", calculation_source = "CH_TCS" });
        var regulation = await QuoteAsync(member, new { distance_km = 100, vehicle_class_code = "TCS-COMPACT", expense_date = "2028-03-10" });

        Assert.Equal("CH_TCS", tcs.GetProperty("calculation_source").GetString());
        Assert.Equal(0.68m, tcs.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(68m, tcs.GetProperty("calculated_amount").AsDecimal());
        Assert.Equal("CH_SPESENREGLEMENT", regulation.GetProperty("calculation_source").GetString());
        Assert.Equal(0.7m, regulation.GetProperty("rate_per_km").AsDecimal());
        Assert.Equal(70m, regulation.GetProperty("calculated_amount").AsDecimal());
        Assert.Equal("CHF", regulation.GetProperty("currency").GetString());
        Assert.Equal(JsonValueKind.Null, regulation.GetProperty("rate_effective_date").ValueKind);
    }

    /// <summary>A per-diem preview works out the days and the allowance with the rules of the jurisdiction of the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PerDiemPreview_UsesTheJurisdictionOfTheCompany()
    {
        var italy = await factory.SeedPurchasesWorldAsync("ExpensePerDiemIt");
        await factory.SetCountryAsync(italy.Tenant, "IT", "EUR");
        var swiss = await factory.SeedPurchasesWorldAsync("ExpensePerDiemCh");
        await factory.SetCountryAsync(swiss.Tenant, "CH", "CHF");
        using var italian = await factory.CreateBearerClientAsync(italy.MemberEmail);
        using var swissMember = await factory.CreateBearerClientAsync(swiss.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(italy.ReaderEmail);

        var domestic = await PreviewAsync(italian, Trip("it", "domestic", "flat_rate", "2028-03-01T08:00:00Z", "2028-03-02T09:00:00Z", 60m));
        var brief = await PreviewAsync(italian, Trip("IT", "domestic", "flat_rate", "2028-03-01T08:00:00Z", "2028-03-01T15:00:00Z", rate: null));
        var abroad = await PreviewAsync(italian, Trip("DE", "international", "mixed", "2028-03-01T08:00:00Z", "2028-03-01T20:00:00Z", rate: null, meals: true, lodging: true));
        var chf = await PreviewAsync(swissMember, Trip("CH", "domestic", "flat_rate", "2028-03-01T08:00:00Z", "2028-03-01T20:00:00Z", rate: null));

        Assert.Equal("IT", domestic.GetProperty("country_code").GetString());
        Assert.Equal(25m, domestic.GetProperty("duration_hours").AsDecimal());
        Assert.Equal(2m, domestic.GetProperty("days_count").AsDecimal());
        Assert.Equal(60m, domestic.GetProperty("allowance_rate_per_day").AsDecimal());
        Assert.Equal(120m, domestic.GetProperty("gross_allowance_amount").AsDecimal());
        Assert.Equal(46.48m, domestic.GetProperty("daily_tax_free_limit").AsDecimal());
        Assert.Equal(92.96m, domestic.GetProperty("tax_free_amount").AsDecimal());
        Assert.Equal(27.04m, domestic.GetProperty("taxable_excess_amount").AsDecimal());
        var warning = Assert.Single(domestic.GetProperty("warnings").EnumerateArray());
        Assert.Equal("taxable_per_diem_excess", warning.GetProperty("code").GetString());
        Assert.Equal("27.04", warning.GetProperty("params").GetProperty("excess").GetString());
        Assert.StartsWith("2028-03-01T08:00:00", domestic.GetProperty("trip_start_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(7m, brief.GetProperty("duration_hours").AsDecimal());
        Assert.Equal(0m, brief.GetProperty("days_count").AsDecimal());
        Assert.Equal(0m, brief.GetProperty("gross_allowance_amount").AsDecimal());
        Assert.Equal(1m, abroad.GetProperty("days_count").AsDecimal());
        Assert.Equal(25.83m, abroad.GetProperty("gross_allowance_amount").AsDecimal());
        Assert.Equal(51.64m, abroad.GetProperty("meals_lodging_reductions").AsDecimal());
        Assert.True(abroad.GetProperty("meals_reimbursed").GetBoolean());
        Assert.Equal(120m, chf.GetProperty("gross_allowance_amount").AsDecimal());

        using var empty = await italian.PostAsJsonAsync(Root + "/per-diems/preview", new { });
        using var invalid = await italian.PostAsJsonAsync(Root + "/per-diems/preview", Trip("ITA", "moon", "moon", "2028-03-02T08:00:00Z", "2028-03-01T08:00:00Z", rate: -1m));
        using var wrongType = await italian.PostAsJsonAsync(Root + "/per-diems/preview", new { country_code = "IT", destination_type = "domestic", allowance_method = "flat_rate", trip_start_at = "soon", trip_end_at = 5 });
        using var readOnly = await reader.PostAsJsonAsync(Root + "/per-diems/preview", Trip("IT", "domestic", "flat_rate", "2028-03-01T08:00:00Z", "2028-03-02T09:00:00Z", rate: null));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var broken = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "country_code", "destination_type", "allowance_method", "trip_end_at", "allowance_rate_per_day" })
        {
            Assert.True(broken.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
    }

    private static object Trip(string country, string destination, string method, string start, string end, decimal? rate, bool meals = false, bool lodging = false) => new
    {
        country_code = country,
        destination_type = destination,
        allowance_method = method,
        trip_start_at = start,
        trip_end_at = end,
        allowance_rate_per_day = rate,
        meals_reimbursed = meals,
        lodging_reimbursed = lodging,
    };

    private static async Task<JsonElement> BodyAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.ReadJsonAsync();
    }

    private static async Task<JsonElement[]> ListAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private static async Task<JsonElement> BalanceAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<JsonElement> QuoteAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root + "/mileage-claims/quote", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<JsonElement> PreviewAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root + "/per-diems/preview", body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
