// <copyright file="RebateAccrualsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The calculation of the rebate of an agreement from the invoiced volume, its accruals, its live progress, and the access and isolation
/// rules of those routes.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateAccrualsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly DateOnly Start = new(RebatesTestSupport.Today.Year - 1, 1, 1);

    private static readonly DateOnly End = new(RebatesTestSupport.Today.Year + 1, 12, 31);

    [Fact]
    public async Task Calculate_AccruesTheRebateOfTheInvoicedVolume_AndRepeatingItIsHarmless()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbCalc");
        var customer = await factory.AddContactAsync(world.Tenant, "Calc SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("CALC-1", customer, "sales", Start, End);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(9), 12000m);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(40), 2000m, type: InvoiceTypes.CreditNote);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(-1), 5000m);
        var body = new { as_of = End.Day() };

        using var first = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", body);
        using var again = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", body);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(60), 5000m);
        using var more = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", body);
        using var accruals = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/accruals");
        using var shown = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var calculation = await first.ReportDataAsync();
        Assert.Equal((10000m, 200m, 0m, 200m), (calculation.Money("base_amount"), calculation.Money("cumulative_rebate"), calculation.Money("previously_accrued"), calculation.Money("delta")));
        var accrual = calculation.GetProperty("accrual");
        Assert.Equal(("accrued", 200m, 2m, End.Day()), (accrual.GetProperty("status").GetString(), accrual.Money("rebate_amount"), accrual.Money("applied_rate_percent"), accrual.GetProperty("as_of").GetString()));
        var repeat = await again.ReportDataAsync();
        Assert.Equal(JsonValueKind.Null, repeat.GetProperty("accrual").ValueKind);
        Assert.Equal((200m, 0m), (repeat.Money("previously_accrued"), repeat.Money("delta")));
        var gained = await more.ReportDataAsync();
        Assert.Equal((15000m, 300m, 200m, 100m), (gained.Money("base_amount"), gained.Money("cumulative_rebate"), gained.Money("previously_accrued"), gained.Money("delta")));
        var listed = (await accruals.ReportDataAsync()).EnumerateArray().Select(a => a.Money("rebate_amount")).Order().ToArray();
        Assert.Equal([100m, 200m], listed);
        Assert.Equal(300m, (await shown.ReportDataAsync()).Money("open_rebate"));
    }

    [Fact]
    public async Task Calculate_RefusesADraft_ADateOutsideThePeriod_AndUnknownAgreements()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbCalcBad");
        var customer = await factory.AddContactAsync(world.Tenant, "Bad SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var active = await client.CreateActiveAgreementAsync("BAD-1", customer, "sales", Start, End);
        using var draft = await client.PostAsJsonAsync(RebatesTestSupport.Agreements, new { code = "BAD-2", name = "Draft", direction = "sales", contact_id = customer, starts_on = Start.Day(), ends_on = End.Day(), tiers = new[] { new { threshold_amount = 0, rate_percent = 1 } } });
        var draftId = (await draft.ReportDataAsync()).GetProperty("id").GetString();

        using var notActive = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{draftId}/calculate", new { as_of = End.Day() });
        using var outside = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{active}/calculate", new { as_of = End.AddDays(1).Day() });
        using var before = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{active}/calculate", new { as_of = Start.AddDays(-1).Day() });
        using var typed = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{active}/calculate", new { as_of = "soon" });
        using var unknown = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{Guid.NewGuid()}/calculate", new { });
        using var noBody = await client.PostAsync(new Uri($"{RebatesTestSupport.Agreements}/{active}/calculate", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notActive.StatusCode);
        (await notActive.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, outside.StatusCode);
        (await outside.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, before.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
    }

    [Fact]
    public async Task Calculate_OfAFixedBonus_EarnsTheBonusOnceTheTargetIsReached_WithTheContributionsDue()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbBonus");
        var supplier = await factory.AddContactAsync(world.Tenant, "Bonus Supplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var extra = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["rebate_type"] = "fixed_bonus",
            ["fixed_bonus_target"] = 800,
            ["fixed_bonus_amount"] = 50,
        };
        var agreement = await client.CreateActiveAgreementAsync("BON-1", supplier, "purchase", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), extra);
        using var plan = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/contributions", new { kind = "listing", description = "Listing fee", amount = 25, due_on = "2026-05-01" });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-1", Net = 1000m });

        using var below = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", new { as_of = "2026-04-30" });
        using var reached = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", new { as_of = "2026-06-30" });
        using var contributions = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/contributions");
        var planned = (await contributions.ReportDataAsync()).EnumerateArray().ToArray();
        using var locked = await client.PutAsJsonAsync($"/api/v1/rebates/contributions/{planned[0].GetProperty("id").GetString()}", new { amount = 30 });
        using var progress = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress?as_of=2026-06-30");

        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        var first = await below.ReportDataAsync();
        Assert.Equal((1000m, 50m, 50m), (first.Money("base_amount"), first.Money("cumulative_rebate"), first.Money("delta")));
        var second = await reached.ReportDataAsync();
        Assert.Equal((75m, 25m), (second.Money("cumulative_rebate"), second.Money("delta")));
        Assert.Equal(("accrued", second.GetProperty("accrual").GetProperty("id").GetString()), (planned[0].GetProperty("status").GetString(), planned[0].GetProperty("accrual_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        var position = await progress.ReportDataAsync();
        var bonus = position.GetProperty("bonus");
        Assert.Equal((true, 0m, 100m, 800m), (bonus.GetProperty("reached").GetBoolean(), bonus.Money("distance_to_target"), bonus.Money("progress_percent"), bonus.Money("target")));
        Assert.Equal(JsonValueKind.Null, position.GetProperty("tier").ValueKind);
        Assert.Equal((0m, 25m, 0m), (position.GetProperty("contributions").Money("planned"), position.GetProperty("contributions").Money("accrued"), position.GetProperty("contributions").Money("settled")));
    }

    [Fact]
    public async Task Calculate_OfAMarketingContribution_EarnsTheContributionsDue_AndTheIncrementalScaleEarnsPerBand()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbMarketing");
        var supplier = await factory.AddContactAsync(world.Tenant, "Marketing Supplier");
        var customer = await factory.AddContactAsync(world.Tenant, "Incremental Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var marketing = await client.CreateActiveAgreementAsync(
            "MKT-1",
            supplier,
            "purchase",
            Start,
            End,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["rebate_type"] = "marketing_contribution",
                ["contribution"] = new { kind = "marketing", description = "Flyer", amount = 100, due_on = Start.AddDays(10).Day() },
            });
        var incremental = await client.CreateActiveAgreementAsync("INC-1", customer, "sales", Start, End, new Dictionary<string, object?>(StringComparer.Ordinal) { ["tier_mode"] = "incremental" });
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(20), 15000m);

        using var contribution = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{marketing}/calculate", new { as_of = End.Day() });
        using var band = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{incremental}/calculate", new { as_of = End.Day() });

        Assert.Equal(100m, (await contribution.ReportDataAsync()).Money("cumulative_rebate"));
        Assert.Equal(200m, (await band.ReportDataAsync()).Money("cumulative_rebate"));
    }

    [Fact]
    public async Task Calculate_OfASupplierContract_CountsOnlyTheInvoicesOfItsOrders()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbContract");
        var supplier = await factory.AddContactAsync(world.Tenant, "Contract Supplier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contract = await factory.InGlobalScopeAsync(async ctx =>
        {
            var profile = new Supplier(supplier, "S-" + Guid.NewGuid().ToString("N")[..8], "Contract Supplier");
            profile.AssignTenant(world.Tenant);
            _ = ctx.Set<Supplier>().Add(profile);
            var created = new SupplierContract(supplier, "C-" + Guid.NewGuid().ToString("N")[..8], "Master", SupplierContractTypes.Framework, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
            created.AssignTenant(world.Tenant);
            _ = ctx.Set<SupplierContract>().Add(created);
            _ = await ctx.SaveChangesAsync();
            return created.Id;
        });
        var order = await factory.AddOrderAsync(world.Tenant, supplier, "PO-RB-1");
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var purchase = await ctx.PurchaseOrders.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == order.Id);
            purchase!.LinkSources(contract, purchaseRequisitionId: null);
            return await ctx.SaveChangesAsync();
        });
        var linked = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-LINK", Net = 1000m });
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, supplier, new PassiveInvoiceSeed { Number = "P-FREE", Net = 4000m });
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = await ctx.PassiveInvoices.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == linked.Id);
            invoice!.LinkPurchaseOrder(order.Id);
            return await ctx.SaveChangesAsync();
        });
        var agreement = await client.CreateActiveAgreementAsync(
            "CTR-1",
            supplier,
            "purchase",
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 12, 31),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["supplier_contract_id"] = contract });

        using var calculated = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", new { as_of = "2026-12-31" });

        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        var figures = await calculated.ReportDataAsync();
        Assert.Equal((1000m, 10m), (figures.Money("base_amount"), figures.Money("cumulative_rebate")));
    }

    [Fact]
    public async Task Progress_ShowsWhereTheVolumeStandsOnTheScale_CappedAtTheEndOfTheAgreement()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbProgress");
        var customer = await factory.AddContactAsync(world.Tenant, "Progress SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("PRG-1", customer, "sales", Start, End);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(5), 4000m);

        using var current = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress?as_of={End.Day()}");
        using var late = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress?as_of={End.AddYears(3).Day()}");
        using var early = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress?as_of={Start.AddDays(-30).Day()}");
        using var today = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress");
        using var invalid = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{agreement}/progress?as_of=31-12-2027");
        using var unknown = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{Guid.NewGuid()}/progress");

        var position = await current.ReportDataAsync();
        Assert.Equal((4000m, 40m, 0m, 0m), (position.Money("qualifying_volume"), position.Money("earned_rebate"), position.Money("accrued_rebate"), position.Money("settled_rebate")));
        var tier = position.GetProperty("tier");
        Assert.Equal((0m, 10000m, 6000m, 40m, 200m), (tier.GetProperty("current_tier").Money("threshold_amount"), tier.GetProperty("next_tier").Money("threshold_amount"), tier.Money("distance_to_next"), tier.Money("progress_percent"), tier.Money("projected_rebate_at_next")));
        var scale = position.GetProperty("tiers").EnumerateArray().ToArray();
        Assert.Equal((2, 10000m, JsonValueKind.Null), (scale.Length, scale[0].Money("max_threshold"), scale[1].GetProperty("max_threshold").ValueKind));
        Assert.Equal(End.Day(), (await late.ReportDataAsync()).GetProperty("as_of").GetString());
        var before = await early.ReportDataAsync();
        Assert.Equal((0m, Start.AddDays(-30).Day()), (before.Money("qualifying_volume"), before.GetProperty("as_of").GetString()));
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Accruals_AreReadableByMembers_ButCalculatingNeedsWriteAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbAccrualAccess");
        var other = await factory.SeedInvoicingWorldAsync("RbAccrualOther");
        var customer = await factory.AddContactAsync(world.Tenant, "Access SA");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbAccrualDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var agreement = await client.CreateActiveAgreementAsync("ACC-1", customer, "sales", Start, End);
        var root = $"{RebatesTestSupport.Agreements}/{agreement}";

        using var readerAccruals = await reader.GetAtAsync(root + "/accruals");
        using var readerProgress = await reader.GetAtAsync(root + "/progress");
        using var readerCalculate = await reader.PostAsJsonAsync(root + "/calculate", new { });
        using var deniedAccruals = await denied.GetAtAsync(root + "/accruals");
        using var anonymousProgress = await anonymous.GetAtAsync(root + "/progress");
        using var foreignAccruals = await foreign.GetAtAsync(root + "/accruals");
        using var foreignProgress = await foreign.GetAtAsync(root + "/progress");
        using var foreignCalculate = await foreign.PostAsJsonAsync(root + "/calculate", new { as_of = End.Day() });
        using var unknownAccruals = await client.GetAtAsync($"{RebatesTestSupport.Agreements}/{Guid.NewGuid()}/accruals");

        Assert.Equal(HttpStatusCode.OK, readerAccruals.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerProgress.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCalculate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedAccruals.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousProgress.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAccruals.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignProgress.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCalculate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownAccruals.StatusCode);
    }

    [Fact]
    public async Task Destroy_OfADraftAgreement_StillWorks_AndAnAgreementWithAccrualsIsNotADraft()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbDestroy");
        var customer = await factory.AddContactAsync(world.Tenant, "Destroy SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateActiveAgreementAsync("DST-1", customer, "sales", Start, End);
        _ = await factory.SeedIssuedInvoiceAsync(world.Tenant, customer, Start.AddDays(2), 1000m);
        using var calculated = await client.PostAsJsonAsync($"{RebatesTestSupport.Agreements}/{agreement}/calculate", new { as_of = End.Day() });

        using var delete = await client.DeleteAtAsync($"{RebatesTestSupport.Agreements}/{agreement}");

        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, delete.StatusCode);
        (await delete.ReadJsonAsync()).AssertErrors("agreement");
    }
}
