// <copyright file="ConsolidationInputsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ConsolidationInputsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string AccountMappings = "/account-mappings";

    private const string Acquisitions = "/acquisitions";

    [Fact]
    public async Task StoreAccountMapping_MapsAnAccountOfAMemberToTheGroupChart()
    {
        var (http, world, group) = await SetUpAsync("CiMapStore");
        using var client = http;
        var account = Guid.NewGuid();

        using var response = await client.PostAsJsonAsync(GroupPath(group, AccountMappings), new { member_tenant_id = world.Tenant, account_id = account, group_account_code = "1000", group_account_name = "Cash" });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var withoutName = await client.PostAsJsonAsync(GroupPath(group, AccountMappings), new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = "0900" });
        var withoutNameData = (await withoutName.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Account mapping created", json.GetProperty("message").GetString());
        Assert.Equal((group, world.Tenant.ToString(), account.ToString(), "1000", "Cash"), (data.GetProperty("group_id").GetString(), data.GetProperty("member_tenant_id").GetString(), data.GetProperty("account_id").GetString(), data.GetProperty("group_account_code").GetString(), data.GetProperty("group_account_name").GetString()));
        Assert.False(data.TryGetProperty("tenant_id", out _));
        Assert.Equal(HttpStatusCode.Created, withoutName.StatusCode);
        Assert.Equal(JsonValueKind.Null, withoutNameData.GetProperty("group_account_name").ValueKind);
    }

    [Fact]
    public async Task StoreAccountMapping_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, world, group) = await SetUpAsync("CiMapInvalid");
        using var client = http;
        var account = Guid.NewGuid();
        using var seeded = await client.PostAsJsonAsync(GroupPath(group, AccountMappings), new { member_tenant_id = world.Tenant, account_id = account, group_account_code = "1000" });
        Assert.Equal(HttpStatusCode.Created, seeded.StatusCode);
        var path = GroupPath(group, AccountMappings);

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var foreign = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Foreign, account_id = Guid.NewGuid(), group_account_code = "2000" });
        using var duplicate = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, account_id = account, group_account_code = "2000" });
        using var tooLong = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = new string('c', 41), group_account_name = new string('n', 256) });
        using var types = await client.PostAsJsonAsync(path, new { member_tenant_id = "x", account_id = 1, group_account_code = 2, group_account_name = 3 });
        using var missingGroup = await client.PostAsJsonAsync(GroupPath(Guid.NewGuid().ToString(), AccountMappings), new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = "3000" });

        Assert.All(new[] { empty, foreign, duplicate, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("account_id", "group_account_code", "member_tenant_id"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(foreign));
        Assert.Equal(Keys("account_id"), await ErrorKeysAsync(duplicate));
        Assert.Equal(Keys("group_account_code", "group_account_name"), await ErrorKeysAsync(tooLong));
        Assert.Equal(Keys("account_id", "group_account_code", "group_account_name", "member_tenant_id"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
    }

    [Fact]
    public async Task StoreAccountMapping_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, world, group) = await SetUpAsync("CiMapIdem");
        using var client = http;
        var key = "ci-map-" + Guid.NewGuid().ToString("N");
        var body = new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = "1000" };

        using var first = await client.PostIdempotentAsync(GroupPath(group, AccountMappings), body, key);
        using var replay = await client.PostIdempotentAsync(GroupPath(group, AccountMappings), body, key);
        var list = await client.ReadDataAsync(GroupPath(group, AccountMappings));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task IndexAccountMappings_ListsByGroupAccountCodeOrNotFound()
    {
        var (http, world, group) = await SetUpAsync("CiMapList");
        using var client = http;
        _ = await AddAccountMappingAsync(client, group, world.Tenant, "2000");
        _ = await AddAccountMappingAsync(client, group, world.Tenant, "1000");
        var other = await client.CreateConsolidationGroupAsync("Other");
        _ = await client.AddConsolidationMemberAsync(other, world.Tenant);
        _ = await AddAccountMappingAsync(client, other, world.Tenant, "9000");

        var list = await client.ReadDataAsync(GroupPath(group, AccountMappings));
        using var missing = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), AccountMappings));

        Assert.Equal(["1000", "2000"], list.EnumerateArray().Select(m => m.GetProperty("group_account_code").GetString()!));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task DestroyAccountMapping_DeletesTheMapping()
    {
        var (http, world, group) = await SetUpAsync("CiMapDestroy");
        using var client = http;
        var id = await AddAccountMappingAsync(client, group, world.Tenant, "1000");

        using var deleted = await client.DeleteAtAsync($"{ConsolidationRoot}{AccountMappings}/{id}");
        var json = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{ConsolidationRoot}{AccountMappings}/{id}");
        var list = await client.ReadDataAsync(GroupPath(group, AccountMappings));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Account mapping deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task StoreAcquisition_RecordsTheAcquisitionWithItsFairValueAdjustments()
    {
        var (http, world, group) = await SetUpAsync("CiAcqStore");
        using var client = http;

        using var response = await client.PostAsJsonAsync(
            GroupPath(group, Acquisitions),
            new
            {
                member_tenant_id = world.Tenant,
                acquisition_date = "2026-01-31",
                cost = "1000.5",
                net_assets_at_acquisition = 800,
                acquired_percentage = 80,
                expected_future_charges = 100,
                provision_release_years = 5,
                input_currency = "usd",
                recognise_deferred_tax = true,
                deferred_tax_rate = 24,
                fair_value_adjustments = new object[]
                {
                    new { account_code = "FA-1", account_name = "Building", account_type = "asset", amount = 50, useful_life_years = 5 },
                    new { account_code = "FL-1", account_type = "liability", amount = -10.25 },
                },
            });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        using var minimal = await client.PostAsJsonAsync(GroupPath(group, Acquisitions), new { member_tenant_id = world.Tenant, acquisition_date = "2025-06-01", net_assets_at_acquisition = 10 });
        var minimalData = (await minimal.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Acquisition created", json.GetProperty("message").GetString());
        Assert.Equal((group, world.Tenant.ToString(), "2026-01-31", "1000.5000", "800.0000", "80.0000"), (data.GetProperty("group_id").GetString(), data.GetProperty("member_tenant_id").GetString(), data.GetProperty("acquisition_date").GetString(), data.GetProperty("cost").GetString(), data.GetProperty("net_assets_at_acquisition").GetString(), data.GetProperty("acquired_percentage").GetString()));
        Assert.Equal((true, "24.0000", "USD", "100.0000", 5), (data.GetProperty("recognise_deferred_tax").GetBoolean(), data.GetProperty("deferred_tax_rate").GetString(), data.GetProperty("input_currency").GetString(), data.GetProperty("expected_future_charges").GetString(), data.GetProperty("provision_release_years").GetInt32()));
        var adjustments = data.GetProperty("fair_value_adjustments");
        Assert.Equal(2, adjustments.GetArrayLength());
        var building = adjustments.EnumerateArray().Single(a => string.Equals(a.GetProperty("account_code").GetString(), "FA-1", StringComparison.Ordinal));
        Assert.Equal(("Building", "asset", "50.0000", 5), (building.GetProperty("account_name").GetString(), building.GetProperty("account_type").GetString(), building.GetProperty("amount").GetString(), building.GetProperty("useful_life_years").GetInt32()));
        var liability = adjustments.EnumerateArray().Single(a => string.Equals(a.GetProperty("account_code").GetString(), "FL-1", StringComparison.Ordinal));
        Assert.Equal(("liability", "-10.2500", JsonValueKind.Null), (liability.GetProperty("account_type").GetString(), liability.GetProperty("amount").GetString(), liability.GetProperty("useful_life_years").ValueKind));
        Assert.Equal(0, data.GetProperty("impairments").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        Assert.Equal(JsonValueKind.Null, minimalData.GetProperty("cost").ValueKind);
        Assert.Equal(JsonValueKind.Null, minimalData.GetProperty("acquired_percentage").ValueKind);
        Assert.False(minimalData.GetProperty("recognise_deferred_tax").GetBoolean());
        Assert.Equal(0, minimalData.GetProperty("fair_value_adjustments").GetArrayLength());
    }

    [Fact]
    public async Task StoreAcquisition_RejectsInvalidInputWith422AndAnUnknownGroupWith404()
    {
        var (http, world, group) = await SetUpAsync("CiAcqInvalid");
        using var client = http;
        var path = GroupPath(group, Acquisitions);
        var valid = new { account_code = "FA", account_type = "asset", amount = 1 };

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var foreign = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Foreign, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1 });
        using var bad = await client.PostAsJsonAsync(
            path,
            new
            {
                member_tenant_id = world.Tenant,
                acquisition_date = "2026-01-01",
                net_assets_at_acquisition = 1.12345,
                cost = 1.12345,
                acquired_percentage = 0,
                expected_future_charges = 0,
                input_currency = "US",
                deferred_tax_rate = 101,
            });
        using var tooMuch = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, acquired_percentage = 100.5, expected_future_charges = 5, provision_release_years = 101 });
        using var chargesWithoutYears = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, expected_future_charges = 5 });
        using var decimals = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, acquired_percentage = 1.12345, expected_future_charges = 1.12345, provision_release_years = 2, deferred_tax_rate = 1.12345 });
        using var incomplete = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, fair_value_adjustments = new object[] { new { } } });
        using var badAdjustment = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, fair_value_adjustments = new object[] { new { account_code = new string('c', 41), account_name = new string('n', 256), account_type = "x", amount = 1.12345, useful_life_years = 0 } } });
        using var nullType = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, fair_value_adjustments = new object[] { new { account_code = "FA", amount = 1 } } });
        using var tooMany = await client.PostAsJsonAsync(path, new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1, fair_value_adjustments = Enumerable.Repeat(valid, 201) });
        using var types = await client.PostAsJsonAsync(path, new { member_tenant_id = 1, acquisition_date = "nope", net_assets_at_acquisition = "x", cost = "y", acquired_percentage = "z", provision_release_years = "w", input_currency = 5, recognise_deferred_tax = "v", fair_value_adjustments = "u" });
        using var missingGroup = await client.PostAsJsonAsync(GroupPath(Guid.NewGuid().ToString(), Acquisitions), new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1 });

        Assert.All(new[] { empty, foreign, bad, tooMuch, chargesWithoutYears, decimals, incomplete, badAdjustment, nullType, tooMany, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("acquisition_date", "member_tenant_id", "net_assets_at_acquisition"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("member_tenant_id"), await ErrorKeysAsync(foreign));
        Assert.Equal(Keys("acquired_percentage", "cost", "deferred_tax_rate", "expected_future_charges", "input_currency", "net_assets_at_acquisition", "provision_release_years"), await ErrorKeysAsync(bad));
        Assert.Equal(Keys("acquired_percentage", "provision_release_years"), await ErrorKeysAsync(tooMuch));
        Assert.Equal(Keys("provision_release_years"), await ErrorKeysAsync(chargesWithoutYears));
        Assert.Equal(Keys("acquired_percentage", "deferred_tax_rate", "expected_future_charges"), await ErrorKeysAsync(decimals));
        Assert.Equal(Keys("fair_value_adjustments.0.account_code", "fair_value_adjustments.0.account_type", "fair_value_adjustments.0.amount"), await ErrorKeysAsync(incomplete));
        Assert.Equal(Keys("fair_value_adjustments.0.account_code", "fair_value_adjustments.0.account_name", "fair_value_adjustments.0.account_type", "fair_value_adjustments.0.amount", "fair_value_adjustments.0.useful_life_years"), await ErrorKeysAsync(badAdjustment));
        Assert.Equal(Keys("fair_value_adjustments.0.account_type"), await ErrorKeysAsync(nullType));
        Assert.Equal(Keys("fair_value_adjustments"), await ErrorKeysAsync(tooMany));
        Assert.Equal(Keys("acquired_percentage", "acquisition_date", "cost", "fair_value_adjustments", "input_currency", "member_tenant_id", "net_assets_at_acquisition", "provision_release_years", "recognise_deferred_tax"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missingGroup.StatusCode);
    }

    [Fact]
    public async Task StoreAcquisition_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, world, group) = await SetUpAsync("CiAcqIdem");
        using var client = http;
        var key = "ci-acq-" + Guid.NewGuid().ToString("N");
        var body = new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1 };

        using var first = await client.PostIdempotentAsync(GroupPath(group, Acquisitions), body, key);
        using var replay = await client.PostIdempotentAsync(GroupPath(group, Acquisitions), body, key);
        var list = await client.ReadDataAsync(GroupPath(group, Acquisitions));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task IndexAcquisitions_ListsByDateWithAdjustmentsAndImpairmentsOrNotFound()
    {
        var (http, world, group) = await SetUpAsync("CiAcqList");
        using var client = http;
        var late = await AddAcquisitionAsync(client, group, world.Tenant, "2026-06-01");
        var early = await AddAcquisitionAsync(client, group, world.Tenant, "2025-01-01", withAdjustment: true);
        using var impairment = await client.PostAsJsonAsync($"{ConsolidationRoot}{Acquisitions}/{early}/impairments", new { fiscal_year = 2026, amount = 5 });
        Assert.Equal(HttpStatusCode.Created, impairment.StatusCode);
        var other = await client.CreateConsolidationGroupAsync("Other");
        _ = await client.AddConsolidationMemberAsync(other, world.Tenant);
        _ = await AddAcquisitionAsync(client, other, world.Tenant, "2024-01-01");

        var list = await client.ReadDataAsync(GroupPath(group, Acquisitions));
        using var missing = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), Acquisitions));

        Assert.Equal([early, late], list.EnumerateArray().Select(a => a.Id()));
        Assert.Equal(1, list[0].GetProperty("fair_value_adjustments").GetArrayLength());
        Assert.Equal(1, list[0].GetProperty("impairments").GetArrayLength());
        Assert.Equal(0, list[1].GetProperty("fair_value_adjustments").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task DestroyAcquisition_DeletesTheAcquisitionWithItsAdjustmentsAndImpairments()
    {
        var (http, world, group) = await SetUpAsync("CiAcqDestroy");
        using var client = http;
        var id = await AddAcquisitionAsync(client, group, world.Tenant, "2026-01-01", withAdjustment: true);
        var keep = await AddAcquisitionAsync(client, group, world.Tenant, "2026-02-01");
        using var impairment = await client.PostAsJsonAsync($"{ConsolidationRoot}{Acquisitions}/{id}/impairments", new { fiscal_year = 2026, amount = 5 });
        Assert.Equal(HttpStatusCode.Created, impairment.StatusCode);

        using var deleted = await client.DeleteAtAsync($"{ConsolidationRoot}{Acquisitions}/{id}");
        var json = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{ConsolidationRoot}{Acquisitions}/{id}");
        using var impairmentOfDeleted = await client.PostAsJsonAsync($"{ConsolidationRoot}{Acquisitions}/{id}/impairments", new { fiscal_year = 2027, amount = 1 });
        var list = await client.ReadDataAsync(GroupPath(group, Acquisitions));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Acquisition deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, impairmentOfDeleted.StatusCode);
        Assert.Equal([keep], list.EnumerateArray().Select(a => a.Id()));
    }

    [Fact]
    public async Task StoreImpairment_RecordsTheImpairmentsOfTheAcquisition()
    {
        var (http, world, group) = await SetUpAsync("CiImpStore");
        using var client = http;
        var id = await AddAcquisitionAsync(client, group, world.Tenant, "2026-01-01");
        var path = $"{ConsolidationRoot}{Acquisitions}/{id}/impairments";

        using var later = await client.PostAsJsonAsync(path, new { fiscal_year = 2027, amount = "20.25" });
        using var earlier = await client.PostAsJsonAsync(path, new { fiscal_year = 2026, amount = 10 });
        var json = await earlier.ReadJsonAsync();
        var data = json.GetProperty("data");
        var impairments = data.GetProperty("impairments");

        Assert.Equal(HttpStatusCode.Created, later.StatusCode);
        Assert.Equal(HttpStatusCode.Created, earlier.StatusCode);
        Assert.Equal("Goodwill impairment recorded", json.GetProperty("message").GetString());
        Assert.Equal(id, data.Id());
        Assert.Equal([(2026, "10.0000"), (2027, "20.2500")], impairments.EnumerateArray().Select(i => (i.GetProperty("fiscal_year").GetInt32(), i.GetProperty("amount").GetString()!)));
    }

    [Fact]
    public async Task StoreImpairment_RejectsInvalidInputWith422AndAnUnknownAcquisitionWith404()
    {
        var (http, world, group) = await SetUpAsync("CiImpInvalid");
        using var client = http;
        var id = await AddAcquisitionAsync(client, group, world.Tenant, "2026-01-01");
        var path = $"{ConsolidationRoot}{Acquisitions}/{id}/impairments";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var low = await client.PostAsJsonAsync(path, new { fiscal_year = 1899, amount = 1 });
        using var high = await client.PostAsJsonAsync(path, new { fiscal_year = 2201, amount = 0 });
        using var decimals = await client.PostAsJsonAsync(path, new { fiscal_year = 2026, amount = 1.12345 });
        using var types = await client.PostAsJsonAsync(path, new { fiscal_year = "x", amount = "y" });
        using var missing = await client.PostAsJsonAsync($"{ConsolidationRoot}{Acquisitions}/{Guid.NewGuid()}/impairments", new { fiscal_year = 2026, amount = 1 });

        Assert.All(new[] { empty, low, high, decimals, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("amount", "fiscal_year"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("fiscal_year"), await ErrorKeysAsync(low));
        Assert.Equal(Keys("amount", "fiscal_year"), await ErrorKeysAsync(high));
        Assert.Equal(Keys("amount"), await ErrorKeysAsync(decimals));
        Assert.Equal(Keys("amount", "fiscal_year"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task StoreImpairment_WithAnIdempotencyKey_CreatesOnlyOnce()
    {
        var (http, world, group) = await SetUpAsync("CiImpIdem");
        using var client = http;
        var id = await AddAcquisitionAsync(client, group, world.Tenant, "2026-01-01");
        var key = "ci-imp-" + Guid.NewGuid().ToString("N");
        var path = $"{ConsolidationRoot}{Acquisitions}/{id}/impairments";

        using var first = await client.PostIdempotentAsync(path, new { fiscal_year = 2026, amount = 5 }, key);
        using var replay = await client.PostIdempotentAsync(path, new { fiscal_year = 2026, amount = 5 }, key);
        var list = await client.ReadDataAsync(GroupPath(group, Acquisitions));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list[0].GetProperty("impairments").GetArrayLength());
    }

    [Fact]
    public async Task Inputs_AreIsolatedBetweenTenants()
    {
        var (http, world, mine) = await SetUpAsync("CiIsolation");
        using var client = http;
        var (otherHttp, other, theirs) = await SetUpAsync("CiIsolationOther");
        using var theirsClient = otherHttp;
        var theirMapping = await AddAccountMappingAsync(theirsClient, theirs, other.Tenant, "1000");
        var theirAcquisition = await AddAcquisitionAsync(theirsClient, theirs, other.Tenant, "2026-01-01");
        _ = await AddAccountMappingAsync(client, mine, world.Tenant, "5000");

        var mappings = await client.ReadDataAsync(GroupPath(mine, AccountMappings));
        using var theirMappings = await client.GetAtAsync(GroupPath(theirs, AccountMappings));
        using var theirAcquisitions = await client.GetAtAsync(GroupPath(theirs, Acquisitions));
        using var destroyMapping = await client.DeleteAtAsync($"{ConsolidationRoot}{AccountMappings}/{theirMapping}");
        using var destroyAcquisition = await client.DeleteAtAsync($"{ConsolidationRoot}{Acquisitions}/{theirAcquisition}");
        using var impairment = await client.PostAsJsonAsync($"{ConsolidationRoot}{Acquisitions}/{theirAcquisition}/impairments", new { fiscal_year = 2026, amount = 1 });
        using var storeMapping = await client.PostAsJsonAsync(GroupPath(theirs, AccountMappings), new { member_tenant_id = world.Tenant, account_id = Guid.NewGuid(), group_account_code = "1" });
        using var storeAcquisition = await client.PostAsJsonAsync(GroupPath(theirs, Acquisitions), new { member_tenant_id = world.Tenant, acquisition_date = "2026-01-01", net_assets_at_acquisition = 1 });
        var theirsStillThere = await theirsClient.ReadDataAsync(GroupPath(theirs, Acquisitions));

        Assert.Equal(["5000"], mappings.EnumerateArray().Select(m => m.GetProperty("group_account_code").GetString()!));
        Assert.All(new[] { theirMappings, theirAcquisitions, destroyMapping, destroyAcquisition, impairment }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.All(new[] { storeMapping, storeAcquisition }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(1, theirsStillThere.GetArrayLength());
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var world = await factory.SeedLedgerWorldAsync("CiAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var group = await owner.CreateConsolidationGroupAsync("Access");
        var random = Guid.NewGuid();
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { GroupPath(group, AccountMappings), GroupPath(group, Acquisitions) })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        var writes = new (HttpMethod Method, string Path)[]
        {
            (HttpMethod.Post, GroupPath(group, AccountMappings)),
            (HttpMethod.Delete, $"{ConsolidationRoot}{AccountMappings}/{random}"),
            (HttpMethod.Post, GroupPath(group, Acquisitions)),
            (HttpMethod.Delete, $"{ConsolidationRoot}{Acquisitions}/{random}"),
            (HttpMethod.Post, $"{ConsolidationRoot}{Acquisitions}/{random}/impairments"),
        };
        foreach (var (method, path) in writes)
        {
            using var anonymousWrite = await SendAsync(anonymous, method, path);
            using var deniedWrite = await SendAsync(denied, method, path);
            using var readerWrite = await SendAsync(reader, method, path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var (method, path) in new (HttpMethod, string)[]
        {
            (HttpMethod.Post, GroupPath(id.ToString(), AccountMappings)),
            (HttpMethod.Delete, $"{ConsolidationRoot}{AccountMappings}/{id}"),
            (HttpMethod.Post, GroupPath(id.ToString(), Acquisitions)),
            (HttpMethod.Delete, $"{ConsolidationRoot}{Acquisitions}/{id}"),
            (HttpMethod.Post, $"{ConsolidationRoot}{Acquisitions}/{id}/impairments"),
        })
        {
            using var response = await SendAsync(client, method, path);
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static string GroupPath(string group, string suffix) => $"{ConsolidationGroupsRoot}/{group}{suffix}";

    private static string[] Keys(params string[] names) => [.. names.Order(StringComparer.Ordinal)];

    private static async Task<string[]> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string path)
    {
        using var request = new HttpRequestMessage(method, path) { Content = JsonContent.Create(new { }) };
        return await client.SendAsync(request);
    }

    private static async Task<string> AddAccountMappingAsync(HttpClient client, string group, Guid tenant, string code)
    {
        using var response = await client.PostAsJsonAsync(GroupPath(group, AccountMappings), new { member_tenant_id = tenant, account_id = Guid.NewGuid(), group_account_code = code });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> AddAcquisitionAsync(HttpClient client, string group, Guid tenant, string date, bool withAdjustment = false)
    {
        object[] adjustments = withAdjustment ? [new { account_code = "FA-1", account_type = "asset", amount = 5 }] : [];
        using var response = await client.PostAsJsonAsync(GroupPath(group, Acquisitions), new { member_tenant_id = tenant, acquisition_date = date, net_assets_at_acquisition = 100, fair_value_adjustments = adjustments });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private async Task<(HttpClient Client, LedgerWorld World, string Group)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        return (client, world, group);
    }
}
