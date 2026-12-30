// <copyright file="CreditLimitRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The credit limit requests: the request, the decision of an approver and the limit that comes out of it.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditLimitRequestsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/credit-management";
    private const string Requests = Root + "/limit-requests";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Request_TakesTheProposalOfTheScore_AndIsApprovedByAnotherUser()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmLimitFlow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var requester = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        await SeedManualScorecardAsync(owner);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Fido", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-LR-A", Today.AddMonths(-2), Today.AddMonths(-1), 12_000m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-LR-B", Today.AddMonths(-6), Today.AddMonths(-5), 12_000m, paid: 12_000m);
        _ = await factory.SeedLimitAsync(world.Tenant, customer, granted: 1_000m);
        using var scored = await owner.PostAsJsonAsync($"{Root}/scores", new { customer_id = customer, manual_inputs = new { a = 80m, b = 50m } });

        using var created = await requester.PostAsJsonAsync(Requests, new { customer_id = customer, reason = "Bigger orders" });
        using var again = await requester.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 10m });
        var request = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Requests}/{request.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var listed = await reader.GetAtAsync(Requests);
        using var byStatus = await reader.GetAtAsync($"{Requests}?status=pending&customer_id={customer}");
        using var approved = await reader.GetAtAsync($"{Requests}?status=approved");
        using var badStatus = await reader.GetAtAsync($"{Requests}?status=done&customer_id=nope");
        using var byRequester = await requester.PostEmptyAsync($"{path}/approve");
        using var readerApproves = await reader.PostEmptyAsync($"{path}/approve");
        using var noNote = await owner.PostAsJsonAsync($"{path}/approve", new { approved_limit = 5_000m });
        using var past = await owner.PostAsJsonAsync($"{path}/approve", new { approved_limit = 3_000m, valid_until = Today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var wrongType = await owner.PostAsJsonAsync($"{path}/approve", new { approved_limit = "lots", decision_note = new string('n', 2001) });
        using var decided = await owner.PostAsJsonAsync($"{path}/approve", new { approved_limit = 5_000m, decision_note = "Strategic customer", valid_until = Today.AddDays(60).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var exposure = await owner.GetAtAsync($"{Root}/customers/{customer}/exposure");
        using var decidedAgain = await owner.PostAsJsonAsync($"{path}/approve", new { });
        using var cancelDecided = await requester.PostEmptyAsync($"{path}/cancel");
        using var rejectDecided = await owner.PostAsJsonAsync($"{path}/reject", new { decision_note = "Too late" });
        using var afterwards = await owner.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 6_000m });

        Assert.Equal(HttpStatusCode.Created, scored.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        // A request without a stated currency is in the accounting currency of the company
        Assert.Equal(("pending", 3_600m, 3_600m, 1_000m, "CHF"), (Text(request, "status"), Number(request, "requested_limit"), Number(request, "proposed_limit"), Number(request, "current_limit"), Text(request, "currency")));
        Assert.Equal(("Cliente Fido", "Bigger orders"), (Text(request, "customer_name"), Text(request, "reason")));
        Assert.NotEqual(JsonValueKind.Null, request.GetProperty("score_id").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, request.GetProperty("requested_by").ValueKind);
        Assert.Equal("credit_management_limit_pending_exists", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(request.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Single((await byStatus.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await approved.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        (await badStatus.ReadJsonAsync()).AssertErrors("customer_id", "status");
        Assert.Equal(HttpStatusCode.Forbidden, byRequester.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerApproves.StatusCode);
        Assert.Equal("credit_management_limit_note_required", (await noNote.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_limit_valid_until_past", (await past.ReadJsonAsync()).RuleCode());
        (await wrongType.ReadJsonAsync()).AssertErrors("approved_limit", "decision_note");
        Assert.Equal(HttpStatusCode.OK, decided.StatusCode);
        var result = (await decided.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("approved", 5_000m, "Strategic customer"), (Text(result, "status"), Number(result, "approved_limit"), Text(result, "decision_note")));
        Assert.Equal(Today.AddDays(60).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Text(result, "valid_until"));
        Assert.NotEqual(JsonValueKind.Null, result.GetProperty("decided_at").ValueKind);
        Assert.Equal(5_000m, Number((await exposure.ReadJsonAsync()).GetProperty("data"), "credit_limit"));
        Assert.Equal("credit_management_limit_not_pending", (await decidedAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_limit_not_pending", (await cancelDecided.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_limit_not_pending", (await rejectDecided.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, afterwards.StatusCode);
        Assert.Equal(5_000m, Number((await afterwards.ReadJsonAsync()).GetProperty("data"), "current_limit"));
    }

    [Fact]
    public async Task Request_IsRefused_WhenItIsIncomplete()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmLimitRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Nuovo", country: "IT");

        using var empty = await owner.PostAsJsonAsync(Requests, new { });
        using var unknown = await owner.PostAsJsonAsync(Requests, new { customer_id = Guid.NewGuid() });
        using var noAmount = await owner.PostAsJsonAsync(Requests, new { customer_id = customer });
        using var invalid = await owner.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = -5m, currency = "EU", reason = new string('r', 2001) });
        using var wrongType = await owner.PostAsJsonAsync(Requests, new { customer_id = "x", requested_limit = "lots", valid_until = "tomorrow" });
        using var pastDay = await owner.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 100m, valid_until = Today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var denied = await reader.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 100m });
        using var missingShow = await owner.GetAtAsync($"{Requests}/{Guid.NewGuid()}");
        using var missingApprove = await owner.PostEmptyAsync($"{Requests}/{Guid.NewGuid()}/approve");
        using var missingReject = await owner.PostAsJsonAsync($"{Requests}/{Guid.NewGuid()}/reject", new { decision_note = "No" });
        using var missingCancel = await owner.PostEmptyAsync($"{Requests}/{Guid.NewGuid()}/cancel");

        (await empty.ReadJsonAsync()).AssertErrors("customer_id");
        Assert.Equal("credit_management_customer_not_found", (await unknown.ReadJsonAsync()).RuleCode());
        var missing = await noAmount.ReadJsonAsync();
        Assert.Equal("credit_management_limit_amount_missing", missing.RuleCode());
        Assert.True(missing.HasError("requested_limit"));
        (await invalid.ReadJsonAsync()).AssertErrors("requested_limit", "currency", "reason");
        (await wrongType.ReadJsonAsync()).AssertErrors("customer_id", "requested_limit", "valid_until");
        Assert.Equal("credit_management_limit_valid_until_past", (await pastDay.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingShow.StatusCode);
        Assert.Equal("credit_management_limit_request_not_found", (await missingShow.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missingApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingCancel.StatusCode);
    }

    [Fact]
    public async Task Decision_IsLeftToAnApproverOtherThanTheRequester()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmLimitDecide");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "lr", "admin"));
        using var manager = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "lr", "sales_manager"));
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Decisione", country: "IT");

        using var created = await owner.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 700m, currency = "chf" });
        var path = $"{Requests}/{(await created.ReadJsonAsync()).GetProperty("data").Id()}";
        using var ownRequest = await owner.PostAsJsonAsync($"{path}/reject", new { decision_note = "Mine" });
        using var ownApproval = await owner.PostEmptyAsync($"{path}/approve");
        using var byManager = await manager.PostAsJsonAsync($"{path}/reject", new { decision_note = "Not for me" });
        using var noNote = await admin.PostAsJsonAsync($"{path}/reject", new { });
        using var rejected = await admin.PostAsJsonAsync($"{path}/reject", new { decision_note = "Too risky" });
        using var next = await owner.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = 800m });
        using var cancelled = await owner.PostEmptyAsync($"{Requests}/{(await next.ReadJsonAsync()).GetProperty("data").Id()}/cancel");
        using var latest = await manager.GetAtAsync($"{Requests}?status=cancelled");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("CHF", Text((await created.ReadJsonAsync()).GetProperty("data"), "currency"));
        Assert.Equal("credit_management_limit_same_user", (await ownRequest.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_limit_same_user", (await ownApproval.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, byManager.StatusCode);
        (await noNote.ReadJsonAsync()).AssertErrors("decision_note");
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        var result = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("rejected", "Too risky"), (Text(result, "status"), Text(result, "decision_note")));
        Assert.NotEqual(JsonValueKind.Null, result.GetProperty("decided_by").ValueKind);
        Assert.Equal(HttpStatusCode.Created, next.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", Text((await cancelled.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Single((await latest.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Approval_DefaultsToTheRequestedLimit_AndKeepsTheInsuranceOfTheLimitInForce()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmLimitApply");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "lr", "admin"));
        var fresh = await factory.AddContactAsync(world.Tenant, "Cliente Senza Fido", country: "IT");
        var insured = await factory.AddContactAsync(world.Tenant, "Cliente Assicurato", country: "IT");
        var sameDay = await factory.AddContactAsync(world.Tenant, "Cliente Di Oggi", country: "IT");
        using var insuredLimit = await owner.PostAsJsonAsync($"{CreditManagementTestSupport.ReceivablesRoot}/credit-limits", CreditManagementTestSupport.LimitBody(insured, granted: 2_000m, insured: 1_500m, policy: "POL-1"));
        _ = await factory.SeedLimitAsync(world.Tenant, sameDay, granted: 400m, fromOffset: 0);

        var freshPath = await AskAsync(owner, fresh, 700m, validUntil: Today.AddDays(30));
        var insuredPath = await AskAsync(owner, insured, 2_500m);
        var sameDayPath = await AskAsync(owner, sameDay, 900m);
        using var freshApproved = await admin.PostEmptyAsync($"{freshPath}/approve");
        using var insuredApproved = await admin.PostAsJsonAsync($"{insuredPath}/approve", new { decision_note = "Renewal" });
        using var sameDayApproved = await admin.PostAsJsonAsync($"{sameDayPath}/approve", new { approved_limit = 950m });
        using var freshExposure = await owner.GetAtAsync($"{Root}/customers/{fresh}/exposure");
        using var insuredExposure = await owner.GetAtAsync($"{Root}/customers/{insured}/exposure");
        using var sameDayExposure = await owner.GetAtAsync($"{Root}/customers/{sameDay}/exposure");

        Assert.Equal(HttpStatusCode.Created, insuredLimit.StatusCode);
        var first = (await freshApproved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("approved", 700m), (Text(first, "status"), Number(first, "approved_limit")));
        Assert.Equal(Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), Text(first, "valid_until"));
        Assert.Equal(HttpStatusCode.OK, insuredApproved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sameDayApproved.StatusCode);
        Assert.Equal(700m, Number((await freshExposure.ReadJsonAsync()).GetProperty("data"), "credit_limit"));
        var kept = (await insuredExposure.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((2_500m, 1_500m), (Number(kept, "credit_limit"), Number(kept, "insured_limit")));
        Assert.Equal(950m, Number((await sameDayExposure.ReadJsonAsync()).GetProperty("data"), "credit_limit"));
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Number(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static async Task<string> AskAsync(HttpClient client, Guid customer, decimal limit, DateOnly? validUntil = null)
    {
        using var response = await client.PostAsJsonAsync(Requests, new { customer_id = customer, requested_limit = limit, valid_until = validUntil?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return $"{Requests}/{(await response.ReadJsonAsync()).GetProperty("data").Id()}";
    }

    private static async Task SeedManualScorecardAsync(HttpClient client)
    {
        using var a = await client.PostAsJsonAsync($"{Root}/scorecard/factors", new { code = "a", name = "Factor A", source = "manual", weight = 60m, sort_order = 1 });
        using var b = await client.PostAsJsonAsync($"{Root}/scorecard/factors", new { code = "b", name = "Factor B", source = "manual", weight = 40m, sort_order = 2 });
        using var top = await client.PostAsJsonAsync($"{Root}/scorecard/bands", new { code = "A", name = "Top", min_score = 80m, max_score = 100m, risk_level = "low", limit_multiplier = 1.5m, limit_ceiling = 50_000m });
        using var fair = await client.PostAsJsonAsync($"{Root}/scorecard/bands", new { code = "C", name = "Fair", min_score = 0m, max_score = 79.99m, risk_level = "medium", limit_multiplier = 0.6m, limit_ceiling = 30_000m });
        Assert.All([a, b, top, fair], r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
    }
}
