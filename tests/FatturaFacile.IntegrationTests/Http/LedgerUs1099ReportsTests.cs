// <copyright file="LedgerUs1099ReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.Us1099TestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUs1099ReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Summary_TotalsTheYearPerRecipientAndBox()
    {
        using var world = await factory.SeedVatWorldAsync("U9Summary");
        var acme = (await world.Client.CreateRecipientAsync(RecipientBody("Acme"))).Id();
        var exempt = (await world.Client.CreateRecipientAsync(new { name = "Exempt", is_exempt = true })).Id();
        _ = await world.Client.CreatePaymentAsync(PaymentBody(acme, "2026-01-10", 400m));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(acme, "2026-02-10", 250m));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(acme, "2026-03-10", 9.99m, "1099-MISC", "2"));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(acme, "2025-03-10", 5000m));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(exempt, "2026-03-10", 1000m));

        var summary = await world.Client.ReadDataAsync(Us1099SummaryRoot + "?year=2026");

        var recipients = summary.GetProperty("recipients");
        var first = recipients[0];
        Assert.Equal((2026, "USD"), (summary.GetProperty("year").GetInt32(), summary.GetProperty("currency").GetString()));
        Assert.Equal(["Acme", "Exempt"], recipients.EnumerateArray().Select(r => r.GetProperty("name").GetString()!));
        Assert.Equal(("6789", 3, "659.99", true, false, false), (first.GetProperty("tin_last4").GetString(), first.GetProperty("payments_count").GetInt32(), first.GetProperty("total_amount").GetString(), first.GetProperty("reportable").GetBoolean(), first.GetProperty("missing_tin").GetBoolean(), first.GetProperty("missing_w9").GetBoolean()));
        Assert.Equal(
            [("1099-MISC", "2", "9.99", false), ("1099-NEC", "1", "650.00", true)],
            first.GetProperty("boxes").EnumerateArray().Select(b => (b.GetProperty("form_type").GetString()!, b.GetProperty("box").GetString()!, b.GetProperty("amount").GetString()!, b.GetProperty("reportable").GetBoolean())));
        Assert.Equal((false, true, true), (recipients[1].GetProperty("reportable").GetBoolean(), recipients[1].GetProperty("is_exempt").GetBoolean(), recipients[1].GetProperty("missing_tin").GetBoolean()));
        var form = Assert.Single(summary.GetProperty("forms").EnumerateArray());
        Assert.Equal(("1099-NEC", 1, "650.00"), (form.GetProperty("form_type").GetString(), form.GetProperty("recipients_count").GetInt32(), form.GetProperty("amount").GetString()));
        var totals = summary.GetProperty("totals");
        Assert.Equal((2, 1, 4, "1659.99", "650.00"), (totals.GetProperty("recipients_count").GetInt32(), totals.GetProperty("reportable_recipients_count").GetInt32(), totals.GetProperty("payments_count").GetInt32(), totals.GetProperty("total_amount").GetString(), totals.GetProperty("reportable_amount").GetString()));
    }

    [Fact]
    public async Task Summary_OfAnEmptyYearIsEmpty()
    {
        using var world = await factory.SeedVatWorldAsync("U9SummaryEmpty");

        var summary = await world.Client.ReadDataAsync(Us1099SummaryRoot + "?year=2030");

        Assert.Equal(0, summary.GetProperty("recipients").GetArrayLength());
        Assert.Equal("0.00", summary.GetProperty("totals").GetProperty("total_amount").GetString());
    }

    [Fact]
    public async Task Summary_RejectsAMissingOrBadYearWith422()
    {
        using var world = await factory.SeedVatWorldAsync("U9SummaryInvalid");

        using var missing = await world.Client.GetAtAsync(Us1099SummaryRoot);
        using var early = await world.Client.GetAtAsync(Us1099SummaryRoot + "?year=1999");
        using var late = await world.Client.GetAtAsync(Us1099SummaryRoot + "?year=2101");
        using var text = await world.Client.GetAtAsync(Us1099SummaryRoot + "?year=abc");

        Assert.All(new[] { missing, early, late, text }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["year"], await Us1099ErrorKeysAsync(missing));
    }

    [Fact]
    public async Task Summary_OnlyCountsTheDataOfTheTenant()
    {
        using var world = await factory.SeedVatWorldAsync("U9SummaryIsolation");
        using var other = await factory.SeedVatWorldAsync("U9SummaryIsolationOther");
        var theirs = (await other.Client.CreateRecipientAsync(RecipientBody())).Id();
        _ = await other.Client.CreatePaymentAsync(PaymentBody(theirs));

        var summary = await world.Client.ReadDataAsync(Us1099SummaryRoot + "?year=2026");

        Assert.Equal(0, summary.GetProperty("totals").GetProperty("payments_count").GetInt32());
    }

    [Fact]
    public async Task SupplierPayments_ListThePaymentsThatAreNotReportedYet()
    {
        using var world = await factory.SeedVatWorldAsync("U9SupplierList");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var older = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 1, 5), 100m, "FT-OLD");
        var newer = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 6, 5), 200m, "FT-NEW");
        var reported = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 3, 5), 300m, "FT-DONE");
        _ = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 5), 5m, "FT-FEE", type: "bank_fee");
        _ = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2025, 4, 5), 7m, "FT-LAST");
        _ = await world.Client.CreatePaymentAsync(new { recipient_id = recipient, supplier_payment_id = reported, form_type = "1099-NEC", box = "1" });

        var all = await world.Client.ReadDataAsync(Us1099SupplierPaymentsRoot);
        var thisYear = await world.Client.ReadDataAsync(Us1099SupplierPaymentsRoot + "?year=2026");

        Assert.Equal([newer.ToString(), older.ToString()], thisYear.EnumerateArray().Select(p => p.Id()));
        Assert.Equal(["FT-NEW", "FT-OLD"], thisYear.EnumerateArray().Select(p => p.GetProperty("invoice_number").GetString()!));
        Assert.Equal(("2026-06-05", "200.00", "USD"), (thisYear[0].GetProperty("paid_at").GetString(), thisYear[0].GetProperty("amount").GetString(), thisYear[0].GetProperty("currency").GetString()));
        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(JsonValueKind.String, thisYear[0].GetProperty("passive_invoice_id").ValueKind);
    }

    [Fact]
    public async Task SupplierPayments_RejectABadYearAndHideTheDataOfOtherTenants()
    {
        using var world = await factory.SeedVatWorldAsync("U9SupplierInvalid");
        using var other = await factory.SeedVatWorldAsync("U9SupplierInvalidOther");
        _ = await factory.AddSupplierPaymentAsync(other.World.Tenant, new DateOnly(2026, 1, 5), 100m);

        using var bad = await world.Client.GetAtAsync(Us1099SupplierPaymentsRoot + "?year=1900");
        var own = await world.Client.ReadDataAsync(Us1099SupplierPaymentsRoot);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.Equal(["year"], await Us1099ErrorKeysAsync(bad));
        Assert.Equal(0, own.GetArrayLength());
    }
}
