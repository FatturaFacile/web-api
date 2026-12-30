// <copyright file="ReceivablesAnalyticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesAnalyticsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesAnalyticsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] BucketKeys = ["current", "1_30", "31_60", "61_90", "91_120", "121_plus"];

    [Fact]
    public async Task Aging_BucketsTheOpenInvoices()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaAging");

        using var response = await seed.Client.GetAtAsync($"{Root}/aging");
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(json.GetProperty("message").GetString()));
        Assert.Equal("EUR", data.GetProperty("currency").GetString());
        Assert.Equal(["EUR"], data.GetProperty("available_currencies").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(BucketKeys, data.GetProperty("buckets").EnumerateArray().Select(b => b.GetProperty("key").GetString()));
        var totals = data.GetProperty("totals");
        Assert.Equal(("122.00", "0.00", "122.00", "0.00", "122.00", "0.00"), (totals.GetProperty("current").GetString(), totals.GetProperty("1_30").GetString(), totals.GetProperty("31_60").GetString(), totals.GetProperty("61_90").GetString(), totals.GetProperty("91_120").GetString(), totals.GetProperty("121_plus").GetString()));
        Assert.Equal((366m, 244m, 122m), (data.GetProperty("total_open").AsDecimal(), data.GetProperty("total_overdue").AsDecimal(), data.GetProperty("over_90").AsDecimal()));
        Assert.Equal(["Acme", "Beta"], data.GetProperty("customers").EnumerateArray().Select(c => c.GetProperty("customer_name").GetString()).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Aging_CanBeRestrictedToACustomerAndToACurrency()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaAgingFilter");

        var beta = await seed.Client.GetDataAsync($"{Root}/aging?customer_id={seed.Beta}");
        var chf = await seed.Client.GetDataAsync($"{Root}/aging?currency=chf");

        Assert.Equal(122m, beta.GetProperty("total_open").AsDecimal());
        Assert.Equal(seed.Beta.ToString(), Assert.Single(beta.GetProperty("customers").EnumerateArray()).GetProperty("customer_id").GetString());
        Assert.Equal(("CHF", 0m), (chf.GetProperty("currency").GetString(), chf.GetProperty("total_open").AsDecimal()));
        Assert.Equal(0, chf.GetProperty("customers").GetArrayLength());
    }

    [Fact]
    public async Task Aging_RejectsAnUnknownCustomerAndABadCurrency()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaAgingBad");

        using var unknown = await seed.Client.GetAtAsync($"{Root}/aging?customer_id={Guid.NewGuid()}");
        using var malformed = await seed.Client.GetAtAsync($"{Root}/aging?customer_id=abc");
        using var currency = await seed.Client.GetAtAsync($"{Root}/aging?currency=EURO");

        foreach (var (response, field) in new[] { (unknown, "customer_id"), (malformed, "customer_id"), (currency, "currency") })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError(field));
        }
    }

    [Fact]
    public async Task Dso_DividesTheReceivablesByTheCreditSalesOfThePeriod()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaDso");

        var ninety = await seed.Client.GetDataAsync($"{Root}/dso");
        var thirty = await seed.Client.GetDataAsync($"{Root}/dso?period_days=30");
        var beta = await seed.Client.GetDataAsync($"{Root}/dso?customer_id={seed.Beta}");

        Assert.Equal((90, "EUR", 366m, 244m, "135.00"), (ninety.GetProperty("period_days").GetInt32(), ninety.GetProperty("currency").GetString(), ninety.GetProperty("receivables").AsDecimal(), ninety.GetProperty("credit_sales").AsDecimal(), ninety.GetProperty("dso").GetString()));
        Assert.Equal((30, 122m, "90.00"), (thirty.GetProperty("period_days").GetInt32(), thirty.GetProperty("credit_sales").AsDecimal(), thirty.GetProperty("dso").GetString()));
        Assert.Equal((122m, 0m, JsonValueKind.Null), (beta.GetProperty("receivables").AsDecimal(), beta.GetProperty("credit_sales").AsDecimal(), beta.GetProperty("dso").ValueKind));
    }

    [Theory]
    [InlineData("period_days=0", "period_days")]
    [InlineData("period_days=3661", "period_days")]
    [InlineData("period_days=abc", "period_days")]
    [InlineData("currency=EU", "currency")]
    [InlineData("customer_id=00000000-0000-0000-0000-000000000001", "customer_id")]
    public async Task Dso_RejectsInvalidParameters(string query, string field)
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaDsoBad");

        using var response = await seed.Client.GetAtAsync($"{Root}/dso?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task Provision_AppliesTheDefaultRatesToTheBuckets()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaProvision");

        var data = await seed.Client.GetDataAsync($"{Root}/provision");

        var lines = data.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(BucketKeys, lines.Select(l => l.GetProperty("key").GetString()));
        Assert.Equal(["0.50", "1.00", "5.00", "10.00", "25.00", "50.00"], lines.Select(l => l.GetProperty("rate_percent").GetString()));
        Assert.Equal(["0.61", "0.00", "6.10", "0.00", "30.50", "0.00"], lines.Select(l => l.GetProperty("provision").GetString()));
        Assert.All(lines, l => Assert.True(l.GetProperty("is_default_rate").GetBoolean()));
        Assert.Equal((0, 0), (lines[0].GetProperty("from").GetInt32(), lines[0].GetProperty("to").GetInt32()));
        Assert.Equal(JsonValueKind.Null, lines[5].GetProperty("to").ValueKind);
        Assert.Equal(("366.00", "37.21", "328.79"), (data.GetProperty("total_open").GetString(), data.GetProperty("total_provision").GetString(), data.GetProperty("net_realizable_value").GetString()));
    }

    [Fact]
    public async Task Provision_CanBeRestrictedToACustomer()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaProvisionFilter");

        var beta = await seed.Client.GetDataAsync($"{Root}/provision?customer_id={seed.Beta}");

        Assert.Equal(("122.00", "30.50"), (beta.GetProperty("total_open").GetString(), beta.GetProperty("total_provision").GetString()));
    }

    [Fact]
    public async Task SaveRates_StoresThemAndTheProvisionUsesThem()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRates");

        using var first = await seed.Client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["31_60"] = 10, ["91_120"] = "20.5", ["unknown"] = 99 } });
        var stored = (await first.ReadJsonAsync()).GetProperty("data");
        var provision = await seed.Client.GetDataAsync($"{Root}/provision");
        using var second = await seed.Client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["31_60"] = 0 } });
        var updated = (await second.ReadJsonAsync()).GetProperty("data");
        var after = await seed.Client.GetDataAsync($"{Root}/provision");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(("10.00", "20.50"), (stored.GetProperty("31_60").GetString(), stored.GetProperty("91_120").GetString()));
        Assert.False(stored.TryGetProperty("unknown", out _));
        Assert.Equal("37.82", provision.GetProperty("total_provision").GetString());
        var line = provision.GetProperty("lines").EnumerateArray().Single(l => string.Equals(l.GetProperty("key").GetString(), "31_60", StringComparison.Ordinal));
        Assert.Equal(("10.00", "12.20", false), (line.GetProperty("rate_percent").GetString(), line.GetProperty("provision").GetString(), line.GetProperty("is_default_rate").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(("0.00", "20.50"), (updated.GetProperty("31_60").GetString(), updated.GetProperty("91_120").GetString()));
        Assert.Equal("25.62", after.GetProperty("total_provision").GetString());
    }

    [Theory]
    [InlineData("{}", "rates")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":null}", "rates")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":{}}", "rates")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":\"text\"}", "rates")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":{\"31_60\":101}}", "rates.31_60")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":{\"current\":-0.5}}", "rates.current")]
    [InlineData(/*lang=json,strict*/ "{\"rates\":{\"31_60\":\"abc\"}}", "rates.31_60")]
    public async Task SaveRates_RejectsInvalidBodies(string body, string field)
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRatesBad");
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        using var response = await seed.Client.PutAsync(new Uri($"{Root}/provision/rates", UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task SaveRates_WithOnlyUnknownKeys_StoresNothing()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRatesUnknown");

        using var response = await seed.Client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["zzz"] = 5 } });
        var provision = await seed.Client.GetDataAsync($"{Root}/provision");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Object, (await response.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.All(provision.GetProperty("lines").EnumerateArray(), l => Assert.True(l.GetProperty("is_default_rate").GetBoolean()));
    }

    [Fact]
    public async Task Post_BooksTheAdjustmentOnceAndListsIt()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaPost");

        using var first = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { });
        var booked = (await first.ReadJsonAsync()).GetProperty("data");
        using var second = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { });
        var unchanged = (await second.ReadJsonAsync()).GetProperty("data");
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.True(booked.GetProperty("posted").GetBoolean());
        Assert.Equal(("37.21", "0.00", "37.21"), (booked.GetProperty("total_provision").GetString(), booked.GetProperty("previous_provision").GetString(), booked.GetProperty("adjustment_amount").GetString()));
        var posting = booked.GetProperty("posting");
        Assert.Equal("EUR", posting.GetProperty("currency").GetString());
        Assert.NotEqual(JsonValueKind.Null, posting.GetProperty("journal_entry_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, posting.GetProperty("created_at").ValueKind);
        Assert.Equal(6, posting.GetProperty("breakdown").GetArrayLength());
        Assert.Equal("current", posting.GetProperty("breakdown")[0].GetProperty("key").GetString());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.False(unchanged.GetProperty("posted").GetBoolean());
        Assert.Equal(("37.21", "37.21", "0.00"), (unchanged.GetProperty("total_provision").GetString(), unchanged.GetProperty("previous_provision").GetString(), unchanged.GetProperty("adjustment_amount").GetString()));
        Assert.Equal(JsonValueKind.Null, unchanged.GetProperty("posting").ValueKind);
        Assert.Equal(posting.Id(), Assert.Single(postings.EnumerateArray()).Id());
    }

    [Fact]
    public async Task Post_AfterTheRatesChange_BooksOnlyTheDifferenceNewestFirst()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaPostDelta");
        using var first = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { });
        using var rates = await seed.Client.PutAsJsonAsync($"{Root}/provision/rates", new { rates = new Dictionary<string, object> { ["31_60"] = 10 } });

        using var second = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { });
        var delta = (await second.ReadJsonAsync()).GetProperty("data");
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(("43.31", "37.21", "6.10"), (delta.GetProperty("total_provision").GetString(), delta.GetProperty("previous_provision").GetString(), delta.GetProperty("adjustment_amount").GetString()));
        Assert.Equal(2, postings.GetArrayLength());
        Assert.Equal(delta.GetProperty("posting").Id(), postings[0].Id());
    }

    [Fact]
    public async Task Post_AsOfADayAndForACurrency()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaPostScope");

        using var chf = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { as_of = Days(0), currency = "chf" });
        var none = (await chf.ReadJsonAsync()).GetProperty("data");
        using var future = await seed.Client.PostAsJsonAsync($"{Root}/provision/post", new { as_of = Days(400) });
        var aged = (await future.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, chf.StatusCode);
        Assert.False(none.GetProperty("posted").GetBoolean());
        Assert.Equal("0.00", none.GetProperty("total_provision").GetString());
        Assert.Equal(HttpStatusCode.Created, future.StatusCode);
        Assert.Equal(Days(400), aged.GetProperty("posting").GetProperty("as_of").GetString());
        Assert.Equal("183.00", aged.GetProperty("total_provision").GetString());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"currency\":\"EU\"}", "currency")]
    [InlineData(/*lang=json,strict*/ "{\"as_of\":\"not-a-date\"}", "as_of")]
    [InlineData(/*lang=json,strict*/ "{\"as_of\":5}", "as_of")]
    public async Task Post_RejectsInvalidBodies(string body, string field)
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaPostBad");
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        using var response = await seed.Client.PostAsync(new Uri($"{Root}/provision/post", UriKind.Relative), content);
        var postings = await seed.Client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
        Assert.Equal(0, postings.GetArrayLength());
    }

    [Fact]
    public async Task Postings_WithoutPostings_IsEmpty()
    {
        var world = await factory.SeedInvoicingWorldAsync("RaPostingsEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var postings = await client.GetDataAsync($"{Root}/provision/postings");

        Assert.Equal(0, postings.GetArrayLength());
    }

    [Fact]
    public async Task Dashboard_SummarizesTheReceivables()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaDashboard");
        await factory.AddCreditLimitAsync(seed.World.Tenant, seed.Acme, 100m);
        await factory.AddCreditOverrideAsync(seed.World.Tenant, seed.Beta);

        var data = await seed.Client.GetDataAsync($"{Root}/dashboard");

        var kpis = data.GetProperty("kpis");
        Assert.Equal(("366.00", "366.00", "244.00", "122.00"), (kpis.GetProperty("total_exposure").GetString(), kpis.GetProperty("total_open").GetString(), kpis.GetProperty("overdue_amount").GetString(), kpis.GetProperty("over_90").GetString()));
        Assert.Equal(("135.00", "37.21", "328.79"), (kpis.GetProperty("dso").GetString(), kpis.GetProperty("bad_debt_provision").GetString(), kpis.GetProperty("net_realizable_value").GetString()));
        Assert.Equal((1, 1), (kpis.GetProperty("blocked_customers").GetInt32(), kpis.GetProperty("active_overrides").GetInt32()));
        Assert.Equal("EUR", data.GetProperty("currency").GetString());
        Assert.Equal("366.00", data.GetProperty("aging").GetProperty("total_open").GetString());
        var blocked = Assert.Single(data.GetProperty("blocked").EnumerateArray());
        Assert.Equal((seed.Acme.ToString(), "244.00", "100.00"), (blocked.GetProperty("customer_id").GetString(), blocked.GetProperty("exposure").GetString(), blocked.GetProperty("limit").GetString()));
        Assert.Equal("The exposure 244.00 exceeds the credit limit 100.00.", blocked.GetProperty("reason").GetString());
    }

    [Fact]
    public async Task Dashboard_InAnotherCurrency_IsEmpty()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaDashboardChf");

        var data = await seed.Client.GetDataAsync($"{Root}/dashboard?currency=chf");

        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal(("0.00", "0.00"), (data.GetProperty("kpis").GetProperty("total_open").GetString(), data.GetProperty("kpis").GetProperty("bad_debt_provision").GetString()));
    }

    [Fact]
    public async Task Dashboard_RejectsABadCurrency()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaDashboardBad");

        using var response = await seed.Client.GetAtAsync($"{Root}/dashboard?currency=EU");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("currency"));
    }

    [Fact]
    public async Task AgingReport_GroupsTheOpenInstallmentsByCustomer()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaReportAging");

        var data = await seed.Client.GetDataAsync($"{ReportsRoot}/receivables-aging");

        var customers = data.GetProperty("customers").EnumerateArray().ToList();
        Assert.Equal(["Acme", "Beta"], customers.Select(c => c.GetProperty("customer_name").GetString()));
        var acme = customers[0];
        Assert.Equal(("EUR", "122.00", "122.00", "244.00"), (acme.GetProperty("currency").GetString(), acme.GetProperty("current").GetString(), acme.GetProperty("days_31_60").GetString(), acme.GetProperty("total_open").GetString()));
        Assert.Equal(("0.00", "0.00", "0.00"), (acme.GetProperty("days_1_30").GetString(), acme.GetProperty("days_61_90").GetString(), acme.GetProperty("over_90").GetString()));
        Assert.Equal(2, acme.GetProperty("documents").GetArrayLength());
        var late = acme.GetProperty("documents").EnumerateArray().Single(d => string.Equals(d.GetProperty("bucket").GetString(), "days_31_60", StringComparison.Ordinal));
        Assert.Equal((1, "122.00", Days(-45)), (late.GetProperty("installment").GetInt32(), late.GetProperty("open_amount").GetString(), late.GetProperty("due_date").GetString()));
        Assert.InRange(late.GetProperty("days_past_due").GetInt32(), 44, 46);
        var beta = customers[1];
        Assert.Equal(("122.00", "over_90"), (beta.GetProperty("over_90").GetString(), beta.GetProperty("documents")[0].GetProperty("bucket").GetString()));
        var total = Assert.Single(data.GetProperty("totals").EnumerateArray());
        Assert.Equal(("EUR", "122.00", "122.00", "122.00", "366.00"), (total.GetProperty("currency").GetString(), total.GetProperty("current").GetString(), total.GetProperty("days_31_60").GetString(), total.GetProperty("over_90").GetString(), total.GetProperty("total_open").GetString()));
    }

    [Fact]
    public async Task AgingReport_AsOfAnEarlierDayAndForACustomer()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaReportAsOf");

        var earlier = await seed.Client.GetDataAsync($"{ReportsRoot}/receivables-aging?as_of={Days(-110)}");
        var none = await seed.Client.GetDataAsync($"{ReportsRoot}/receivables-aging?as_of={Days(-150)}");
        var acme = await seed.Client.GetDataAsync($"{ReportsRoot}/receivables-aging?customer_id={seed.Acme}");

        Assert.Equal(Days(-110), earlier.GetProperty("as_of").GetString());
        var beta = Assert.Single(earlier.GetProperty("customers").EnumerateArray());
        Assert.Equal(("Beta", "122.00"), (beta.GetProperty("customer_name").GetString(), beta.GetProperty("current").GetString()));
        Assert.Equal(0, none.GetProperty("customers").GetArrayLength());
        Assert.Equal(0, none.GetProperty("totals").GetArrayLength());
        Assert.Equal(seed.Acme.ToString(), Assert.Single(acme.GetProperty("customers").EnumerateArray()).GetProperty("customer_id").GetString());
    }

    [Theory]
    [InlineData("as_of=31/12/2026", "as_of")]
    [InlineData("as_of=nope", "as_of")]
    [InlineData("customer_id=00000000-0000-0000-0000-000000000001", "customer_id")]
    public async Task AgingReport_RejectsInvalidParameters(string query, string field)
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaReportBad");

        using var response = await seed.Client.GetAtAsync($"{ReportsRoot}/receivables-aging?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task SalesRegister_ListsThePostedInvoicesOfThePeriod()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRegister");

        var data = await seed.Client.GetDataAsync($"{ReportsRoot}/sales-register?from={Days(-200)}&to={Days(1)}");

        Assert.Equal((Days(-200), Days(1)), (data.GetProperty("from").GetString(), data.GetProperty("to").GetString()));
        var rows = data.GetProperty("documents").EnumerateArray().ToList();
        Assert.Equal(["Beta", "Acme", "Acme"], rows.Select(r => r.GetProperty("customer_name").GetString()));
        Assert.Equal([Days(-120), Days(-60), Days(-20)], rows.Select(r => r.GetProperty("date").GetString()));
        Assert.All(rows, r =>
        {
            Assert.Equal(("TD01", "EUR", "1.000000"), (r.GetProperty("document_type").GetString(), r.GetProperty("currency").GetString(), r.GetProperty("exchange_rate").GetString()));
            Assert.Equal(("100.00", "22.00", "122.00"), (r.GetProperty("total_net").GetString(), r.GetProperty("total_tax").GetString(), r.GetProperty("total_gross").GetString()));
            // Issuing an invoice books it, so the register reads its VAT from the entry
            Assert.Equal(JsonValueKind.String, r.GetProperty("journal_entry_id").ValueKind);
            var vat = Assert.Single(r.GetProperty("vat").EnumerateArray());
            Assert.Equal(("22.00", "100.00", "22.00"), (vat.GetProperty("rate").GetString(), vat.GetProperty("taxable").GetString(), vat.GetProperty("tax").GetString()));
        });
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("customer_vat_number").ValueKind);
        Assert.Equal("CHE123456789", rows[1].GetProperty("customer_vat_number").GetString());
        Assert.Equal(seed.Acme.ToString(), rows[1].GetProperty("customer_id").GetString());
        var total = Assert.Single(data.GetProperty("totals").EnumerateArray());
        Assert.Equal(("EUR", 3, "300.00", "66.00", "366.00"), (total.GetProperty("currency").GetString(), total.GetProperty("documents").GetInt32(), total.GetProperty("total_net").GetString(), total.GetProperty("total_tax").GetString(), total.GetProperty("total_gross").GetString()));
    }

    [Fact]
    public async Task SalesRegister_FiltersByPeriodAndDocumentType()
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRegisterFilter");

        var period = await seed.Client.GetDataAsync($"{ReportsRoot}/sales-register?from={Days(-70)}&to={Days(-10)}");
        var invoices = await seed.Client.GetDataAsync($"{ReportsRoot}/sales-register?from={Days(-200)}&to={Days(1)}&document_type=TD01");
        var notes = await seed.Client.GetDataAsync($"{ReportsRoot}/sales-register?from={Days(-200)}&to={Days(1)}&document_type=TD04");

        Assert.Equal(2, period.GetProperty("documents").GetArrayLength());
        Assert.Equal(3, invoices.GetProperty("documents").GetArrayLength());
        Assert.Equal(0, notes.GetProperty("documents").GetArrayLength());
        Assert.Equal(0, notes.GetProperty("totals").GetArrayLength());
    }

    [Theory]
    [InlineData("", "from")]
    [InlineData("to=2026-01-31", "from")]
    [InlineData("from=2026-01-31", "to")]
    [InlineData("from=nope&to=2026-01-31", "from")]
    [InlineData("from=2026-01-31&to=2026-01-30", "to")]
    [InlineData("from=2026-01-01&to=2027-01-02", "to")]
    [InlineData("from=2026-01-01&to=2026-01-31&document_type=TD99", "document_type")]
    public async Task SalesRegister_RejectsInvalidParameters(string query, string field)
    {
        using var seed = await ReceivablesAnalyticsWorld.SeedAsync(factory, "RaRegisterBad");

        using var response = await seed.Client.GetAtAsync($"{ReportsRoot}/sales-register?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }
}
