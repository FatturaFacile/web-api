// <copyright file="CreditInsuranceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The credit insurance policies and the covers granted per customer, and how they feed the exposure and the dashboard.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditInsuranceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/credit-management";
    private const string Policies = Root + "/insurance-policies";
    private const string Covers = Root + "/insurance-covers";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Policy_IsRecordedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmPolicy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Assicurato", country: "IT");

        using var empty = await reader.GetAtAsync(Policies);
        using var created = await owner.PostAsJsonAsync(Policies, PolicyBody());
        var policy = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Policies}/{policy.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var active = await reader.GetAtAsync($"{Policies}?status=active");
        using var cancelledOnes = await reader.GetAtAsync($"{Policies}?status=cancelled");
        using var badStatus = await reader.GetAtAsync($"{Policies}?status=done");
        using var changed = await owner.PutAsJsonAsync(path, new { notes = "Renewed", max_total_cover = 5_000.5m, currency = "chf" });
        using var untouched = await owner.PutAsJsonAsync(path, new { });
        using var cleared = await owner.PutAsJsonAsync(path, new { max_total_cover = (decimal?)null, notes = (string?)null });
        using var backwards = await owner.PutAsJsonAsync(path, new { ends_on = Day(-60) });
        using var invalid = await owner.PutAsJsonAsync(path, new { insurer = (string?)null, coverage_percentage = 101m, status = "done" });
        using var readerChanges = await reader.PutAsJsonAsync(path, new { notes = "No" });
        using var readerCreates = await reader.PostAsJsonAsync(Policies, PolicyBody());
        using var cover = await owner.PostAsJsonAsync($"{path}/covers", new { customer_id = customer, insured_limit = 100m });
        using var deleteWithCover = await owner.DeleteAtAsync(path);
        using var coverDeleted = await owner.DeleteAtAsync($"{Covers}/{(await cover.ReadJsonAsync()).GetProperty("data").Id()}");
        using var deleted = await owner.DeleteAtAsync(path);
        using var gone = await owner.GetAtAsync(path);

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Euler Hermes", "POL-1", "EUR", 90m, "active", true, 0m), (Text(policy, "insurer"), Text(policy, "policy_number"), Text(policy, "currency"), Number(policy, "coverage_percentage"), Text(policy, "status"), policy.GetProperty("is_in_force").GetBoolean(), Number(policy, "granted_total")));
        Assert.Equal(Day(-30), Text(policy, "starts_on"));
        Assert.Equal(JsonValueKind.Null, policy.GetProperty("max_total_cover").ValueKind);
        Assert.Equal(policy.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Single((await active.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await cancelledOnes.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        (await badStatus.ReadJsonAsync()).AssertErrors("status");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var after = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Renewed", 5_000.5m, "CHF"), (Text(after, "notes"), Number(after, "max_total_cover"), Text(after, "currency")));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        var reset = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null), (reset.GetProperty("max_total_cover").ValueKind, reset.GetProperty("notes").ValueKind));
        Assert.Equal("credit_management_insurance_dates", (await backwards.ReadJsonAsync()).RuleCode());
        (await invalid.ReadJsonAsync()).AssertErrors("insurer", "coverage_percentage", "status");
        Assert.Equal(HttpStatusCode.Forbidden, readerChanges.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreates.StatusCode);
        Assert.Equal("credit_management_insurance_policy_has_covers", (await deleteWithCover.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NoContent, coverDeleted.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("credit_management_insurance_policy_not_found", (await gone.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Policy_IsRefused_WhenItIsIncomplete()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmPolicyRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Policies, new { });
        using var wrongType = await owner.PostAsJsonAsync(Policies, new { insurer = 5, policy_number = 6, starts_on = "tomorrow", ends_on = 7, currency = 8, coverage_percentage = "lots", max_total_cover = "much", status = 9, notes = 10 });
        using var invalid = await owner.PostAsJsonAsync(Policies, PolicyBody(currency: "EU", coverage: 0m));
        using var tooLong = await owner.PostAsJsonAsync(Policies, new { insurer = new string('i', 161), policy_number = new string('p', 81), starts_on = Day(0), ends_on = Day(10), currency = "EURO", coverage_percentage = 90m, max_total_cover = 0m, status = "done", notes = new string('n', 2001) });
        using var sameDay = await owner.PostAsJsonAsync(Policies, new { insurer = "A", policy_number = "B", starts_on = Day(5), ends_on = Day(5), currency = "EUR", coverage_percentage = 50m });
        using var missingShow = await owner.GetAtAsync($"{Policies}/{Guid.NewGuid()}");
        using var missingPut = await owner.PutAsJsonAsync($"{Policies}/{Guid.NewGuid()}", new { notes = "x" });
        using var missingDelete = await owner.DeleteAtAsync($"{Policies}/{Guid.NewGuid()}");
        using var missingCover = await owner.PostAsJsonAsync($"{Policies}/{Guid.NewGuid()}/covers", new { customer_id = Guid.NewGuid(), insured_limit = 1m });

        (await empty.ReadJsonAsync()).AssertErrors("insurer", "policy_number", "starts_on", "ends_on", "currency", "coverage_percentage");
        (await wrongType.ReadJsonAsync()).AssertErrors("starts_on", "coverage_percentage", "max_total_cover");
        (await invalid.ReadJsonAsync()).AssertErrors("currency", "coverage_percentage");
        (await tooLong.ReadJsonAsync()).AssertErrors("insurer", "policy_number", "currency", "max_total_cover", "status", "notes");
        Assert.Equal("credit_management_insurance_dates", (await sameDay.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missingShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPut.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingCover.StatusCode);
    }

    [Fact]
    public async Task Covers_StayWithinThePolicyAndItsTotalCover()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCovers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var first = await factory.AddContactAsync(world.Tenant, "Cliente Uno", country: "IT");
        var second = await factory.AddContactAsync(world.Tenant, "Cliente Due", country: "IT");
        using var policyResponse = await owner.PostAsJsonAsync(Policies, PolicyBody(max: 1_000m));
        var policyId = (await policyResponse.ReadJsonAsync()).GetProperty("data").Id();
        var path = $"{Policies}/{policyId}/covers";

        using var granted = await owner.PostAsJsonAsync(path, new { customer_id = first, insured_limit = 600m, notes = "Key account" });
        using var duplicate = await owner.PostAsJsonAsync(path, new { customer_id = first, insured_limit = 10m });
        using var overTotal = await owner.PostAsJsonAsync(path, new { customer_id = second, insured_limit = 500m });
        using var requested = await owner.PostAsJsonAsync(path, new { customer_id = second, insured_limit = 900m, status = "requested" });
        var requestedCover = (await requested.ReadJsonAsync()).GetProperty("data");
        var coverPath = $"{Covers}/{requestedCover.Id()}";
        using var grantTooMuch = await owner.PutAsJsonAsync(coverPath, new { insured_limit = 500m, status = "granted" });
        using var grantRight = await owner.PutAsJsonAsync(coverPath, new { insured_limit = 400m, status = "granted", expires_on = Day(100) });
        using var policyTooSmall = await owner.PutAsJsonAsync($"{Policies}/{policyId}", new { max_total_cover = 999m });
        using var policyEnough = await owner.PutAsJsonAsync($"{Policies}/{policyId}", new { max_total_cover = 1_000m });
        using var shown = await reader.GetAtAsync($"{Policies}/{policyId}");
        using var outlasts = await owner.PutAsJsonAsync(coverPath, new { expires_on = Day(2_000) });
        using var movesCustomer = await owner.PutAsJsonAsync(coverPath, new { customer_id = first });
        using var badAmount = await owner.PutAsJsonAsync(coverPath, new { insured_limit = 0m, status = "done" });
        using var wrongType = await owner.PostAsJsonAsync(path, new { customer_id = "x", insured_limit = "lots", granted_on = "today", expires_on = 5, notes = 6 });
        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var unknownCustomer = await owner.PostAsJsonAsync(path, new { customer_id = Guid.NewGuid(), insured_limit = 1m });
        using var denied = await reader.PostAsJsonAsync(path, new { customer_id = first, insured_limit = 1m });
        using var deniedChange = await reader.PutAsJsonAsync(coverPath, new { notes = "No" });
        using var deniedDelete = await reader.DeleteAtAsync(coverPath);
        using var all = await reader.GetAtAsync($"{Covers}?policy_id={policyId}");
        using var byCustomer = await reader.GetAtAsync($"{Covers}?customer_id={second}&status=granted");
        using var none = await reader.GetAtAsync($"{Covers}?status=refused");
        using var badFilters = await reader.GetAtAsync($"{Covers}?policy_id=x&customer_id=y&status=done");
        using var missingChange = await owner.PutAsJsonAsync($"{Covers}/{Guid.NewGuid()}", new { notes = "x" });
        using var missingDelete = await owner.DeleteAtAsync($"{Covers}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, granted.StatusCode);
        var cover = (await granted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("granted", 600m, "Cliente Uno", "Key account", policyId), (Text(cover, "status"), Number(cover, "insured_limit"), Text(cover, "customer_name"), Text(cover, "notes"), Text(cover, "policy_id")));
        AssertNear(0, Text(cover, "granted_on"));
        Assert.Equal(Day(335), Text(cover, "expires_on"));
        Assert.Equal("credit_management_insurance_duplicate", (await duplicate.ReadJsonAsync()).RuleCode());
        var exceeded = await overTotal.ReadJsonAsync();
        Assert.Equal("credit_management_insurance_total_exceeded", exceeded.RuleCode());
        Assert.True(exceeded.HasError("insured_limit"));
        Assert.Equal(HttpStatusCode.Created, requested.StatusCode);
        Assert.Equal(JsonValueKind.Null, requestedCover.GetProperty("granted_on").ValueKind);
        Assert.Equal("credit_management_insurance_total_exceeded", (await grantTooMuch.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, grantRight.StatusCode);
        var regranted = (await grantRight.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("granted", 400m, Day(100)), (Text(regranted, "status"), Number(regranted, "insured_limit"), Text(regranted, "expires_on")));
        AssertNear(0, Text(regranted, "granted_on"));
        var tooSmall = await policyTooSmall.ReadJsonAsync();
        Assert.Equal("credit_management_insurance_total_exceeded", tooSmall.RuleCode());
        Assert.True(tooSmall.HasError("max_total_cover"));
        Assert.Equal(HttpStatusCode.OK, policyEnough.StatusCode);
        var summary = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1_000m, 1_000m), (Number(summary, "granted_total"), Number(summary, "max_total_cover")));
        Assert.Equal("credit_management_insurance_period", (await outlasts.ReadJsonAsync()).RuleCode());
        (await movesCustomer.ReadJsonAsync()).AssertErrors("customer_id");
        (await badAmount.ReadJsonAsync()).AssertErrors("insured_limit", "status");
        (await wrongType.ReadJsonAsync()).AssertErrors("customer_id", "insured_limit", "granted_on", "expires_on", "notes");
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "insured_limit");
        Assert.Equal("credit_management_customer_not_found", (await unknownCustomer.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDelete.StatusCode);
        Assert.Equal(["Cliente Due", "Cliente Uno"], (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => Text(row, "customer_name")).Order(StringComparer.Ordinal));
        Assert.Equal([requestedCover.Id()], (await byCustomer.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.Id()));
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        (await badFilters.ReadJsonAsync()).AssertErrors("policy_id", "customer_id", "status");
        Assert.Equal("credit_management_insurance_cover_not_found", (await missingChange.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Fact]
    public async Task Covers_ArePossibleOnlyUnderAPolicyInForce()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCoverForce");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Polizza", country: "IT");
        var other = await factory.AddContactAsync(world.Tenant, "Cliente Altro", country: "IT");
        using var future = await owner.PostAsJsonAsync(Policies, PolicyBody(start: Day(30), end: Day(400)));
        using var live = await owner.PostAsJsonAsync(Policies, PolicyBody());
        var futureId = (await future.ReadJsonAsync()).GetProperty("data").Id();
        var liveId = (await live.ReadJsonAsync()).GetProperty("data").Id();

        using var notYet = await owner.PostAsJsonAsync($"{Policies}/{futureId}/covers", new { customer_id = customer, insured_limit = 10m });
        using var refusedCover = await owner.PostAsJsonAsync($"{Policies}/{futureId}/covers", new { customer_id = customer, insured_limit = 10m, status = "refused" });
        using var cover = await owner.PostAsJsonAsync($"{Policies}/{liveId}/covers", new { customer_id = other, insured_limit = 70m });
        var coverPath = $"{Covers}/{(await cover.ReadJsonAsync()).GetProperty("data").Id()}";
        using var cancelled = await owner.PutAsJsonAsync($"{Policies}/{liveId}", new { status = "cancelled" });
        using var liveOnCancelled = await owner.PutAsJsonAsync(coverPath, new { notes = "Still here" });
        using var newOnCancelled = await owner.PostAsJsonAsync($"{Policies}/{liveId}/covers", new { customer_id = customer, insured_limit = 5m });
        using var withdrawn = await owner.PutAsJsonAsync(coverPath, new { status = "withdrawn" });
        using var active = await owner.GetAtAsync($"{Policies}?status=active");

        Assert.Equal("credit_management_insurance_policy_not_active", (await notYet.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, refusedCover.StatusCode);
        Assert.Equal(HttpStatusCode.Created, cover.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.False((await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("is_in_force").GetBoolean());
        Assert.Equal("credit_management_insurance_policy_not_active", (await liveOnCancelled.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_insurance_policy_not_active", (await newOnCancelled.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, withdrawn.StatusCode);
        Assert.Equal(["POL-1"], (await active.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => Text(row, "policy_number")).Distinct());
    }

    [Fact]
    public async Task InsuredLimit_FollowsTheCoversAndTheDashboardCountsThePolicies()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmInsuredLimit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var covered = await factory.AddContactAsync(world.Tenant, "Cliente Coperto", country: "IT");
        var profiled = await factory.AddContactAsync(world.Tenant, "Cliente Con Fido", country: "IT");
        var bare = await factory.AddContactAsync(world.Tenant, "Cliente Nudo", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, profiled, "INV-INS-A", Today.AddDays(-10), Today.AddDays(20), 900m);
        using var limit = await owner.PostAsJsonAsync($"{CreditManagementTestSupport.ReceivablesRoot}/credit-limits", CreditManagementTestSupport.LimitBody(profiled, granted: 2_000m, insured: 1_500m, policy: "POL-X"));
        using var soon = await owner.PostAsJsonAsync(Policies, PolicyBody(end: Day(20)));
        using var later = await owner.PostAsJsonAsync(Policies, PolicyBody(number: "POL-2", end: Day(200)));
        var soonId = (await soon.ReadJsonAsync()).GetProperty("data").Id();
        var laterId = (await later.ReadJsonAsync()).GetProperty("data").Id();

        using var beforeCovers = await owner.GetAtAsync($"{Root}/customers/{profiled}/exposure");
        using var coverOne = await owner.PostAsJsonAsync($"{Policies}/{soonId}/covers", new { customer_id = covered, insured_limit = 300m });
        using var coverTwo = await owner.PostAsJsonAsync($"{Policies}/{laterId}/covers", new { customer_id = covered, insured_limit = 200.25m });
        using var coverThree = await owner.PostAsJsonAsync($"{Policies}/{laterId}/covers", new { customer_id = profiled, insured_limit = 400m });
        using var coveredExposure = await owner.GetAtAsync($"{Root}/customers/{covered}/exposure");
        using var profiledExposure = await owner.GetAtAsync($"{Root}/customers/{profiled}/exposure");
        using var bareExposure = await owner.GetAtAsync($"{Root}/customers/{bare}/exposure");
        using var list = await owner.GetAtAsync($"{Root}/exposures");
        using var dashboard = await owner.GetAtAsync($"{Root}/dashboard");

        Assert.True(limit.IsSuccessStatusCode);
        Assert.Equal(1_500m, Number((await beforeCovers.ReadJsonAsync()).GetProperty("data"), "insured_limit"));
        Assert.Equal(HttpStatusCode.Created, coverOne.StatusCode);
        Assert.Equal(HttpStatusCode.Created, coverTwo.StatusCode);
        Assert.Equal(HttpStatusCode.Created, coverThree.StatusCode);
        Assert.Equal(500.25m, Number((await coveredExposure.ReadJsonAsync()).GetProperty("data"), "insured_limit"));
        var profiledData = (await profiledExposure.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((400m, 500m), (Number(profiledData, "insured_limit"), Number(profiledData, "uninsured_exposure")));
        Assert.Equal(0m, Number((await bareExposure.ReadJsonAsync()).GetProperty("data"), "insured_limit"));
        var row = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => string.Equals(Text(r, "customer_name"), "Cliente Con Fido", StringComparison.Ordinal));
        Assert.Equal(400m, Number(row, "insured_limit"));
        var insurance = (await dashboard.ReadJsonAsync()).GetProperty("data").GetProperty("insurance");
        Assert.Equal((2, 900.25m, 1), (insurance.GetProperty("active_policies").GetInt32(), Number(insurance, "insured_total"), insurance.GetProperty("expiring_within_30_days").GetInt32()));
    }

    [Fact]
    public async Task Insurance_BelongsToItsCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmInsOwn");
        var other = await factory.SeedPurchasesWorldAsync("CmInsOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Mio", country: "IT");
        using var created = await owner.PostAsJsonAsync(Policies, PolicyBody());
        var policyId = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var cover = await owner.PostAsJsonAsync($"{Policies}/{policyId}/covers", new { customer_id = customer, insured_limit = 50m });
        var coverId = (await cover.ReadJsonAsync()).GetProperty("data").Id();

        using var show = await stranger.GetAtAsync($"{Policies}/{policyId}");
        using var change = await stranger.PutAsJsonAsync($"{Policies}/{policyId}", new { notes = "x" });
        using var delete = await stranger.DeleteAtAsync($"{Policies}/{policyId}");
        using var addCover = await stranger.PostAsJsonAsync($"{Policies}/{policyId}/covers", new { customer_id = customer, insured_limit = 1m });
        using var changeCover = await stranger.PutAsJsonAsync($"{Covers}/{coverId}", new { notes = "x" });
        using var deleteCover = await stranger.DeleteAtAsync($"{Covers}/{coverId}");
        using var policies = await stranger.GetAtAsync(Policies);
        using var covers = await stranger.GetAtAsync(Covers);

        foreach (var response in new[] { show, change, delete, addCover, changeCover, deleteCover })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Empty((await policies.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await covers.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static void AssertNear(int offset, string actual) =>
        Assert.InRange(Math.Abs(DateOnly.ParseExact(actual, "yyyy-MM-dd", CultureInfo.InvariantCulture).DayNumber - Today.AddDays(offset).DayNumber), 0, 1);

    private static string Day(int offset) => Today.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static object PolicyBody(string number = "POL-1", string? start = null, string? end = null, decimal? max = null, string currency = "EUR", decimal coverage = 90m) => new
    {
        insurer = "Euler Hermes",
        policy_number = number,
        starts_on = start ?? Day(-30),
        ends_on = end ?? Day(335),
        currency,
        coverage_percentage = coverage,
        max_total_cover = max,
    };

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).AsDecimal();
}
