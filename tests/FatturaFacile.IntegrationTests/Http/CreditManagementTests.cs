// <copyright file="CreditManagementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BlanketAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.CreditManagementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CreditManagementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task CustomerCredit_EvaluatesTheProfileOfTheCustomer()
    {
        var world = await factory.SeedCatalogWorldAsync("CmProfile");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var profile = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");

        Assert.Equal(contact.ToString(), profile.GetProperty("customer_id").GetString());
        Assert.Equal(0m, profile.GetProperty("credit_limit").AsDecimal());
        Assert.Equal(0m, profile.GetProperty("total_exposure").AsDecimal());
        Assert.False(profile.GetProperty("is_credit_hold").GetBoolean());
    }

    [Fact]
    public async Task CustomerCredit_OfAnUnknownCustomer_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("CmProfile404");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{CustomerCreditRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SetLimit_UpdatesTheProfileAndIsReadBack()
    {
        var world = await factory.SeedCatalogWorldAsync("CmSetLimit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync($"{CustomerCreditRoot}/limit", new { customer_id = contact, credit_limit = 2500.5m });
        var json = await response.ReadJsonAsync();
        var profile = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2500.5m, json.GetProperty("data").GetProperty("credit_limit").AsDecimal());
        Assert.Equal(2500.5m, profile.GetProperty("credit_limit").AsDecimal());
    }

    [Fact]
    public async Task SetLimit_ValidatesTheBody()
    {
        var world = await factory.SeedCatalogWorldAsync("CmSetLimitInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{CustomerCreditRoot}/limit";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var negative = await client.PostAsJsonAsync(path, new { customer_id = contact, credit_limit = -1 });
        using var decimals = await client.PostAsJsonAsync(path, new { customer_id = contact, credit_limit = 10.123m });
        using var unknown = await client.PostAsJsonAsync(path, new { customer_id = Guid.NewGuid(), credit_limit = 10 });
        using var text = await client.PostAsJsonAsync(path, new { customer_id = "not-a-uuid", credit_limit = "abc" });

        foreach (var response in new[] { empty, negative, decimals, unknown, text })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyJson = await empty.ReadJsonAsync();
        Assert.True(emptyJson.HasError("customer_id"));
        Assert.True(emptyJson.HasError("credit_limit"));
        Assert.True((await negative.ReadJsonAsync()).HasError("credit_limit"));
        Assert.True((await decimals.ReadJsonAsync()).HasError("credit_limit"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("customer_id"));
        var textJson = await text.ReadJsonAsync();
        Assert.True(textJson.HasError("customer_id"));
        Assert.True(textJson.HasError("credit_limit"));
    }

    [Fact]
    public async Task ReleaseHold_ReleasesAnActiveHoldOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("CmRelease");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var hold = await factory.SeedHoldAsync(client, world.Tenant, contact);
        var path = $"{CustomerCreditRoot}/holds/{hold}/release";

        using var release = await client.PostAsJsonAsync(path, new { notes = "Paid in advance" });
        using var again = await client.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
        var data = (await release.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((hold.ToString(), "released"), (data.GetProperty("hold_id").GetString(), data.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task ReleaseHold_WithoutABody_IsAccepted()
    {
        var world = await factory.SeedCatalogWorldAsync("CmReleaseNoBody");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var hold = await factory.SeedHoldAsync(client, world.Tenant, contact);

        using var release = await client.PostAsync(new Uri($"{CustomerCreditRoot}/holds/{hold}/release", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
    }

    [Fact]
    public async Task ReleaseHold_OfAnUnknownHoldIsNotFoundAndLongNotesAreRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("CmReleaseInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var hold = await factory.SeedHoldAsync(client, world.Tenant, contact);

        using var unknown = await client.PostActionAsync($"{CustomerCreditRoot}/holds/{Guid.NewGuid()}/release");
        using var tooLong = await client.PostAsJsonAsync($"{CustomerCreditRoot}/holds/{hold}/release", new { notes = new string('n', 2001) });
        using var notText = await client.PostAsJsonAsync($"{CustomerCreditRoot}/holds/{hold}/release", new { notes = 5 });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("notes"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notText.StatusCode);
        Assert.True((await notText.ReadJsonAsync()).HasError("notes"));
    }

    [Fact]
    public async Task Status_ReportsTheLimitInForceAndTheAvailableCredit()
    {
        var world = await factory.SeedCatalogWorldAsync("CmStatus");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        _ = await factory.SeedLimitAsync(world.Tenant, contact, 1000m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var status = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit");

        Assert.Equal(contact.ToString(), status.GetProperty("customer_id").GetString());
        Assert.Equal(1000m, status.GetProperty("limit").GetProperty("granted_limit").AsDecimal());
        Assert.Equal(0m, status.GetProperty("exposure").GetProperty("total_exposure").AsDecimal());
        Assert.Equal(0m, status.GetProperty("utilization_percent").AsDecimal());
        Assert.Equal(1000m, status.GetProperty("available_credit").AsDecimal());
        Assert.False(status.GetProperty("is_blocked").GetBoolean());
        Assert.Equal("ok", status.GetProperty("decision").GetProperty("outcome").GetString());
        Assert.Empty(status.GetProperty("overrides").EnumerateArray());
    }

    [Fact]
    public async Task Status_WithoutALimit_HasNoUtilization()
    {
        var world = await factory.SeedCatalogWorldAsync("CmStatusNoLimit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var status = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit");

        Assert.Equal(JsonValueKind.Null, status.GetProperty("limit").ValueKind);
        Assert.Equal(JsonValueKind.Null, status.GetProperty("utilization_percent").ValueKind);
    }

    [Fact]
    public async Task Limits_ListsTheHistoryLatestStartFirst()
    {
        var world = await factory.SeedCatalogWorldAsync("CmList");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        var older = await factory.SeedLimitAsync(world.Tenant, contact, 100m, fromOffset: -200, toOffset: -101);
        var newer = await factory.SeedLimitAsync(world.Tenant, contact, 200m, fromOffset: -100);
        _ = await factory.SeedLimitAsync(world.Tenant, other, 999m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([newer.ToString(), older.ToString()], (await response.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task StoreLimit_CreatesTheLimitClosesTheReplacedOneAndSyncsTheProfile()
    {
        var world = await factory.SeedCatalogWorldAsync("CmStore");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateLimitAsync(LimitBody(contact, 500m, fromOffset: -30));

        var second = await client.CreateLimitAsync(LimitBody(contact, 800m, fromOffset: -10, insured: 400m, policy: "POL-1"));
        var history = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");
        var profile = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");

        Assert.Equal((contact.ToString(), 800m, 400m, "POL-1", "warning"), (second.GetProperty("customer_id").GetString(), second.GetProperty("granted_limit").AsDecimal(), second.GetProperty("insured_limit").AsDecimal(), second.GetProperty("policy_number").GetString(), second.GetProperty("reaction_policy").GetString()));
        Assert.Equal(DateText(-11), history.EnumerateArray().Single(row => string.Equals(row.Id(), first.Id(), StringComparison.Ordinal)).GetProperty("valid_to").GetString());
        Assert.Equal([second.Id(), first.Id()], history.EnumerateArray().Select(row => row.Id()));
        Assert.Equal(800m, profile.GetProperty("credit_limit").AsDecimal());
    }

    [Fact]
    public async Task StoreLimit_ValidatesTheBody()
    {
        var world = await factory.SeedCatalogWorldAsync("CmStoreInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ReceivablesRoot}/credit-limits";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var badPeriod = await client.PostAsJsonAsync(path, LimitBody(contact, fromOffset: -1, toOffset: -5));
        using var uninsured = await client.PostAsJsonAsync(path, LimitBody(contact, insured: 100m));
        using var badReaction = await client.PostAsJsonAsync(path, LimitBody(contact, reaction: "explode"));
        using var negative = await client.PostAsJsonAsync(path, LimitBody(contact, granted: -1m));
        using var unknown = await client.PostAsJsonAsync(path, LimitBody(Guid.NewGuid()));
        using var texts = await client.PostAsJsonAsync(path, new { customer_id = "x", currency = 5, granted_limit = "x", valid_from = "tomorrow-ish", is_active = "maybe", max_overdue_days = "soon" });

        foreach (var response in new[] { empty, badPeriod, uninsured, badReaction, negative, unknown, texts })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyJson = await empty.ReadJsonAsync();
        foreach (var field in new[] { "currency", "customer_id", "granted_limit", "reaction_policy", "valid_from" })
        {
            Assert.True(emptyJson.HasError(field), field);
        }

        Assert.True((await badPeriod.ReadJsonAsync()).HasError("valid_to"));
        Assert.True((await uninsured.ReadJsonAsync()).HasError("policy_number"));
        Assert.True((await badReaction.ReadJsonAsync()).HasError("reaction_policy"));
        Assert.True((await negative.ReadJsonAsync()).HasError("granted_limit"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("customer_id"));
        var textsJson = await texts.ReadJsonAsync();
        foreach (var field in new[] { "customer_id", "currency", "granted_limit", "valid_from", "is_active", "max_overdue_days" })
        {
            Assert.True(textsJson.HasError(field), field);
        }

        var history = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");
        Assert.Empty(history.EnumerateArray());
    }

    [Fact]
    public async Task UpdateLimit_ChangesTheSentFieldsAndSyncsTheProfile()
    {
        var world = await factory.SeedCatalogWorldAsync("CmUpdate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var limit = await client.CreateLimitAsync(LimitBody(contact, 500m, reaction: "block_order"));

        using var response = await client.PutAsJsonAsync($"{ReceivablesRoot}/credit-limits/{limit.Id()}", new { granted_limit = 650m, notes = "Raised", insurer_name = (string?)null });
        var profile = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((650m, "Raised", "block_order"), (data.GetProperty("granted_limit").AsDecimal(), data.GetProperty("notes").GetString(), data.GetProperty("reaction_policy").GetString()));
        Assert.Equal(650m, profile.GetProperty("credit_limit").AsDecimal());
    }

    [Fact]
    public async Task UpdateLimit_RefusesAnInconsistentPeriodAndUnknownLimits()
    {
        var world = await factory.SeedCatalogWorldAsync("CmUpdateInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var limit = await client.CreateLimitAsync(LimitBody(contact, 500m, fromOffset: -5));
        var path = $"{ReceivablesRoot}/credit-limits/{limit.Id()}";

        using var period = await client.PutAsJsonAsync(path, new { valid_to = DateText(-10) });
        using var insured = await client.PutAsJsonAsync(path, new { insured_limit = 50 });
        using var nulls = await client.PutAsJsonAsync(path, new { currency = (string?)null, granted_limit = (decimal?)null });
        using var unknown = await client.PutAsJsonAsync($"{ReceivablesRoot}/credit-limits/{Guid.NewGuid()}", new { notes = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, period.StatusCode);
        Assert.True((await period.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, insured.StatusCode);
        Assert.True((await insured.ReadJsonAsync()).HasError("policy_number"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nulls.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task DeleteLimit_RemovesItAndResetsTheProfileLimit()
    {
        var world = await factory.SeedCatalogWorldAsync("CmDelete");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var limit = await client.CreateLimitAsync(LimitBody(contact, 500m));
        Assert.Equal(500m, (await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}")).GetProperty("credit_limit").AsDecimal());

        using var deleted = await client.DeleteAtAsync($"{ReceivablesRoot}/credit-limits/{limit.Id()}");
        using var again = await client.DeleteAtAsync($"{ReceivablesRoot}/credit-limits/{limit.Id()}");
        var history = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit-limits");
        var profile = await client.GetCreditDataAsync($"{CustomerCreditRoot}/{contact}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty(history.EnumerateArray());
        Assert.Equal(0m, profile.GetProperty("credit_limit").AsDecimal());
    }

    [Fact]
    public async Task Overrides_AreGrantedListedInTheStatusAndRevokedOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("CmOverride");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var granted = await client.GrantOverrideAsync(contact, "delivery_note", "Key account");
        var active = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit");
        using var revoke = await client.PostAsJsonAsync($"{ReceivablesRoot}/overrides/{granted.Id()}/revoke", new { reason = "Resolved" });
        using var again = await client.PostActionAsync($"{ReceivablesRoot}/overrides/{granted.Id()}/revoke");
        var afterwards = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/credit");

        Assert.Equal((contact.ToString(), "delivery_note", "Key account", world.Owner.ToString()), (granted.GetProperty("customer_id").GetString(), granted.GetProperty("scope").GetString(), granted.GetProperty("reason").GetString(), granted.GetProperty("authorized_by").GetString()));
        Assert.Equal([granted.Id()], active.GetProperty("overrides").EnumerateArray().Select(row => row.Id()));
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        var revoked = (await revoke.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Resolved", revoked.GetProperty("revoke_reason").GetString());
        Assert.NotEqual(JsonValueKind.Null, revoked.GetProperty("revoked_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("override"));
        Assert.Empty(afterwards.GetProperty("overrides").EnumerateArray());
    }

    [Fact]
    public async Task Overrides_ValidateTheBodyAndTheTargets()
    {
        var world = await factory.SeedCatalogWorldAsync("CmOverrideInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{ReceivablesRoot}/customers/{contact}/overrides";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var badScope = await client.PostAsJsonAsync(path, new { scope = "everything", reason = "Key account" });
        using var shortReason = await client.PostAsJsonAsync(path, new { scope = "all", reason = "abcd" });
        using var past = await client.PostAsJsonAsync(path, new { scope = "all", reason = "Key account", expires_at = "2000-01-01T00:00:00Z" });
        using var notADate = await client.PostAsJsonAsync(path, new { scope = "all", reason = "Key account", expires_at = "someday" });
        using var unknownCustomer = await client.PostAsJsonAsync($"{ReceivablesRoot}/customers/{Guid.NewGuid()}/overrides", new { scope = "all", reason = "Key account" });
        using var unknownOverride = await client.PostActionAsync($"{ReceivablesRoot}/overrides/{Guid.NewGuid()}/revoke");
        using var longReason = await client.PostAsJsonAsync($"{ReceivablesRoot}/overrides/{Guid.NewGuid()}/revoke", new { reason = new string('r', 2001) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyJson = await empty.ReadJsonAsync();
        Assert.True(emptyJson.HasError("scope"));
        Assert.True(emptyJson.HasError("reason"));
        Assert.True((await badScope.ReadJsonAsync()).HasError("scope"));
        Assert.True((await shortReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await past.ReadJsonAsync()).HasError("expires_at"));
        Assert.True((await notADate.ReadJsonAsync()).HasError("expires_at"));
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOverride.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longReason.StatusCode);
        Assert.True((await longReason.ReadJsonAsync()).HasError("reason"));
    }

    [Fact]
    public async Task Overrides_WithAFutureExpiry_AreGranted()
    {
        var world = await factory.SeedCatalogWorldAsync("CmOverrideExpiry");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync($"{ReceivablesRoot}/customers/{contact}/overrides", new { scope = "all", reason = "Key account", expires_at = "2099-01-01T00:00:00Z" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("expires_at").ValueKind);
    }

    [Fact]
    public async Task Risk_AssessesTheCustomer()
    {
        var world = await factory.SeedCatalogWorldAsync("CmRisk");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var risk = await client.GetCreditDataAsync($"{ReceivablesRoot}/customers/{contact}/risk");
        using var unknown = await client.GetAtAsync($"{ReceivablesRoot}/customers/{Guid.NewGuid()}/risk");

        Assert.Equal((0, "low", false), (risk.GetProperty("score").GetInt32(), risk.GetProperty("rating").GetString(), risk.GetProperty("blocked").GetBoolean()));
        Assert.Equal(6, risk.GetProperty("factors").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task CreditCheck_DecidesOnTheOperation()
    {
        var world = await factory.SeedCatalogWorldAsync("CmCheck");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var limited = await factory.AddContactAsync(world.Tenant, "Limited");
        _ = await factory.SeedLimitAsync(world.Tenant, limited, 100m, reaction: CreditReactionPolicy.BlockOrder);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var unlimited = await client.GetCreditDataAsync($"{ReceivablesRoot}/credit-check?customer_id={contact}");
        var within = await client.GetCreditDataAsync($"{ReceivablesRoot}/credit-check?customer_id={limited}&scope=order&amount=50");
        var above = await client.GetCreditDataAsync($"{ReceivablesRoot}/credit-check?customer_id={limited}&scope=order&amount=150.50");

        Assert.Equal("ok", unlimited.GetProperty("outcome").GetString());
        Assert.Equal("ok", within.GetProperty("outcome").GetString());
        Assert.Equal(("block", 150.5m, 100m), (above.GetProperty("outcome").GetString(), above.GetProperty("exposure").AsDecimal(), above.GetProperty("limit").AsDecimal()));
    }

    [Fact]
    public async Task CreditCheck_ValidatesTheQuery()
    {
        var world = await factory.SeedCatalogWorldAsync("CmCheckInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync($"{ReceivablesRoot}/credit-check");
        using var notAUuid = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id=abc");
        using var unknown = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={Guid.NewGuid()}");
        using var badScope = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={contact}&scope=all");
        using var badAmount = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={contact}&amount=abc");
        using var negative = await client.GetAtAsync($"{ReceivablesRoot}/credit-check?customer_id={contact}&amount=-1");

        foreach (var response in new[] { missing, notAUuid, unknown, badScope, badAmount, negative })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await missing.ReadJsonAsync()).HasError("customer_id"));
        Assert.True((await notAUuid.ReadJsonAsync()).HasError("customer_id"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("customer_id"));
        Assert.True((await badScope.ReadJsonAsync()).HasError("scope"));
        Assert.True((await badAmount.ReadJsonAsync()).HasError("amount"));
        Assert.True((await negative.ReadJsonAsync()).HasError("amount"));
    }
}
