// <copyright file="CreditDisputesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CreditCollectionTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The disputes of customers, their review and decision, and the collection figures of the credit dashboard and the worklist.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditDisputesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Dispute_IsRaisedOnAnOpenInvoice_AndJoinsTheCaseThatHoldsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDisputeCreate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Che Contesta", country: "IT");
        var other = await factory.AddContactAsync(world.Tenant, "Cliente Estraneo", country: "IT");
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-DC-A", Today.AddDays(-60), Today.AddDays(-40), 1_000m);
        _ = await owner.CreateStrategyAsync();
        var held = await owner.OpenCaseAsync(new { customer_id = customer });
        var caseId = held.Str("id");

        using var empty = await owner.PostAsJsonAsync(Disputes, new { });
        using var invalid = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, disputed_amount = 0m, reason_code = "rude", description = new string('d', 2001) });
        using var wrongType = await owner.PostAsJsonAsync(Disputes, new { customer_id = "x", invoice_id = "y", case_id = "z", disputed_amount = "lots" });
        using var unknownCustomer = await owner.PostAsJsonAsync(Disputes, new { customer_id = Guid.NewGuid(), disputed_amount = 10m, reason_code = "other" });
        using var unknownCase = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, case_id = Guid.NewGuid(), disputed_amount = 10m, reason_code = "other" });
        using var notOpen = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, invoice_id = Guid.NewGuid(), disputed_amount = 10m, reason_code = "other" });
        using var tooMuch = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, invoice_id = invoice, disputed_amount = 1_500m, reason_code = "pricing" });
        using var mismatch = await owner.PostAsJsonAsync(Disputes, new { customer_id = other, case_id = Guid.Parse(caseId), disputed_amount = 10m, reason_code = "other" });
        using var denied = await reader.PostAsJsonAsync(Disputes, new { customer_id = customer, disputed_amount = 10m, reason_code = "other" });
        using var raised = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, invoice_id = invoice, disputed_amount = 300m, reason_code = "quality", description = "Broken goods" });
        var disputed = await owner.ReadCaseAsync(caseId);
        using var advance = await owner.PostEmptyAsync($"{Cases}/{caseId}/advance");
        using var resolveCase = await owner.PostAsJsonAsync($"{Cases}/{caseId}/close", new { outcome = "resolved" });
        using var writeOff = await owner.PostAsJsonAsync($"{Cases}/{caseId}/close", new { outcome = "written_off" });
        var dispute = (await raised.ReadJsonAsync()).GetProperty("data");
        var path = $"{Disputes}/{dispute.Str("id")}";
        using var shown = await reader.GetAtAsync(path);
        using var missing = await reader.GetAtAsync($"{Disputes}/{Guid.NewGuid()}");
        using var listed = await reader.GetAtAsync(Disputes);
        using var filtered = await reader.GetAtAsync($"{Disputes}?status=open&customer_id={customer}&case_id={caseId}");
        using var rejected = await reader.GetAtAsync($"{Disputes}?status=rejected");
        using var badFilters = await reader.GetAtAsync($"{Disputes}?status=done&customer_id=x&case_id=y");

        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "disputed_amount", "reason_code");
        (await invalid.ReadJsonAsync()).AssertErrors("disputed_amount", "reason_code", "description");
        (await wrongType.ReadJsonAsync()).AssertErrors("customer_id", "invoice_id", "case_id", "disputed_amount");
        Assert.Equal("credit_management_customer_not_found", (await unknownCustomer.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_unknown", (await unknownCase.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_invoice_not_open", (await notOpen.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_amount_exceeds", (await tooMuch.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_case_mismatch", (await mismatch.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Created, raised.StatusCode);
        Assert.Equal(("open", 300m, "quality", Day(0), caseId, "Cliente Che Contesta"), (dispute.Str("status"), dispute.Num("disputed_amount"), dispute.Str("reason_code"), dispute.Str("opened_on"), dispute.Str("case_id"), dispute.Str("customer_name")));
        Assert.Equal(invoice.ToString(), dispute.Str("invoice_id"));
        Assert.True(dispute.IsNil("credited_amount") && dispute.IsNil("resolved_on") && dispute.IsNil("resolution_note"));
        Assert.Equal("disputed", disputed.Str("status"));
        Assert.Equal(1, disputed.GetProperty("disputes").GetArrayLength());
        Assert.Equal("credit_management_case_disputed", (await advance.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_open_disputes", (await resolveCase.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_open_disputes", (await writeOff.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(dispute.Str("id"), (await shown.ReadJsonAsync()).GetProperty("data").Str("id"));
        Assert.Equal("credit_management_dispute_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await rejected.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await badFilters.ReadJsonAsync()).AssertErrors("status", "customer_id", "case_id");
    }

    [Fact]
    public async Task Dispute_IsReviewedAndDecided_AndTheCaseLeavesTheDisputedStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDisputeDecide");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente In Disputa", country: "IT");
        var free = await factory.AddContactAsync(world.Tenant, "Cliente Senza Caso", country: "IT");
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-DD-A", Today.AddDays(-60), Today.AddDays(-40), 1_000m);
        var held = await owner.OpenCaseAsync(new { customer_id = customer });
        var caseId = held.Str("id");
        var first = await Dispute(owner, new { customer_id = customer, invoice_id = invoice, disputed_amount = 300m, reason_code = "pricing" });
        var second = await Dispute(owner, new { customer_id = customer, case_id = Guid.Parse(caseId), disputed_amount = 50m, reason_code = "other" });
        var loose = await Dispute(owner, new { customer_id = free, disputed_amount = 20m, reason_code = "duplicate" });
        var firstPath = $"{Disputes}/{first.Str("id")}";
        var secondPath = $"{Disputes}/{second.Str("id")}";
        var loosePath = $"{Disputes}/{loose.Str("id")}";

        using var reviewed = await owner.PostEmptyAsync($"{firstPath}/review");
        using var reviewedAgain = await owner.PostEmptyAsync($"{firstPath}/review");
        using var deniedReview = await reader.PostEmptyAsync($"{secondPath}/review");
        using var missingReview = await owner.PostEmptyAsync($"{Disputes}/{Guid.NewGuid()}/review");
        using var noOutcome = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { });
        using var invalid = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "maybe", credited_amount = -1m, resolution_note = new string('n', 2001) });
        using var noCredit = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "upheld" });
        using var zeroCredit = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "upheld", credited_amount = 0m });
        using var tooMuch = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "upheld", credited_amount = 400m });
        using var deniedResolve = await reader.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "rejected" });
        using var missingResolve = await owner.PostAsJsonAsync($"{Disputes}/{Guid.NewGuid()}/resolve", new { outcome = "rejected" });
        using var upheld = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "upheld", credited_amount = 300m, resolution_note = "Agreed" });
        var stillDisputed = await owner.ReadCaseAsync(caseId);
        using var decidedAgain = await owner.PostAsJsonAsync($"{firstPath}/resolve", new { outcome = "rejected" });
        using var reviewDecided = await owner.PostEmptyAsync($"{firstPath}/review");
        using var rejected = await owner.PostAsJsonAsync($"{secondPath}/resolve", new { outcome = "rejected", resolution_note = "Not valid", credited_amount = 25m });
        var settled = await owner.ReadCaseAsync(caseId);
        using var looseDecided = await owner.PostAsJsonAsync($"{loosePath}/resolve", new { outcome = "rejected" });
        using var closed = await owner.PostAsJsonAsync($"{Cases}/{caseId}/close", new { outcome = "written_off" });
        using var onClosedCase = await owner.PostAsJsonAsync(Disputes, new { customer_id = customer, case_id = Guid.Parse(caseId), disputed_amount = 10m, reason_code = "other" });

        Assert.Equal(HttpStatusCode.OK, reviewed.StatusCode);
        Assert.Equal("under_review", (await reviewed.ReadJsonAsync()).GetProperty("data").Str("status"));
        Assert.Equal("credit_management_dispute_not_open", (await reviewedAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, deniedReview.StatusCode);
        Assert.Equal("credit_management_dispute_not_found", (await missingReview.ReadJsonAsync()).RuleCode());
        (await noOutcome.ReadJsonAsync()).AssertErrors("outcome");
        (await invalid.ReadJsonAsync()).AssertErrors("outcome", "credited_amount", "resolution_note");
        Assert.Equal("credit_management_dispute_credit_required", (await noCredit.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_credit_required", (await zeroCredit.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_credit_exceeds", (await tooMuch.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, deniedResolve.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingResolve.StatusCode);
        var decided = (await upheld.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("upheld", 300m, "Agreed", Day(0)), (decided.Str("status"), decided.Num("credited_amount"), decided.Str("resolution_note"), decided.Str("resolved_on")));
        Assert.Equal("disputed", stillDisputed.Str("status"));
        Assert.Equal("credit_management_dispute_not_open", (await decidedAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_dispute_not_open", (await reviewDecided.ReadJsonAsync()).RuleCode());
        var refused = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", refused.Str("status"));
        Assert.True(refused.IsNil("credited_amount"));
        Assert.Equal("open", settled.Str("status"));
        Assert.Equal(HttpStatusCode.OK, looseDecided.StatusCode);
        Assert.True((await looseDecided.ReadJsonAsync()).GetProperty("data").IsNil("case_id"));
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal("credit_management_dispute_case_mismatch", (await onClosedCase.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Dashboard_AndWorklist_ReadTheCasesPromisesAndDisputes()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCollectionBoard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var first = await factory.AddContactAsync(world.Tenant, "Cliente Uno", country: "IT");
        var second = await factory.AddContactAsync(world.Tenant, "Cliente Due", country: "IT");
        var collector = await factory.AddCollectorAsync(world.Tenant, "cb", CreditManagementTestSupport.SalesRole);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, first, "INV-CB-A", Today.AddDays(-60), Today.AddDays(-40), 1_000m);
        var secondInvoice = await factory.AddCustomerInvoiceAsync(world.Tenant, second, "INV-CB-B", Today.AddDays(-30), Today.AddDays(-5), 200m);
        _ = await owner.CreateStrategyAsync();
        var urgent = await owner.OpenCaseAsync(new { customer_id = first, priority = "high", collector_id = collector });
        var calm = await owner.OpenCaseAsync(new { customer_id = second });
        using var promise = await owner.PostAsJsonAsync(Promises, new { case_id = calm.Str("id"), promised_amount = 100m, promised_on = Day(3) });
        using var beforeDispute = await owner.GetAtAsync($"{Root}/worklist");
        _ = await Dispute(owner, new { customer_id = second, invoice_id = secondInvoice, disputed_amount = 50m, reason_code = "quality" });

        using var worklist = await reader.GetAtAsync($"{Root}/worklist");
        using var dueOnly = await reader.GetAtAsync($"{Root}/worklist?due_only=true");
        using var ofCollector = await reader.GetAtAsync($"{Root}/worklist?collector_id={collector}");
        using var mine = await owner.GetAtAsync($"{Root}/worklist?mine=true");
        using var badCollector = await reader.GetAtAsync($"{Root}/worklist?collector_id=x");
        using var dashboard = await reader.GetAtAsync($"{Root}/dashboard");

        Assert.Equal(HttpStatusCode.Created, promise.StatusCode);
        var before = (await beforeDispute.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal("promised", before[1].Str("status"));
        var rows = (await worklist.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([urgent.Str("id"), calm.Str("id")], rows.Select(r => r.Str("id")));
        Assert.Equal(("Cliente Uno", "open", "high", 40, true), (rows[0].Str("customer_name"), rows[0].Str("status"), rows[0].Str("priority"), rows[0].GetProperty("days_overdue").GetInt32(), rows[0].GetProperty("is_action_due").GetBoolean()));
        Assert.Equal((collector.ToString(), Day(-33), 1_000m, "EUR"), (rows[0].Str("collector_id"), rows[0].Str("next_action_on"), rows[0].Num("outstanding_amount"), rows[0].Str("currency")));
        Assert.True(rows[0].IsNil("pending_promise"));
        Assert.Equal(("Cliente Due", "disputed", 5, false, Day(4)), (rows[1].Str("customer_name"), rows[1].Str("status"), rows[1].GetProperty("days_overdue").GetInt32(), rows[1].GetProperty("is_action_due").GetBoolean(), rows[1].Str("next_action_on")));
        var pending = rows[1].GetProperty("pending_promise");
        Assert.Equal((100m, Day(3)), (pending.Num("promised_amount"), pending.Str("promised_on")));
        Assert.Equal(urgent.Str("id"), Assert.Single((await dueOnly.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Str("id"));
        Assert.Equal(urgent.Str("id"), Assert.Single((await ofCollector.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Str("id"));
        Assert.Equal(0, (await mine.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        (await badCollector.ReadJsonAsync()).AssertErrors("collector_id");
        var data = (await dashboard.ReadJsonAsync()).GetProperty("data");
        var cases = data.GetProperty("cases");
        Assert.Equal((2, 1_200m, 1, 1), (cases.GetProperty("open_count").GetInt32(), cases.Num("outstanding_amount"), cases.GetProperty("by_status").GetProperty("open").GetInt32(), cases.GetProperty("by_status").GetProperty("disputed").GetInt32()));
        var promises = data.GetProperty("promises");
        Assert.Equal((1, 100m, 0), (promises.GetProperty("pending_count").GetInt32(), promises.Num("pending_amount"), promises.GetProperty("past_due_count").GetInt32()));
        var disputes = data.GetProperty("disputes");
        Assert.Equal((1, 50m), (disputes.GetProperty("open_count").GetInt32(), disputes.Num("open_amount")));
    }

    private static async Task<JsonElement> Dispute(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Disputes, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
