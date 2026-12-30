// <copyright file="CreditPromisesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.CreditCollectionTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The promises to pay: recording them, closing them and marking the overdue ones as broken.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditPromisesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Promise_IsRecordedOnAnOpenCase_WithinTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmPromiseCreate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Promettente", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-PR-A", Today.AddDays(-60), Today.AddDays(-40), 1_000m);
        _ = await owner.CreateStrategyAsync();
        var created = await owner.OpenCaseAsync(new { customer_id = customer });
        var caseId = created.Str("id");

        using var empty = await owner.PostAsJsonAsync(Promises, new { });
        using var invalid = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 0m, promised_on = Day(1), notes = new string('n', 2001) });
        using var wrongType = await owner.PostAsJsonAsync(Promises, new { case_id = "x", promised_amount = "lots", promised_on = "soon" });
        using var unknownCase = await owner.PostAsJsonAsync(Promises, new { case_id = Guid.NewGuid(), promised_amount = 10m, promised_on = Day(1) });
        using var past = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 10m, promised_on = Day(-1) });
        using var tooMuch = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 1_500m, promised_on = Day(1) });
        using var denied = await reader.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 10m, promised_on = Day(1) });
        using var recorded = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 600m, promised_on = Day(5), notes = "By phone" });
        using var twice = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 100m, promised_on = Day(6) });
        using var advance = await owner.PostEmptyAsync($"{Cases}/{caseId}/advance");
        using var listed = await reader.GetAtAsync(Promises);
        using var byCase = await reader.GetAtAsync($"{Promises}?case_id={caseId}&status=pending");
        using var kept = await reader.GetAtAsync($"{Promises}?status=kept");
        using var badFilters = await reader.GetAtAsync($"{Promises}?case_id=x&status=done");
        var promised = await owner.ReadCaseAsync(caseId);

        (await empty.ReadJsonAsync()).AssertErrors("case_id", "promised_amount", "promised_on");
        (await invalid.ReadJsonAsync()).AssertErrors("promised_amount", "notes");
        (await wrongType.ReadJsonAsync()).AssertErrors("case_id", "promised_amount", "promised_on");
        Assert.Equal("credit_management_case_unknown", (await unknownCase.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_promise_past_date", (await past.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_promise_amount_exceeds", (await tooMuch.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        var promise = (await recorded.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("pending", 600m, Day(5), "By phone", caseId), (promise.Str("status"), promise.Num("promised_amount"), promise.Str("promised_on"), promise.Str("notes"), promise.Str("case_id")));
        Assert.True(promise.IsNil("paid_amount") && promise.IsNil("resolved_on"));
        Assert.False(promise.IsNil("recorded_by"));
        Assert.Equal("credit_management_promise_pending_exists", (await twice.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_promise_pending", (await advance.ReadJsonAsync()).RuleCode());
        Assert.Equal(("promised", Day(6)), (promised.Str("status"), promised.Str("next_action_on")));
        Assert.Equal(1, promised.GetProperty("promises").GetArrayLength());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byCase.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await kept.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await badFilters.ReadJsonAsync()).AssertErrors("case_id", "status");
    }

    [Fact]
    public async Task Promise_IsClosedAsBrokenOrKept_AndTheCaseFollows()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmPromiseResolve");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Che Paga Dopo", country: "IT");
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-PS-A", Today.AddDays(-60), Today.AddDays(-40), 1_000m);
        _ = await owner.CreateStrategyAsync();
        var created = await owner.OpenCaseAsync(new { customer_id = customer });
        var caseId = created.Str("id");
        var first = await Promise(owner, caseId, 600m);
        var path = $"{Promises}/{first.Str("id")}/resolve";

        using var noOutcome = await owner.PostAsJsonAsync(path, new { });
        using var invalid = await owner.PostAsJsonAsync(path, new { outcome = "done", paid_amount = -1m });
        using var wrongType = await owner.PostAsJsonAsync(path, new { outcome = "kept", paid_amount = "lots", resolved_on = "soon" });
        using var noPayment = await owner.PostAsJsonAsync(path, new { outcome = "kept" });
        using var below = await owner.PostAsJsonAsync(path, new { outcome = "kept", paid_amount = 500m });
        using var denied = await reader.PostAsJsonAsync(path, new { outcome = "broken" });
        using var missing = await owner.PostAsJsonAsync($"{Promises}/{Guid.NewGuid()}/resolve", new { outcome = "broken" });
        using var broken = await owner.PostAsJsonAsync(path, new { outcome = "broken", paid_amount = 100m });
        using var again = await owner.PostAsJsonAsync(path, new { outcome = "cancelled" });
        var afterBroken = await owner.ReadCaseAsync(caseId);
        var second = await Promise(owner, caseId, 1_000m);
        await factory.PayInvoiceAsync(invoice, 1_000m);
        using var kept = await owner.PostAsJsonAsync($"{Promises}/{second.Str("id")}/resolve", new { outcome = "kept", paid_amount = 1_000m, resolved_on = Day(0) });
        var afterKept = await owner.ReadCaseAsync(caseId);
        using var onClosedCase = await owner.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = 10m, promised_on = Day(1) });

        (await noOutcome.ReadJsonAsync()).AssertErrors("outcome");
        (await invalid.ReadJsonAsync()).AssertErrors("outcome", "paid_amount");
        (await wrongType.ReadJsonAsync()).AssertErrors("paid_amount", "resolved_on");
        Assert.Equal("credit_management_promise_paid_required", (await noPayment.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_promise_paid_below", (await below.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("credit_management_promise_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var closed = (await broken.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("broken", 100m, Day(0)), (closed.Str("status"), closed.Num("paid_amount"), closed.Str("resolved_on")));
        Assert.Equal("credit_management_promise_not_pending", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal(("open", Day(-33)), (afterBroken.Str("status"), afterBroken.Str("next_action_on")));
        Assert.Equal(HttpStatusCode.OK, kept.StatusCode);
        Assert.Equal("kept", (await kept.ReadJsonAsync()).GetProperty("data").Str("status"));
        Assert.Equal(("resolved", 0m), (afterKept.Str("status"), afterKept.Num("outstanding_amount")));
        Assert.Equal("credit_management_case_closed", (await onClosedCase.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task MarkBroken_ClosesThePendingPromisesWhoseDayHasPassed()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmPromiseBroken");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var late = await factory.AddContactAsync(world.Tenant, "Cliente In Ritardo", country: "IT");
        var ontime = await factory.AddContactAsync(world.Tenant, "Cliente In Orario", country: "IT");
        var closing = await factory.AddContactAsync(world.Tenant, "Cliente Da Chiudere", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, late, "INV-MB-A", Today.AddDays(-60), Today.AddDays(-40), 700m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, ontime, "INV-MB-B", Today.AddDays(-60), Today.AddDays(-40), 300m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, closing, "INV-MB-C", Today.AddDays(-60), Today.AddDays(-40), 200m);
        var lateCase = await owner.OpenCaseAsync(new { customer_id = late });
        var ontimeCase = await owner.OpenCaseAsync(new { customer_id = ontime });
        var closingCase = await owner.OpenCaseAsync(new { customer_id = closing });
        var overdue = await Promise(owner, lateCase.Str("id"), 700m, Day(0));
        _ = await Promise(owner, ontimeCase.Str("id"), 300m, Day(4));
        _ = await Promise(owner, closingCase.Str("id"), 200m, Day(4));
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var id = Guid.Parse(overdue.Str("id"));
            var row = await ctx.Set<CreditPromiseToPay>().IgnoreQueryFilters().FirstAsync(p => p.Id == id);
            row.PromisedOn = Today.AddDays(-3);
            _ = await ctx.SaveChangesAsync();
            return true;
        });

        using var denied = await reader.PostEmptyAsync($"{Promises}/mark-broken");
        using var marked = await owner.PostEmptyAsync($"{Promises}/mark-broken");
        using var nothingLeft = await owner.PostEmptyAsync($"{Promises}/mark-broken");
        using var closedOut = await owner.PostAsJsonAsync($"{Cases}/{closingCase.Str("id")}/close", new { outcome = "written_off" });
        using var broken = await owner.GetAtAsync($"{Promises}?status=broken");
        using var cancelled = await owner.GetAtAsync($"{Promises}?status=cancelled");
        var lateAfter = await owner.ReadCaseAsync(lateCase.Str("id"));

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(1, (await marked.ReadJsonAsync()).GetProperty("data").GetProperty("marked").GetInt32());
        Assert.Equal(0, (await nothingLeft.ReadJsonAsync()).GetProperty("data").GetProperty("marked").GetInt32());
        Assert.Equal(HttpStatusCode.OK, closedOut.StatusCode);
        var brokenPromise = Assert.Single((await broken.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((overdue.Str("id"), Day(0)), (brokenPromise.Str("id"), brokenPromise.Str("resolved_on")));
        var withdrawn = Assert.Single((await cancelled.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(closingCase.Str("id"), withdrawn.Str("case_id"));
        Assert.Equal("open", lateAfter.Str("status"));
    }

    private static async Task<JsonElement> Promise(HttpClient client, string caseId, decimal amount, string? on = null)
    {
        using var response = await client.PostAsJsonAsync(Promises, new { case_id = caseId, promised_amount = amount, promised_on = on ?? Day(5) });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
