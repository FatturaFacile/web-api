// <copyright file="CreditCollectionCasesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CreditCollectionTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The collection cases: opening, working along the dunning strategy, closing and refreshing them.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditCollectionCasesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Open_CollectsTheOverdueInvoices_AndStartsAtTheFirstStepOfTheStrategy()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseOpen");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var requester = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Moroso", country: "IT");
        var other = await factory.AddContactAsync(world.Tenant, "Cliente Puntuale", country: "IT");
        var collector = await factory.AddCollectorAsync(world.Tenant, "cc", CreditManagementTestSupport.SalesRole);
        var invoiceA = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CC-A", Today.AddDays(-70), Today.AddDays(-40), 1_000m);
        var invoiceB = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CC-B", Today.AddDays(-40), Today.AddDays(-10), 500m);
        var invoiceC = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CC-C", Today, Today.AddDays(20), 300m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, other, "INV-CC-D", Today, Today.AddDays(20), 100m);
        var dormant = await owner.CreateStrategyAsync("Dormant", isDefault: false, active: false);

        using var empty = await owner.PostAsJsonAsync(Cases, new { });
        using var invalid = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, invoice_ids = new[] { invoiceA.ToString(), invoiceA.ToString(), "x" }, priority = "urgent", notes = new string('n', 2001) });
        using var wrongType = await owner.PostAsJsonAsync(Cases, new { customer_id = "x", strategy_id = "y", collector_id = 5 });
        using var tooMany = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, invoice_ids = Enumerable.Range(0, 501).Select(_ => Guid.NewGuid().ToString()).ToArray() });
        using var unknownCustomer = await owner.PostAsJsonAsync(Cases, new { customer_id = Guid.NewGuid() });
        using var unknownStrategy = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, strategy_id = Guid.NewGuid() });
        using var inactiveStrategy = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, strategy_id = Guid.Parse(dormant.Str("id")) });
        using var unknownCollector = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, collector_id = Guid.NewGuid() });
        using var notOverdue = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, invoice_ids = new[] { invoiceC.ToString() } });
        using var nothing = await owner.PostAsJsonAsync(Cases, new { customer_id = other });
        using var denied = await reader.PostAsJsonAsync(Cases, new { customer_id = customer });

        var plain = await owner.OpenCaseAsync(new { customer_id = customer, invoice_ids = new[] { invoiceB.ToString() }, priority = "low", notes = "No plan" });
        using var taken = await owner.PostAsJsonAsync(Cases, new { customer_id = customer, invoice_ids = new[] { invoiceB.ToString() } });
        using var writtenOff = await owner.PostAsJsonAsync($"{Cases}/{plain.Str("id")}/close", new { outcome = "written_off" });
        var strategy = await owner.CreateStrategyAsync();
        var created = await requester.OpenCaseAsync(new { customer_id = customer, collector_id = collector, notes = "Chase them" });
        var shown = await owner.ReadCaseAsync(created.Str("id"));
        using var listed = await reader.GetAtAsync(Cases);
        using var open = await reader.GetAtAsync($"{Cases}?status=open");
        using var filtered = await reader.GetAtAsync($"{Cases}?customer_id={customer}&collector_id={collector}&priority=normal");
        using var low = await reader.GetAtAsync($"{Cases}?priority=low");
        using var badFilters = await reader.GetAtAsync($"{Cases}?status=done&customer_id=x&collector_id=y&priority=urgent");

        (await empty.ReadJsonAsync()).AssertErrors("customer_id");
        (await invalid.ReadJsonAsync()).AssertErrors("invoice_ids.1", "invoice_ids.2", "priority", "notes");
        (await wrongType.ReadJsonAsync()).AssertErrors("customer_id", "strategy_id", "collector_id");
        (await tooMany.ReadJsonAsync()).AssertErrors("invoice_ids");
        Assert.Equal("credit_management_customer_not_found", (await unknownCustomer.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_strategy_unknown", (await unknownStrategy.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_no_strategy", (await inactiveStrategy.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_collector_unknown", (await unknownCollector.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_invoice_not_overdue", (await notOverdue.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_no_overdue", (await nothing.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        Assert.Equal((CaseNumber(1), "low", 500m, "No plan"), (plain.Str("case_number"), plain.Str("priority"), plain.Num("outstanding_amount"), plain.Str("notes")));
        Assert.True(plain.IsNil("strategy_id"));
        Assert.True(plain.IsNil("next_action_on"));
        Assert.Equal("credit_management_case_invoice_in_case", (await taken.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, writtenOff.StatusCode);

        Assert.Equal((CaseNumber(2), "open", "normal", 1_500m, "EUR"), (created.Str("case_number"), created.Str("status"), created.Str("priority"), created.Num("outstanding_amount"), created.Str("currency")));
        Assert.Equal((collector.ToString(), strategy.Str("id"), "Cliente Moroso", Day(0), Day(-33)), (created.Str("collector_id"), created.Str("strategy_id"), created.Str("customer_name"), created.Str("opened_on"), created.Str("next_action_on")));
        Assert.Equal(0, created.GetProperty("current_step_order").GetInt32());
        Assert.Equal(["INV-CC-A", "INV-CC-B"], created.GetProperty("invoices").EnumerateArray().Select(i => i.Str("invoice_number")));
        Assert.Equal(3, created.GetProperty("strategy").GetProperty("steps").GetArrayLength());
        Assert.Equal((0, 0, 0), (created.GetProperty("actions").GetArrayLength(), created.GetProperty("promises").GetArrayLength(), created.GetProperty("disputes").GetArrayLength()));
        Assert.Equal(created.Str("id"), shown.Str("id"));
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await open.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("written_off", Assert.Single((await low.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Str("status"));
        (await badFilters.ReadJsonAsync()).AssertErrors("status", "customer_id", "collector_id", "priority");
    }

    [Fact]
    public async Task Case_IsWorkedAlongTheStrategy_StepByStep()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseWork");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente In Sollecito", country: "IT");
        var collector = await factory.AddCollectorAsync(world.Tenant, "cw", CreditManagementTestSupport.SalesRole);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CW-A", Today.AddDays(-70), Today.AddDays(-40), 1_000m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CW-B", Today.AddDays(-40), Today.AddDays(-10), 500m);
        _ = await owner.CreateStrategyAsync();
        var created = await owner.OpenCaseAsync(new { customer_id = customer });
        var path = $"{Cases}/{created.Str("id")}";

        using var changed = await owner.PutAsJsonAsync(path, new { priority = "high", notes = "Call first", collector_id = collector, next_action_on = Day(3) });
        using var invalid = await owner.PutAsJsonAsync(path, new { priority = "urgent", notes = new string('n', 2001), collector_id = "x", next_action_on = "soon" });
        using var unknownCollector = await owner.PutAsJsonAsync(path, new { collector_id = Guid.NewGuid() });
        using var cleared = await owner.PutAsJsonAsync(path, new { notes = (string?)null, collector_id = (Guid?)null, next_action_on = (string?)null });
        using var noField = await owner.PostAsJsonAsync($"{path}/assign", new { });
        using var assigned = await owner.PostAsJsonAsync($"{path}/assign", new { collector_id = collector });
        using var unassigned = await owner.PostAsJsonAsync($"{path}/assign", new { collector_id = (Guid?)null });
        using var unknownAssignee = await owner.PostAsJsonAsync($"{path}/assign", new { collector_id = Guid.NewGuid() });
        using var noType = await owner.PostAsJsonAsync($"{path}/actions", new { });
        using var stepByHand = await owner.PostAsJsonAsync($"{path}/actions", new { action_type = "dunning_step" });
        using var badAction = await owner.PostAsJsonAsync($"{path}/actions", new { action_type = "call", channel = new string('c', 31), outcome = new string('o', 2001), performed_on = "yesterday" });
        using var call = await owner.PostAsJsonAsync($"{path}/actions", new { action_type = "call", channel = "phone", performed_on = Day(-1), outcome = "No answer" });
        using var note = await owner.PostAsJsonAsync($"{path}/actions", new { action_type = "note" });
        using var longOutcome = await owner.PostAsJsonAsync($"{path}/advance", new { outcome = new string('o', 2001) });
        using var first = await owner.PostAsJsonAsync($"{path}/advance", new { outcome = "Email sent" });
        using var second = await owner.PostEmptyAsync($"{path}/advance");
        using var third = await owner.PostEmptyAsync($"{path}/advance");
        using var deniedAdvance = await reader.PostEmptyAsync($"{path}/advance");
        var worked = await owner.ReadCaseAsync(created.Str("id"));

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var data = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("high", "Call first", collector.ToString(), Day(3)), (data.Str("priority"), data.Str("notes"), data.Str("collector_id"), data.Str("next_action_on")));
        (await invalid.ReadJsonAsync()).AssertErrors("priority", "notes", "collector_id", "next_action_on");
        Assert.Equal("credit_management_collector_unknown", (await unknownCollector.ReadJsonAsync()).RuleCode());
        var emptied = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.True(emptied.IsNil("notes") && emptied.IsNil("collector_id") && emptied.IsNil("next_action_on"));
        (await noField.ReadJsonAsync()).AssertErrors("collector_id");
        Assert.Equal(collector.ToString(), (await assigned.ReadJsonAsync()).GetProperty("data").Str("collector_id"));
        Assert.True((await unassigned.ReadJsonAsync()).GetProperty("data").IsNil("collector_id"));
        Assert.Equal("credit_management_collector_unknown", (await unknownAssignee.ReadJsonAsync()).RuleCode());
        (await noType.ReadJsonAsync()).AssertErrors("action_type");
        (await stepByHand.ReadJsonAsync()).AssertErrors("action_type");
        (await badAction.ReadJsonAsync()).AssertErrors("channel", "outcome", "performed_on");
        Assert.Equal(HttpStatusCode.Created, call.StatusCode);
        var action = (await call.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("call", "phone", Day(-1), 0m, "No answer"), (action.Str("action_type"), action.Str("channel"), action.Str("performed_on"), action.Num("fee_amount"), action.Str("outcome")));
        Assert.Equal(Day(0), (await note.ReadJsonAsync()).GetProperty("data").Str("performed_on"));
        (await longOutcome.ReadJsonAsync()).AssertErrors("outcome");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var step1 = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("in_dunning", 1, Day(-10)), (step1.Str("status"), step1.GetProperty("current_step_order").GetInt32(), step1.Str("next_action_on")));
        var step2 = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("in_dunning", 2, Day(50)), (step2.Str("status"), step2.GetProperty("current_step_order").GetInt32(), step2.Str("next_action_on")));
        Assert.Equal("credit_management_case_step_not_due", (await third.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, deniedAdvance.StatusCode);
        var steps = worked.GetProperty("actions").EnumerateArray().Where(a => string.Equals(a.Str("action_type"), "dunning_step", StringComparison.Ordinal)).ToList();
        Assert.Equal(["email", "phone"], steps.Select(a => a.Str("channel")));
        Assert.Equal([0m, 10m], steps.Select(a => a.Num("fee_amount")));
        Assert.Equal("Email sent", steps[0].Str("outcome"));
        Assert.Equal(4, worked.GetProperty("actions").GetArrayLength());
    }

    [Fact]
    public async Task Advance_StopsWhereTheStrategyRunsOut_AndEscalatesWhenAStepSays()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseEscalate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Da Escalare", country: "IT");
        var plainCustomer = await factory.AddContactAsync(world.Tenant, "Cliente Senza Piano", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CE-A", Today.AddDays(-30), Today.AddDays(-5), 300m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, plainCustomer, "INV-CE-B", Today.AddDays(-30), Today.AddDays(-5), 200m);
        // The first strategy of a company becomes its default, so the case without a plan is opened before any exists
        var withoutPlan = await owner.OpenCaseAsync(new { customer_id = plainCustomer });
        using var made = await owner.PostAsJsonAsync(Strategies, new { name = "Escalating", is_default = false, steps = new[] { new { name = "Lawyer", days_after_due = 0, channel = "legal", escalates = true } } });
        var strategyId = (await made.ReadJsonAsync()).GetProperty("data").Str("id");
        var escalating = await owner.OpenCaseAsync(new { customer_id = customer, strategy_id = Guid.Parse(strategyId) });

        using var escalated = await owner.PostEmptyAsync($"{Cases}/{escalating.Str("id")}/advance");
        using var noMore = await owner.PostEmptyAsync($"{Cases}/{escalating.Str("id")}/advance");
        using var noStrategy = await owner.PostEmptyAsync($"{Cases}/{withoutPlan.Str("id")}/advance");

        Assert.Equal(Day(-5), escalating.Str("next_action_on"));
        var data = (await escalated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("escalated", 1), (data.Str("status"), data.GetProperty("current_step_order").GetInt32()));
        Assert.True(data.IsNil("next_action_on"));
        Assert.Equal("credit_management_case_no_more_steps", (await noMore.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_case_no_strategy", (await noStrategy.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Close_IsResolvedWhenNothingIsOutstanding_AndWrittenOffByAnApprover()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var requester = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);
        var debtor = await factory.AddContactAsync(world.Tenant, "Cliente Insolvente", country: "IT");
        var payer = await factory.AddContactAsync(world.Tenant, "Cliente Che Paga", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, debtor, "INV-CL-A", Today.AddDays(-50), Today.AddDays(-20), 800m);
        var paid = await factory.AddCustomerInvoiceAsync(world.Tenant, payer, "INV-CL-B", Today.AddDays(-50), Today.AddDays(-20), 400m);
        _ = await owner.CreateStrategyAsync();
        var insolvent = await owner.OpenCaseAsync(new { customer_id = debtor, notes = "Check" });
        var settled = await owner.OpenCaseAsync(new { customer_id = payer });
        var insolventPath = $"{Cases}/{insolvent.Str("id")}";
        var settledPath = $"{Cases}/{settled.Str("id")}";

        using var noOutcome = await owner.PostAsJsonAsync($"{insolventPath}/close", new { });
        using var badOutcome = await owner.PostAsJsonAsync($"{insolventPath}/close", new { outcome = "paid", note = new string('n', 2001) });
        using var stillOwed = await owner.PostAsJsonAsync($"{insolventPath}/close", new { outcome = "resolved" });
        using var notApprover = await requester.PostAsJsonAsync($"{insolventPath}/close", new { outcome = "written_off" });
        using var writtenOff = await owner.PostAsJsonAsync($"{insolventPath}/close", new { outcome = "written_off", note = "Bankrupt" });
        await factory.PayInvoiceAsync(paid, 400m);
        using var resolved = await requester.PostAsJsonAsync($"{settledPath}/close", new { outcome = "resolved" });
        using var again = await owner.PostAsJsonAsync($"{insolventPath}/close", new { outcome = "written_off" });
        using var update = await owner.PutAsJsonAsync(insolventPath, new { priority = "high" });
        using var assign = await owner.PostAsJsonAsync($"{insolventPath}/assign", new { collector_id = (Guid?)null });
        using var action = await owner.PostAsJsonAsync($"{insolventPath}/actions", new { action_type = "note" });
        using var advance = await owner.PostEmptyAsync($"{insolventPath}/advance");
        using var refresh = await owner.PostEmptyAsync($"{insolventPath}/refresh");

        (await noOutcome.ReadJsonAsync()).AssertErrors("outcome");
        (await badOutcome.ReadJsonAsync()).AssertErrors("outcome", "note");
        Assert.Equal("credit_management_case_still_outstanding", (await stillOwed.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Forbidden, notApprover.StatusCode);
        Assert.Equal(HttpStatusCode.OK, writtenOff.StatusCode);
        var closed = (await writtenOff.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("written_off", Day(0), "Check\nBankrupt"), (closed.Str("status"), closed.Str("closed_on"), closed.Str("notes")));
        Assert.True(closed.IsNil("next_action_on"));
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        var done = (await resolved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("resolved", 0m, Day(0)), (done.Str("status"), done.Num("outstanding_amount"), done.Str("closed_on")));
        Assert.All(done.GetProperty("invoices").EnumerateArray(), i => Assert.Equal(0m, i.Num("outstanding_amount")));
        foreach (var refused in new[] { again, update, assign, action, advance })
        {
            Assert.Equal("credit_management_case_closed", (await refused.ReadJsonAsync()).RuleCode());
        }

        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Equal("written_off", (await refresh.ReadJsonAsync()).GetProperty("data").Str("status"));
    }

    [Fact]
    public async Task Refresh_ReadsWhatIsStillOwed_AndResolvesAPaidCase()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseRefresh");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Che Rientra", country: "IT");
        var invoiceA = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CR-A", Today.AddDays(-60), Today.AddDays(-30), 1_000m);
        var invoiceB = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CR-B", Today.AddDays(-60), Today.AddDays(-20), 500m);
        var created = await owner.OpenCaseAsync(new { customer_id = customer });
        var path = $"{Cases}/{created.Str("id")}";

        await factory.PayInvoiceAsync(invoiceA, 400m);
        using var partial = await owner.PostEmptyAsync($"{path}/refresh");
        await factory.PayInvoiceAsync(invoiceA, 1_000m);
        await factory.PayInvoiceAsync(invoiceB, 500m);
        using var settled = await owner.PostEmptyAsync($"{path}/refresh");

        var half = (await partial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1_100m, "open"), (half.Num("outstanding_amount"), half.Str("status")));
        var done = (await settled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0m, "resolved", Day(0)), (done.Num("outstanding_amount"), done.Str("status"), done.Str("closed_on")));
    }

    [Fact]
    public async Task Strategy_AnOpenCaseWorksWith_CannotBeReplacedOrDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseStrategy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Con Piano", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CS-A", Today.AddDays(-60), Today.AddDays(-30), 900m);
        var strategy = await owner.CreateStrategyAsync();
        var path = $"{Strategies}/{strategy.Str("id")}";
        var steps = new[] { new { name = "Only", days_after_due = 1, channel = "email" } };
        var created = await owner.OpenCaseAsync(new { customer_id = customer });
        var casePath = $"{Cases}/{created.Str("id")}";

        using var replacedBeforeStart = await owner.PutAsJsonAsync(path, new { steps });
        using var deleteWhileOpen = await owner.DeleteAsync(path);
        using var advanced = await owner.PostEmptyAsync($"{casePath}/advance");
        using var replacedAfterStart = await owner.PutAsJsonAsync(path, new { steps });
        using var renamed = await owner.PutAsJsonAsync(path, new { name = "Renamed" });
        using var closed = await owner.PostAsJsonAsync($"{casePath}/close", new { outcome = "written_off" });
        using var deleted = await owner.DeleteAsync(path);

        Assert.Equal(HttpStatusCode.OK, replacedBeforeStart.StatusCode);
        Assert.Equal("credit_management_strategy_in_use", (await deleteWhileOpen.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.OK, advanced.StatusCode);
        var inUse = await replacedAfterStart.ReadJsonAsync();
        Assert.Equal("credit_management_strategy_in_use", inUse.RuleCode());
        Assert.True(inUse.HasError("steps"));
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task Case_IsAnswered404_WhenItDoesNotExist_AndWritesNeedWriteAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmCaseMissing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var path = $"{Cases}/{Guid.NewGuid()}";

        var responses = new[]
        {
            await owner.GetAtAsync(path),
            await owner.PutAsJsonAsync(path, new { priority = "high" }),
            await owner.PostAsJsonAsync($"{path}/assign", new { collector_id = (Guid?)null }),
            await owner.PostAsJsonAsync($"{path}/actions", new { action_type = "note" }),
            await owner.PostEmptyAsync($"{path}/advance"),
            await owner.PostAsJsonAsync($"{path}/close", new { outcome = "resolved" }),
            await owner.PostEmptyAsync($"{path}/refresh"),
        };
        using var deniedUpdate = await reader.PutAsJsonAsync(path, new { priority = "high" });
        using var deniedClose = await reader.PostAsJsonAsync($"{path}/close", new { outcome = "resolved" });
        using var deniedRefresh = await reader.PostEmptyAsync($"{path}/refresh");

        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("credit_management_case_not_found", (await response.ReadJsonAsync()).RuleCode());
            response.Dispose();
        }

        Assert.All([deniedUpdate, deniedClose, deniedRefresh], r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
    }
}
