// <copyright file="RebateSettlementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The settlement of the open accruals of an agreement (a credit note to the customer, a claim on the supplier), the list of the
/// settlements, the dashboard, and the access and isolation rules.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateSettlementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/rebates";

    private static readonly DateOnly Start = new(RebatesTestSupport.Today.Year - 1, 1, 1);

    private static readonly DateOnly End = new(RebatesTestSupport.Today.Year + 1, 12, 31);

    [Fact]
    public async Task Settle_IssuesACreditNoteToTheCustomer_SettlesTheAccruals_AndTheCreditNoteIsNotVolume()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbSettle");
        var customer = await factory.AddContactAsync(world.Tenant, "Settle SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("SET-1", customer, "sales", Start, End);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(9), 12000m);
        using var calculated = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/calculate", new { as_of = End.Day() });
        using var noRate = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { });
        using var badRate = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { tax_rate = 150, settled_on = "soon", notes = new string('n', 2001) });

        using var settled = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { tax_rate = 22, notes = "Year end rebate" });
        using var nothing = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { tax_rate = 22 });
        using var again = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/calculate", new { as_of = End.Day() });
        using var accruals = await client.GetAtAsync($"{Root}/agreements/{agreement}/accruals");
        using var shown = await client.GetAtAsync($"{Root}/agreements/{agreement}");

        Assert.Equal(240m, (await calculated.ReportDataAsync()).Money("delta"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        (await noRate.ReadJsonAsync()).AssertErrors("tax_rate");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRate.StatusCode);
        (await badRate.ReadJsonAsync()).AssertErrors("tax_rate", "settled_on", "notes");
        Assert.Equal(HttpStatusCode.Created, settled.StatusCode);
        var settlement = await settled.ReportDataAsync();
        Assert.Equal((240m, "EUR", "credit_note_draft", "settled", "Year end rebate"), (settlement.Money("amount"), settlement.GetProperty("currency").GetString(), settlement.GetProperty("settlement_type").GetString(), settlement.GetProperty("status").GetString(), settlement.GetProperty("notes").GetString()));
        Assert.Equal(("SET-1", "sales"), (settlement.GetProperty("agreement").GetProperty("code").GetString(), settlement.GetProperty("agreement").GetProperty("direction").GetString()));
        var creditNote = settlement.GetProperty("credit_note_id").GetGuid();
        Assert.Equal(creditNote, settlement.GetProperty("document_id").GetGuid());
        var settledAccrual = Assert.Single(settlement.GetProperty("accruals").EnumerateArray());
        Assert.Equal(("settled", settlement.GetProperty("id").GetString()), (settledAccrual.GetProperty("status").GetString(), settledAccrual.GetProperty("settlement_id").GetString()));
        var document = await factory.InGlobalScopeAsync(async ctx => await ctx.Invoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == creditNote));
        Assert.Equal((InvoiceTypes.CreditNote, customer, 240m), (document!.InvoiceType, document.ContactId, document.TotalNet));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        (await nothing.ReadJsonAsync()).AssertErrors("agreement");
        var recalculated = await again.ReportDataAsync();
        Assert.Equal((12000m, 0m, JsonValueKind.Null), (recalculated.Money("base_amount"), recalculated.Money("delta"), recalculated.GetProperty("accrual").ValueKind));
        Assert.Equal("settled", Assert.Single((await accruals.ReportDataAsync()).EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(0m, (await shown.ReportDataAsync()).Money("open_rebate"));
    }

    [Fact]
    public async Task Settle_OfASupplierAgreement_RecordsTheClaim_EvenAfterClosing_AndSettlesItsContributions()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbClaim");
        var supplier = await factory.AddContactAsync(world.Tenant, "Claim Supplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        var agreement = await client.CreateActiveAgreementAsync("CLM-1", supplier, "purchase", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        using var plan = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/contributions", new { kind = "co_marketing", description = "Campaign", amount = 10, due_on = "2026-02-15" });
        using var calculated = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/calculate", new { as_of = "2026-03-31" });
        using var closed = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/close", new { });

        using var settled = await client.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { settled_on = "2026-04-15", notes = "Claim" });
        using var contributions = await client.GetAtAsync($"{Root}/agreements/{agreement}/contributions");
        using var progress = await client.GetAtAsync($"{Root}/agreements/{agreement}/progress?as_of=2026-12-31");
        using var unknown = await client.PostAsJsonAsync($"{Root}/agreements/{Guid.NewGuid()}/settle", new { });

        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(20m, (await calculated.ReportDataAsync()).Money("delta"));
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, settled.StatusCode);
        var claim = await settled.ReportDataAsync();
        Assert.Equal((20m, "supplier_claim", JsonValueKind.Null, "2026-04-15"), (claim.Money("amount"), claim.GetProperty("settlement_type").GetString(), claim.GetProperty("credit_note_id").ValueKind, claim.GetProperty("settled_on").GetString()));
        Assert.Equal("settled", (await contributions.ReportDataAsync())[0].GetProperty("status").GetString());
        var position = await progress.ReportDataAsync();
        Assert.Equal((20m, 20m, 10m), (position.Money("accrued_rebate"), position.Money("settled_rebate"), position.GetProperty("contributions").Money("settled")));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Settlements_AreListedWithTheirAgreement_AndTheDashboardTotalsTheModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbDash");
        var customer = await factory.AddContactAsync(world.Tenant, "Dash Customer");
        var supplier = await factory.AddContactAsync(world.Tenant, "Dash Supplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sales = await client.CreateActiveAgreementAsync("DSH-S", customer, "sales", Start, RebatesTestSupport.Today.AddDays(10), Flat(1));
        var purchase = await client.CreateActiveAgreementAsync("DSH-P", supplier, "purchase", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), Flat(5));
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(9), 12000m);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });
        using var accrueSales = await client.PostAsJsonAsync($"{Root}/agreements/{sales}/calculate", new { });
        using var run = await client.PostAsJsonAsync($"{Root}/agreements/{purchase}/accrual-runs", new { period_end = "2026-03-31" });
        using var before = await client.GetAtAsync($"{Root}/dashboard");
        using var settle = await client.PostAsJsonAsync($"{Root}/agreements/{purchase}/settle", new { });

        using var after = await client.GetAtAsync($"{Root}/dashboard");
        using var all = await client.GetAtAsync($"{Root}/settlements");
        using var filtered = await client.GetAtAsync($"{Root}/settlements?agreement_id={purchase}");
        using var other = await client.GetAtAsync($"{Root}/settlements?agreement_id={sales}");
        using var values = await client.GetAtAsync($"{Root}/settlements?grid_values=status");
        using var invalid = await client.GetAtAsync($"{Root}/settlements?agreement_id=nope");

        Assert.Equal(HttpStatusCode.OK, accrueSales.StatusCode);
        Assert.Equal(HttpStatusCode.Created, run.StatusCode);
        var open = await before.ReportDataAsync();
        Assert.Equal((120m, 50m, 0m), (open.GetProperty("accrued_open").Money("sales"), open.GetProperty("accrued_open").Money("purchase"), open.GetProperty("settled").Money("purchase")));
        Assert.Equal(HttpStatusCode.Created, settle.StatusCode);
        var totals = await after.ReportDataAsync();
        Assert.Equal((120m, 0m, 50m, 0m), (totals.GetProperty("accrued_open").Money("sales"), totals.GetProperty("accrued_open").Money("purchase"), totals.GetProperty("settled").Money("purchase"), totals.GetProperty("settled").Money("sales")));
        Assert.Equal((2, 2), (totals.GetProperty("agreements").GetProperty("total").GetInt32(), totals.GetProperty("agreements").GetProperty("by_status").GetProperty("active").GetInt32()));
        Assert.Equal((0, 0, 0), (totals.GetProperty("promotions").GetProperty("active").GetInt32(), totals.GetProperty("promotions").GetProperty("scheduled").GetInt32(), totals.GetProperty("promotions").GetProperty("expired").GetInt32()));
        Assert.Contains(totals.GetProperty("ending_agreements").EnumerateArray(), a => string.Equals(a.GetProperty("code").GetString(), "DSH-S", StringComparison.Ordinal));
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var row = Assert.Single(rows);
        Assert.Equal(("DSH-P", "supplier_claim", 50m), (row.GetProperty("agreement").GetProperty("code").GetString(), row.GetProperty("settlement_type").GetString(), row.Money("amount")));
        Assert.Single((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("agreement_id");
    }

    [Fact]
    public async Task Settlements_AndTheDashboard_AreReadableByMembers_ButSettlingNeedsAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbSetAccess");
        var other = await factory.SeedInvoicingWorldAsync("RbSetOther");
        var customer = await factory.AddContactAsync(world.Tenant, "Access SA");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbSetDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var agreement = await client.CreateActiveAgreementAsync("SAC-1", customer, "sales", Start, End);

        using var readerDashboard = await reader.GetAtAsync($"{Root}/dashboard");
        using var readerSettlements = await reader.GetAtAsync($"{Root}/settlements");
        using var readerSettle = await reader.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { tax_rate = 22 });
        using var deniedDashboard = await denied.GetAtAsync($"{Root}/dashboard");
        using var deniedSettlements = await denied.GetAtAsync($"{Root}/settlements");
        using var anonymousDashboard = await anonymous.GetAtAsync($"{Root}/dashboard");
        using var foreignDashboard = await foreign.GetAtAsync($"{Root}/dashboard");
        using var foreignSettle = await foreign.PostAsJsonAsync($"{Root}/agreements/{agreement}/settle", new { tax_rate = 22 });

        Assert.Equal(HttpStatusCode.OK, readerDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerSettlements.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSettle.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedSettlements.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousDashboard.StatusCode);
        Assert.Equal(0, (await foreignDashboard.ReportDataAsync()).GetProperty("agreements").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, foreignSettle.StatusCode);
    }

    private static Dictionary<string, object?> Flat(decimal rate) =>
        new(StringComparer.Ordinal) { ["tiers"] = new object[] { new { threshold_amount = 0, rate_percent = rate } } };
}
