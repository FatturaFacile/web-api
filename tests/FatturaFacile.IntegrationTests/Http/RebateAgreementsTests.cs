// <copyright file="RebateAgreementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The rebate agreements: the creation with tiers, the validation, the list, one agreement, the change of a draft and of an active
/// agreement, the deletion, the activation, the closure, the access and the isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebateAgreementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Agreements = "/api/v1/rebates/agreements";

    private static readonly object[] OneTier = [new { threshold_amount = 0, rate_percent = 2 }];

    [Fact]
    public async Task Store_CreatesADraftAgreement_WithItsTiersDefaultsAndContactName()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbFlat");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Agreements, new
        {
            code = "VOL-2027",
            name = "Volume 2027",
            direction = "sales",
            contact_id = contact,
            starts_on = "2027-01-01",
            ends_on = "2027-12-31",
            currency = "chf",
            notes = "Year end",
            tiers = new object[]
            {
                new { threshold_amount = 50000, rate_percent = 3.5, flat_amount = 100 },
                new { threshold_amount = 10000, rate_percent = 1.25 },
            },
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal(("VOL-2027", "Volume 2027", "sales", contact.ToString(), "Acme SA", "retroactive", "draft"), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("direction").GetString(), data.GetProperty("contact_id").GetString(), data.GetProperty("contact_name").GetString(), data.GetProperty("tier_mode").GetString(), data.GetProperty("status").GetString()));
        Assert.Equal(("2027-01-01", "2027-12-31", "CHF", "Year end", "tiered_volume", "monthly", 1, 0m), (data.GetProperty("starts_on").GetString(), data.GetProperty("ends_on").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("rebate_type").GetString(), data.GetProperty("accrual_frequency").GetString(), data.GetProperty("version").GetInt32(), data.GetProperty("open_rebate").GetDecimal()));
        var tiers = data.GetProperty("tiers").EnumerateArray().ToArray();
        Assert.Equal((2, 10000m, 1.25m, JsonValueKind.Null), (tiers.Length, tiers[0].GetProperty("threshold_amount").GetDecimal(), tiers[0].GetProperty("rate_percent").GetDecimal(), tiers[0].GetProperty("flat_amount").ValueKind));
        Assert.Equal((50000m, 3.5m, 100m), (tiers[1].GetProperty("threshold_amount").GetDecimal(), tiers[1].GetProperty("rate_percent").GetDecimal(), tiers[1].GetProperty("flat_amount").GetDecimal()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("contributions").ValueKind);
    }

    [Fact]
    public async Task Store_KeepsTheExplicitFields_OfAFixedBonusSupplierProgramme()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbBonus");
        var supplier = await factory.AddContactAsync(world.Tenant, "Supplier SA", "supplier");
        var contract = await SeedContractAsync(world.Tenant, supplier);
        var account = await SeedAccountAsync(world.Tenant, "3900");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Agreements, new
        {
            code = "BON-1",
            name = "Bonus",
            direction = "purchase",
            contact_id = supplier,
            tier_mode = "incremental",
            starts_on = "2027-01-01",
            ends_on = "2027-06-30",
            rebate_type = "fixed_bonus",
            supplier_contract_id = contract,
            fixed_bonus_target = 20000.456,
            fixed_bonus_amount = 500,
            accrual_frequency = "quarterly",
            accrual_account_id = account,
            income_account_id = account,
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal(("purchase", "incremental", "fixed_bonus", contract.ToString(), 20000.46m, 500m, "quarterly"), (data.GetProperty("direction").GetString(), data.GetProperty("tier_mode").GetString(), data.GetProperty("rebate_type").GetString(), data.GetProperty("supplier_contract_id").GetString(), data.GetProperty("fixed_bonus_target").GetDecimal(), data.GetProperty("fixed_bonus_amount").GetDecimal(), data.GetProperty("accrual_frequency").GetString()));
        Assert.Equal((account.ToString(), account.ToString(), 0), (data.GetProperty("accrual_account_id").GetString(), data.GetProperty("income_account_id").GetString(), data.GetProperty("tiers").GetArrayLength()));
    }

    [Fact]
    public async Task Store_RefusesMissingAndInvalidFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Agreements, new { });
        using var invalid = await client.PostAsJsonAsync(Agreements, new
        {
            code = new string('c', 41),
            name = new string('n', 161),
            direction = "sideways",
            contact_id = Guid.NewGuid(),
            tier_mode = "random",
            starts_on = "2027-06-01",
            ends_on = "2027-01-01",
            currency = "EU",
            notes = new string('x', 2001),
            rebate_type = "magic",
            supplier_contract_id = Guid.NewGuid(),
            fixed_bonus_target = -1,
            fixed_bonus_amount = 10_000_000_000_000,
            accrual_frequency = "daily",
            accrual_account_id = Guid.NewGuid(),
            income_account_id = Guid.NewGuid(),
        });
        using var typed = await client.PostAsJsonAsync(Agreements, new { code = "T", name = "T", direction = "sales", contact_id = "nope", starts_on = "01/01/2027", ends_on = "tomorrow", fixed_bonus_target = "much", tiers = "none" });
        using var bonus = await client.PostAsJsonAsync(Agreements, new { code = "B", name = "B", direction = "sales", contact_id = Guid.NewGuid(), starts_on = "2027-01-01", ends_on = "2027-12-31", rebate_type = "fixed_bonus" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "direction", "contact_id", "starts_on", "ends_on", "tiers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "direction", "contact_id", "tier_mode", "ends_on", "currency", "notes", "rebate_type", "supplier_contract_id", "fixed_bonus_target", "fixed_bonus_amount", "accrual_frequency", "accrual_account_id", "income_account_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("contact_id", "starts_on", "ends_on", "fixed_bonus_target", "tiers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bonus.StatusCode);
        (await bonus.ReadJsonAsync()).AssertErrors("fixed_bonus_target");
    }

    [Fact]
    public async Task Store_RefusesADuplicateCode_ButAnotherCompanyMayUseIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbDuplicate");
        var other = await factory.SeedInvoicingWorldAsync("RbDuplicateOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Dup SA");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Other SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Agreements, Body("SAME", contact));
        using var second = await client.PostAsJsonAsync(Agreements, Body("SAME", contact));
        using var elsewhere = await foreign.PostAsJsonAsync(Agreements, Body("SAME", foreignContact));
        using var crossContact = await foreign.PostAsJsonAsync(Agreements, Body("CROSS", contact));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        (await second.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.Created, elsewhere.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossContact.StatusCode);
        (await crossContact.ReadJsonAsync()).AssertErrors("contact_id");
    }

    [Fact]
    public async Task Store_ChecksTheScaleOfTiers()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbTiers");
        var contact = await factory.AddContactAsync(world.Tenant, "Tier SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<JsonElement> RefusedAsync(string code, object? tiers, string? type = null)
        {
            var body = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["code"] = code,
                ["name"] = code,
                ["direction"] = "sales",
                ["contact_id"] = contact,
                ["starts_on"] = "2027-01-01",
                ["ends_on"] = "2027-12-31",
                ["tiers"] = tiers,
            };
            if (type is not null)
            {
                // Without a kind the programme is a tiered one; an explicit null would be refused as a kind
                body["rebate_type"] = type;
            }

            using var response = await client.PostAsJsonAsync(Agreements, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ReadJsonAsync();
        }

        var emptyScale = await RefusedAsync("E1", Array.Empty<object>());
        var nullScale = await RefusedAsync("E2", null);
        var nullOther = await RefusedAsync("E3", null, "marketing_contribution");
        var same = await RefusedAsync("E4", new object[] { new { threshold_amount = 100, rate_percent = 1 }, new { threshold_amount = 100.004, rate_percent = 2 } });
        var rows = await RefusedAsync("E5", new object[] { new { threshold_amount = -1, rate_percent = 101, flat_amount = -2 }, new { } });
        var many = await RefusedAsync("E6", Enumerable.Range(0, 21).Select(i => new { threshold_amount = i, rate_percent = 1 }).Cast<object>().ToArray());
        using var marketing = await client.PostAsJsonAsync(Agreements, new { code = "M1", name = "Marketing", direction = "purchase", contact_id = contact, starts_on = "2027-01-01", ends_on = "2027-12-31", rebate_type = "marketing_contribution", tiers = Array.Empty<object>() });

        emptyScale.AssertErrors("tiers");
        nullScale.AssertErrors("tiers");
        nullOther.AssertErrors("tiers");
        same.AssertErrors("tiers");
        rows.AssertErrors("tiers.0.threshold_amount", "tiers.0.rate_percent", "tiers.0.flat_amount", "tiers.1.threshold_amount", "tiers.1.rate_percent");
        many.AssertErrors("tiers");
        Assert.Equal(HttpStatusCode.Created, marketing.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheLatestStartFirst_AndFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbIndex");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var globex = await factory.AddContactAsync(world.Tenant, "Globex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var older = await CreateAsync(client, "IDX-A", acme, "Alpha", startsOn: "2026-01-01", endsOn: "2026-12-31");
        var newer = await CreateAsync(client, "IDX-B", globex, "Beta", startsOn: "2027-01-01", endsOn: "2027-12-31");
        var supplier = await CreateAsync(client, "IDX-C", acme, "Gamma", startsOn: "2027-01-01", endsOn: "2027-12-31", direction: "purchase");
        using var activate = await client.PostAsJsonAsync($"{Agreements}/{newer}/activate", new { });

        var all = await CodesAsync(client, string.Empty);
        var purchase = await CodesAsync(client, "?direction=purchase");
        var active = await CodesAsync(client, "?status=active");
        var byContact = await CodesAsync(client, $"?contact_id={acme}");
        var search = await CodesAsync(client, "?search=Gam");
        var sorted = await CodesAsync(client, "?sort_by=code&sort_dir=desc");
        using var paged = await client.GetAtAsync(Agreements + "?per_page=1&page=2");
        using var values = await client.GetAtAsync(Agreements + "?grid_values=status");
        using var invalid = await client.GetAtAsync(Agreements + "?direction=up&status=gone&contact_id=x&search=" + new string('s', 101));

        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal(["IDX-B", "IDX-C", "IDX-A"], all);
        Assert.Equal(["IDX-C"], purchase);
        Assert.Equal(["IDX-B"], active);
        Assert.Equal(["IDX-C", "IDX-A"], byContact);
        Assert.Equal(["IDX-C"], search);
        Assert.Equal(["IDX-C", "IDX-B", "IDX-A"], sorted);
        var page = await paged.ReadJsonAsync();
        Assert.Equal(("IDX-C", 3), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("direction", "status", "contact_id", "search");
        Assert.NotEqual(older, newer);
        using var first = await client.GetAtAsync(Agreements + "?search=Alpha");
        var row = (await first.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(("Acme", 1), (row.GetProperty("contact_name").GetString(), row.GetProperty("tiers").GetArrayLength()));
        Assert.Equal(JsonValueKind.Null, row.GetProperty("contributions").ValueKind);
    }

    [Fact]
    public async Task Show_ReturnsTheAgreementWithItsContributions_AndIsolatesCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbShow");
        var other = await factory.SeedInvoicingWorldAsync("RbShowOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Show SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = await CreateAsync(client, "SHOW-1", contact, "Show");
        using var planned = await client.PostAsJsonAsync($"{Agreements}/{id}/contributions", new { kind = "listing", description = "Listing fee", amount = 250, due_on = "2027-03-01" });

        using var shown = await client.GetAtAsync($"{Agreements}/{id}");
        using var unknown = await client.GetAtAsync($"{Agreements}/{Guid.NewGuid()}");
        using var cross = await foreign.GetAtAsync($"{Agreements}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Agreements}/{id}", new { name = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Agreements}/{id}");
        using var crossList = await foreign.GetAtAsync(Agreements);

        Assert.Equal(HttpStatusCode.Created, planned.StatusCode);
        var data = await shown.ReportDataAsync();
        Assert.Equal((id.ToString(), 1, 1), (data.GetProperty("id").GetString(), data.GetProperty("tiers").GetArrayLength(), data.GetProperty("contributions").GetArrayLength()));
        Assert.Equal(("listing", 250m, "planned"), (data.GetProperty("contributions")[0].GetProperty("kind").GetString(), data.GetProperty("contributions")[0].GetProperty("amount").GetDecimal(), data.GetProperty("contributions")[0].GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cross.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Update_ChangesADraftFreely_ReplacesTheTiers_AndRaisesTheVersion()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbUpdate");
        var contact = await factory.AddContactAsync(world.Tenant, "Before SA");
        var after = await factory.AddContactAsync(world.Tenant, "After SA");
        var account = await SeedAccountAsync(world.Tenant, "3910");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "UPD-1", contact, "Original");

        using var changed = await client.PutAsJsonAsync($"{Agreements}/{id}", new
        {
            code = "UPD-1B",
            name = "Renamed",
            direction = "purchase",
            contact_id = after,
            tier_mode = "incremental",
            starts_on = "2027-02-01",
            ends_on = "2027-11-30",
            currency = "eur",
            notes = "Changed",
            accrual_frequency = "custom",
            accrual_account_id = account,
            income_account_id = account,
            version = 1,
            tiers = new object[] { new { threshold_amount = 5, rate_percent = 1 }, new { threshold_amount = 500, rate_percent = 9, flat_amount = 7 } },
        });
        using var untouched = await client.PutAsJsonAsync($"{Agreements}/{id}", new { });
        using var cleared = await client.PutAsJsonAsync($"{Agreements}/{id}", new { notes = (string?)null, accrual_account_id = (Guid?)null, income_account_id = (Guid?)null });

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var data = await changed.ReportDataAsync();
        Assert.Equal(("UPD-1B", "Renamed", "purchase", after.ToString(), "After SA", "incremental", "2027-02-01", "2027-11-30", 2), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("direction").GetString(), data.GetProperty("contact_id").GetString(), data.GetProperty("contact_name").GetString(), data.GetProperty("tier_mode").GetString(), data.GetProperty("starts_on").GetString(), data.GetProperty("ends_on").GetString(), data.GetProperty("version").GetInt32()));
        Assert.Equal(("Changed", "custom", account.ToString(), 2, 5m), (data.GetProperty("notes").GetString(), data.GetProperty("accrual_frequency").GetString(), data.GetProperty("accrual_account_id").GetString(), data.GetProperty("tiers").GetArrayLength(), data.GetProperty("tiers")[0].GetProperty("threshold_amount").GetDecimal()));
        var kept = await untouched.ReportDataAsync();
        Assert.Equal(("Renamed", 3, 2), (kept.GetProperty("name").GetString(), kept.GetProperty("version").GetInt32(), kept.GetProperty("tiers").GetArrayLength()));
        var after2 = await cleared.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, 4), (after2.GetProperty("notes").ValueKind, after2.GetProperty("accrual_account_id").ValueKind, after2.GetProperty("income_account_id").ValueKind, after2.GetProperty("version").GetInt32()));
    }

    [Fact]
    public async Task Update_OfAnActiveAgreement_LocksTheStructure_ButAllowsNameNotesAndEndDate()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbLocked");
        var contact = await factory.AddContactAsync(world.Tenant, "Locked SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "LCK-1", contact, "Locked");
        using var activated = await client.PostAsJsonAsync($"{Agreements}/{id}/activate", new { });

        using var allowed = await client.PutAsJsonAsync($"{Agreements}/{id}", new { code = "LCK-2", name = "New name", notes = "New notes", ends_on = "2028-06-30", accrual_frequency = "quarterly", version = 1 });
        using var structural = await client.PutAsJsonAsync($"{Agreements}/{id}", new { currency = "CHF" });
        using var tiers = await client.PutAsJsonAsync($"{Agreements}/{id}", new { tiers = OneTier });
        using var stale = await client.PutAsJsonAsync($"{Agreements}/{id}", new { name = "Stale", version = 99 });
        using var period = await client.PutAsJsonAsync($"{Agreements}/{id}", new { ends_on = "2026-01-01" });

        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        var data = await allowed.ReportDataAsync();
        Assert.Equal(("LCK-2", "New name", "New notes", "2028-06-30", "quarterly", "active", 2), (data.GetProperty("code").GetString(), data.GetProperty("name").GetString(), data.GetProperty("notes").GetString(), data.GetProperty("ends_on").GetString(), data.GetProperty("accrual_frequency").GetString(), data.GetProperty("status").GetString(), data.GetProperty("version").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, structural.StatusCode);
        (await structural.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tiers.StatusCode);
        (await tiers.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stale.StatusCode);
        (await stale.ReadJsonAsync()).AssertErrors("version");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, period.StatusCode);
        (await period.ReadJsonAsync()).AssertErrors("ends_on");
    }

    [Fact]
    public async Task Update_RefusesInvalidValues_UnknownAgreements_AndTakenCodes()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbUpdateInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Invalid SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "UPI-1", contact, "One");
        _ = await CreateAsync(client, "UPI-2", contact, "Two");

        using var invalid = await client.PutAsJsonAsync($"{Agreements}/{id}", new { code = new string('c', 41), name = new string('n', 161), direction = "sideways", contact_id = Guid.NewGuid(), tier_mode = "x", currency = "EU", rebate_type = "x", accrual_frequency = "x", supplier_contract_id = Guid.NewGuid(), fixed_bonus_target = -1, version = 0, tiers = "none" });
        using var nulls = await client.PutAsJsonAsync($"{Agreements}/{id}", new { code = (string?)null, name = (string?)null, contact_id = (Guid?)null, starts_on = (string?)null, tier_mode = (string?)null, version = (int?)null, tiers = (object?)null });
        using var typed = await client.PutAsJsonAsync($"{Agreements}/{id}", new { starts_on = "soon", version = "latest" });
        using var taken = await client.PutAsJsonAsync($"{Agreements}/{id}", new { code = "UPI-2" });
        using var unknown = await client.PutAsJsonAsync($"{Agreements}/{Guid.NewGuid()}", new { name = "X" });
        using var sameCode = await client.PutAsJsonAsync($"{Agreements}/{id}", new { code = "UPI-1" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "direction", "contact_id", "tier_mode", "currency", "rebate_type", "accrual_frequency", "supplier_contract_id", "fixed_bonus_target", "version", "tiers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        (await nulls.ReadJsonAsync()).AssertErrors("code", "name", "contact_id", "starts_on", "tier_mode", "version", "tiers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("starts_on", "version");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sameCode.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesADraftWithItsTiersAndContributions_AndRefusesTheOthers()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbDelete");
        var contact = await factory.AddContactAsync(world.Tenant, "Delete SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await CreateAsync(client, "DEL-1", contact, "Draft");
        var live = await CreateAsync(client, "DEL-2", contact, "Live");
        using var contribution = await client.PostAsJsonAsync($"{Agreements}/{draft}/contributions", new { kind = "marketing", description = "Flyer", amount = 10, due_on = "2027-05-01" });
        using var activated = await client.PostAsJsonAsync($"{Agreements}/{live}/activate", new { });

        using var deleted = await client.DeleteAtAsync($"{Agreements}/{draft}");
        using var again = await client.DeleteAtAsync($"{Agreements}/{draft}");
        using var refused = await client.DeleteAtAsync($"{Agreements}/{live}");
        using var shown = await client.GetAtAsync($"{Agreements}/{draft}");
        using var orphans = await client.GetAtAsync($"{Agreements}/{draft}/contributions");

        Assert.Equal(HttpStatusCode.Created, contribution.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        (await refused.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, orphans.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        var remaining = await CodesAsync(client, string.Empty);
        Assert.Equal(["DEL-2"], remaining);
    }

    [Fact]
    public async Task Activate_ChecksWhatTheKindOfProgrammeNeeds_AndLocksTheAgreement()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbActivate");
        var contact = await factory.AddContactAsync(world.Tenant, "Activate SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<Guid> ProgrammeAsync(string code, string type, object? extra = null)
        {
            using var response = await client.PostAsJsonAsync(Agreements, new { code, name = code, direction = "purchase", contact_id = contact, starts_on = "2027-01-01", ends_on = "2027-12-31", rebate_type = type });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var id = Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
            if (extra is not null)
            {
                using var patch = await client.PutAsJsonAsync($"{Agreements}/{id}", extra);
                Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
            }

            return id;
        }

        var tiered = await ProgrammeAsync("ACT-1", "marketing_contribution", new { rebate_type = "tiered_volume" });
        var bonus = await ProgrammeAsync("ACT-2", "marketing_contribution", new { rebate_type = "fixed_bonus", fixed_bonus_target = 100, fixed_bonus_amount = 5 });
        // A fixed bonus is entered complete, but a later change may still clear its target
        using var cleared = await client.PutAsJsonAsync($"{Agreements}/{bonus}", new { fixed_bonus_target = (decimal?)null });
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        var marketing = await ProgrammeAsync("ACT-3", "marketing_contribution");
        var ready = await ProgrammeAsync("ACT-4", "marketing_contribution");

        using var noTiers = await client.PostAsJsonAsync($"{Agreements}/{tiered}/activate", new { });
        using var noBonus = await client.PostAsJsonAsync($"{Agreements}/{bonus}/activate", new { });
        using var noContribution = await client.PostAsJsonAsync($"{Agreements}/{marketing}/activate", new { });
        using var plan = await client.PostAsJsonAsync($"{Agreements}/{ready}/contributions", new { kind = "co_marketing", description = "Campaign", amount = 100, due_on = "2027-04-01" });
        using var activated = await client.PostAsJsonAsync($"{Agreements}/{ready}/activate", new { });
        using var twice = await client.PostAsJsonAsync($"{Agreements}/{ready}/activate", new { });
        using var unknown = await client.PostAsJsonAsync($"{Agreements}/{Guid.NewGuid()}/activate", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTiers.StatusCode);
        (await noTiers.ReadJsonAsync()).AssertErrors("tiers");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBonus.StatusCode);
        (await noBonus.ReadJsonAsync()).AssertErrors("fixed_bonus_target");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noContribution.StatusCode);
        (await noContribution.ReadJsonAsync()).AssertErrors("contributions");
        Assert.Equal(HttpStatusCode.Created, plan.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal("active", (await activated.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        (await twice.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Close_ClosesAnActiveAgreementOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbClose");
        var contact = await factory.AddContactAsync(world.Tenant, "Close SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await CreateAsync(client, "CLS-1", contact, "Close");

        using var draftClose = await client.PostAsJsonAsync($"{Agreements}/{id}/close", new { });
        using var activated = await client.PostAsJsonAsync($"{Agreements}/{id}/activate", new { });
        using var closed = await client.PostAsJsonAsync($"{Agreements}/{id}/close", new { });
        using var twice = await client.PostAsJsonAsync($"{Agreements}/{id}/close", new { });
        using var late = await client.PostAsJsonAsync($"{Agreements}/{id}/contributions", new { kind = "listing", description = "Late", amount = 1, due_on = "2027-01-01" });
        using var unknown = await client.PostAsJsonAsync($"{Agreements}/{Guid.NewGuid()}/close", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, draftClose.StatusCode);
        (await draftClose.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal("closed", (await closed.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        (await late.ReadJsonAsync()).AssertErrors("agreement");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Agreements_NeedAccessToTheRebatesModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbAccess");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbDenied", TenantRoles.Member, "deny:rebates");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.NewGuid();

        using var deniedList = await denied.GetAtAsync(Agreements);
        using var readerList = await reader.GetAtAsync(Agreements);
        using var readerStore = await reader.PostAsJsonAsync(Agreements, new { });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Agreements}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Agreements}/{id}");
        using var readerActivate = await reader.PostAsJsonAsync($"{Agreements}/{id}/activate", new { });
        using var readerClose = await reader.PostAsJsonAsync($"{Agreements}/{id}/close", new { });
        using var anonymousList = await anonymous.GetAtAsync(Agreements);

        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerActivate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerClose.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static object Body(string code, Guid contact) =>
        new { code, name = code, direction = "sales", contact_id = contact, starts_on = "2027-01-01", ends_on = "2027-12-31", tiers = OneTier };

    private static async Task<Guid> CreateAsync(HttpClient client, string code, Guid contact, string name, string startsOn = "2027-01-01", string endsOn = "2027-12-31", string direction = "sales")
    {
        using var response = await client.PostAsJsonAsync(Agreements, new { code, name, direction, contact_id = contact, starts_on = startsOn, ends_on = endsOn, tiers = OneTier });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Agreements + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(a => a.GetProperty("code").GetString()!)];
    }

    private Task<Guid> SeedAccountAsync(Guid tenant, string code) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var account = new LedgerAccount(code, "Account " + code, LedgerAccountTypes.Revenue, NormalBalances.Credit);
            account.AssignTenant(tenant);
            _ = ctx.Set<LedgerAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });

    private Task<Guid> SeedContractAsync(Guid tenant, Guid supplier) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var profile = new Supplier(supplier, "S-" + Guid.NewGuid().ToString("N")[..8], "Supplier SA");
            profile.AssignTenant(tenant);
            _ = ctx.Set<Supplier>().Add(profile);
            var contract = new SupplierContract(supplier, "C-" + Guid.NewGuid().ToString("N")[..8], "Master", SupplierContractTypes.Framework, new DateOnly(2027, 1, 1), new DateOnly(2027, 12, 31));
            contract.AssignTenant(tenant);
            _ = ctx.Set<SupplierContract>().Add(contract);
            _ = await ctx.SaveChangesAsync();
            return contract.Id;
        });
}
