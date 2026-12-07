// <copyright file="AccountsPayablePaymentRunsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PaymentRunsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayablePaymentRunsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preview_ReturnsThePlanWithoutSavingIt()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunPreview");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Runs + "/preview", Criteria());
        var plan = (await response.ReadJsonAsync()).GetProperty("data");
        using var list = await http.GetAtAsync(Runs);
        var runs = (await list.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, plan.GetProperty("items").GetArrayLength());
        Assert.Equal(0, plan.GetProperty("excluded").GetArrayLength());
        var transfer = Assert.Single(plan.GetProperty("transfers").EnumerateArray());
        Assert.Equal(("CH9300762011623852957", "EUR", 2), (transfer.GetProperty("creditor_iban").GetString(), transfer.GetProperty("currency").GetString(), transfer.GetProperty("items_count").GetInt32()));
        Assert.Equal(("366.00", 2, 1), (plan.GetProperty("totals").GetProperty("net_total").GetString(), plan.GetProperty("totals").GetProperty("items_count").GetInt32(), plan.GetProperty("totals").GetProperty("transfers_count").GetInt32()));
        Assert.Equal(0, runs.GetArrayLength());
    }

    [Fact]
    public async Task Preview_AndCreate_RejectAnInvalidBody()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var yesterday = DateTime.UtcNow.AddDays(-3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        foreach (var path in new[] { Runs + "/preview", Runs })
        {
            using var empty = await http.PostAsJsonAsync(path, new { });
            var emptyBody = await empty.ReadJsonAsync();
            using var invalid = await http.PostAsJsonAsync(path, new { currency = "EU", cutoff_date = "soon", execution_date = yesterday, notes = new string('x', 2001), supplier_ids = new[] { Guid.NewGuid().ToString(), "x" }, item_ids = new[] { "y" }, set_off_ids = new[] { "z" } });
            var invalidBody = await invalid.ReadJsonAsync();
            using var wrongTypes = await http.PostAsJsonAsync(path, new { currency = 3, cutoff_date = 5, execution_date = 6, bank_account_id = "nope", include_skonto = "maybe", net_credit_notes = "perhaps", supplier_ids = "a", item_ids = 1, set_off_ids = true, notes = 7 });
            using var tooMany = await http.PostAsJsonAsync(path, new { currency = "EUR", cutoff_date = "2030-01-01", execution_date = ExecutionDate(), item_ids = Enumerable.Range(0, 2001).Select(_ => Guid.NewGuid().ToString()).ToArray() });

            Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
            foreach (var field in new[] { "currency", "cutoff_date", "execution_date" })
            {
                Assert.True(emptyBody.HasError(field), field);
            }

            Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
            foreach (var field in new[] { "currency", "cutoff_date", "execution_date", "notes", "supplier_ids.0", "supplier_ids.1", "item_ids.0", "set_off_ids.0" })
            {
                Assert.True(invalidBody.HasError(field), field);
            }

            Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        }
    }

    [Fact]
    public async Task Create_SavesTheDraftAndReservesTheInvoices()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = Guid.NewGuid();

        using var response = await http.CreateRunAsync(new { currency = "eur", cutoff_date = "2030-01-01", execution_date = ExecutionDate(), bank_account_id = bank, include_skonto = false, net_credit_notes = false, supplier_ids = new[] { world.Supplier }, notes = "October run" });
        var run = (await response.ReadJsonAsync()).GetProperty("data");
        var shown = await http.ReadRunAsync(run.Id());
        using var again = await http.CreateRunAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.StartsWith("DP-", run.GetProperty("run_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("draft", "EUR", bank.ToString(), false, false, "October run"), (run.GetProperty("status").GetString(), run.GetProperty("currency").GetString(), run.GetProperty("bank_account_id").GetString(), run.GetProperty("include_skonto").GetBoolean(), run.GetProperty("net_credit_notes").GetBoolean(), run.GetProperty("notes").GetString()));
        Assert.Equal(("366.00", "366.00", 2, 1), (run.GetProperty("totals").GetProperty("debit_total").GetString(), run.GetProperty("totals").GetProperty("net_total").GetString(), run.GetProperty("totals").GetProperty("items_count").GetInt32(), run.GetProperty("totals").GetProperty("transfers_count").GetInt32()));
        Assert.Equal(2, run.GetProperty("items").GetArrayLength());
        Assert.All(run.GetProperty("items").EnumerateArray(), row => Assert.Equal(("invoice", "in_proposal"), (row.GetProperty("kind").GetString(), row.GetProperty("item_status").GetString())));
        Assert.Equal("pending", Assert.Single(run.GetProperty("transfers").EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(0, run.GetProperty("offsets").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, run.GetProperty("workflow").GetProperty("submitted_by").ValueKind);
        Assert.Equal(run.Id(), shown.Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task Create_WithTickedInvoices_ReservesOnlyThose()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunTicked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await PayablesTestSupport.ReadDataAsync(http, "/api/v1/accounts-payable/open-items")).EnumerateArray().First().Id();

        using var response = await http.CreateRunAsync(Criteria([first]));
        var run = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(first, Assert.Single(run.GetProperty("items").EnumerateArray()).GetProperty("open_item_id").GetString());
    }

    [Fact]
    public async Task Create_WithoutAMatchingInvoice_IsRejected()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunNone");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Runs, new { currency = "EUR", cutoff_date = "2020-01-01", execution_date = ExecutionDate() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheRunsWithoutTheirRowsAndFiltersThem()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.CreateRunIdAsync();
        var other = Guid.NewGuid();

        var all = await PayablesTestSupport.ReadDataAsync(http, Runs);
        var drafts = await PayablesTestSupport.ReadDataAsync(http, Runs + "?status=draft");
        var pending = await PayablesTestSupport.ReadDataAsync(http, Runs + "?status=pending_cfo_approval");
        var ofSupplier = await PayablesTestSupport.ReadDataAsync(http, $"{Runs}?supplier_id={world.Supplier}");
        var ofOther = await PayablesTestSupport.ReadDataAsync(http, $"{Runs}?supplier_id={other}");
        var paged = await PayablesTestSupport.ReadDataAsync(http, Runs + "?per_page=1&page=2");

        var row = Assert.Single(all.EnumerateArray());
        Assert.Equal(first, row.Id());
        Assert.False(row.TryGetProperty("items", out _));
        Assert.False(row.TryGetProperty("transfers", out _));
        Assert.Equal("draft", row.GetProperty("status").GetString());
        Assert.Equal(1, drafts.GetArrayLength());
        Assert.Equal(0, pending.GetArrayLength());
        Assert.Equal(1, ofSupplier.GetArrayLength());
        Assert.Equal(0, ofOther.GetArrayLength());
        Assert.Equal(0, paged.GetArrayLength());
    }

    [Fact]
    public async Task Index_RejectsInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunListBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Runs + "?status=nope&supplier_id=abc&per_page=101");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "status", "supplier_id", "per_page" })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task Show_ReturnsTheRunOrAnswers404()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRunIdAsync();

        var run = await http.ReadRunAsync(id);
        using var missing = await http.GetAtAsync($"{Runs}/{Guid.NewGuid()}");

        Assert.Equal(2, run.GetProperty("items").GetArrayLength());
        Assert.True(run.GetProperty("items")[0].TryGetProperty("document_number", out _));
        Assert.Equal(1, run.GetProperty("transfers").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Execute_BooksThePaymentsOfTheRunInTheLedger()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunLedger");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var cfo = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateRunIdAsync((await factory.PostingAccountsAsync(world.Tenant))["bank"]);
        _ = await owner.RunActionAsync(id, "submit");
        _ = await cfo.RunActionAsync(id, "approve");

        using var execute = await owner.RunActionAsync(id, "execute");
        var journals = await owner.ReadDataAsync(LedgerTestSupport.JournalsRoot);

        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        var entry = Assert.Single(journals.EnumerateArray(), j => string.Equals(j.GetProperty("source_document_type").GetString(), "supplier_payment", StringComparison.Ordinal));
        Assert.Equal(id, entry.GetProperty("source_document_id").GetString());
    }

    [Fact]
    public async Task Execute_WithoutTheBankAccountOfTheRun_IsRefusedAndTheRunStaysAuthorized()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunNoBank");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var cfo = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateRunIdAsync();
        _ = await owner.RunActionAsync(id, "submit");
        _ = await cfo.RunActionAsync(id, "approve");

        using var execute = await owner.RunActionAsync(id, "execute");
        var shown = await owner.ReadDataAsync($"{Runs}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, execute.StatusCode);
        Assert.True((await execute.ReadJsonAsync()).HasError("bank_account_id"));
        Assert.Equal("authorized", shown.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Run_GoesThroughSubmitRecallApproveAndExecute()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunFlow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var cfo = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateRunIdAsync((await factory.PostingAccountsAsync(world.Tenant))["bank"]);

        using var early = await owner.RunActionAsync(id, "execute");
        using var notPending = await owner.RunActionAsync(id, "recall");
        using var submit = await owner.RunActionAsync(id, "submit");
        using var recall = await owner.RunActionAsync(id, "recall");
        using var again = await owner.RunActionAsync(id, "submit");
        using var self = await owner.RunActionAsync(id, "approve");
        using var approve = await cfo.RunActionAsync(id, "approve");
        using var execute = await owner.RunActionAsync(id, "execute");
        using var cancelAfter = await owner.RunActionAsync(id, "cancel");
        var approved = (await approve.ReadJsonAsync()).GetProperty("data");
        var executed = (await execute.ReadJsonAsync()).GetProperty("data");
        var recalled = (await recall.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notPending.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(("draft", JsonValueKind.Null), (recalled.GetProperty("status").GetString(), recalled.GetProperty("workflow").GetProperty("submitted_at").ValueKind));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("authorized", approved.GetProperty("status").GetString());
        Assert.NotNull(approved.GetProperty("workflow").GetProperty("approved_by").GetString());
        Assert.All(approved.GetProperty("items").EnumerateArray(), row => Assert.Equal("authorized", row.GetProperty("item_status").GetString()));
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        Assert.Equal("executed", executed.GetProperty("status").GetString());
        Assert.NotNull(executed.GetProperty("workflow").GetProperty("executed_at").GetString());
        Assert.All(executed.GetProperty("items").EnumerateArray(), row => Assert.Equal("paid", row.GetProperty("item_status").GetString()));
        Assert.Equal("paid", Assert.Single(executed.GetProperty("transfers").EnumerateArray()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, cancelAfter.StatusCode);
    }

    [Fact]
    public async Task Reject_NeedsAReasonAndFreesTheInvoices()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var cfo = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateRunIdAsync();

        using var draft = await cfo.PostAsJsonAsync($"{Runs}/{id}/reject", new { reason = "Too early" });
        _ = await owner.RunActionAsync(id, "submit");
        using var noReason = await cfo.PostAsJsonAsync($"{Runs}/{id}/reject", new { });
        var noReasonBody = await noReason.ReadJsonAsync();
        using var emptyBody = await cfo.PostWithoutBodyAsync($"{Runs}/{id}/reject");
        using var tooShort = await cfo.PostAsJsonAsync($"{Runs}/{id}/reject", new { reason = "no" });
        using var rejected = await cfo.PostAsJsonAsync($"{Runs}/{id}/reject", new { reason = "Cash flow" });
        var run = (await rejected.ReadJsonAsync()).GetProperty("data");
        var items = await PayablesTestSupport.ReadDataAsync(owner, "/api/v1/accounts-payable/open-items?status=open");

        Assert.Equal(HttpStatusCode.Conflict, draft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.True(noReasonBody.HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooShort.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(("rejected", "Cash flow"), (run.GetProperty("status").GetString(), run.GetProperty("workflow").GetProperty("rejection_reason").GetString()));
        Assert.Equal(2, items.GetArrayLength());
    }

    [Fact]
    public async Task Cancel_DropsARunAndKeepsTheOptionalReason()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunCancel");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var withReason = await http.CreateRunIdAsync();

        using var tooLong = await http.PostAsJsonAsync($"{Runs}/{withReason}/cancel", new { reason = new string('x', 1001) });
        using var cancelled = await http.PostAsJsonAsync($"{Runs}/{withReason}/cancel", new { reason = "Wrong bank" });
        using var again = await http.PostAsJsonAsync($"{Runs}/{withReason}/cancel", new { });
        var plain = await http.CreateRunIdAsync();
        using var emptyBody = await http.PostWithoutBodyAsync($"{Runs}/{plain}/cancel");
        using var missing = await http.PostAsJsonAsync($"{Runs}/{Guid.NewGuid()}/cancel", new { });
        var run = (await cancelled.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(("cancelled", "Wrong bank"), (run.GetProperty("status").GetString(), run.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.OK, emptyBody.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task RemoveItem_WorksTheDraftOutAgain()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunRemove");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.CreateRunDataAsync();
        var rows = run.GetProperty("items").EnumerateArray().ToArray();
        var first = rows[0].GetProperty("open_item_id").GetString()!;
        var second = rows[1].GetProperty("open_item_id").GetString()!;

        using var removed = await http.DeleteAtAsync($"{Runs}/{run.Id()}/items/{first}");
        var changed = (await removed.ReadJsonAsync()).GetProperty("data");
        using var unknown = await http.DeleteAtAsync($"{Runs}/{run.Id()}/items/{first}");
        using var last = await http.DeleteAtAsync($"{Runs}/{run.Id()}/items/{second}");
        var emptied = (await last.ReadJsonAsync()).GetProperty("data");
        using var missingRun = await http.DeleteAtAsync($"{Runs}/{Guid.NewGuid()}/items/{second}");

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(("draft", 1), (changed.GetProperty("status").GetString(), changed.GetProperty("items").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, last.StatusCode);
        Assert.Equal(("cancelled", "0.00", 0), (emptied.GetProperty("status").GetString(), emptied.GetProperty("totals").GetProperty("net_total").GetString(), emptied.GetProperty("items").GetArrayLength()));
        Assert.Equal(HttpStatusCode.NotFound, missingRun.StatusCode);
    }

    [Fact]
    public async Task RemoveItem_IsRefusedOnceTheRunIsSubmitted()
    {
        var world = await factory.SeedPayablesWorldAsync("ApRunRemoveLocked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.CreateRunDataAsync();
        var item = run.GetProperty("items")[0].GetProperty("open_item_id").GetString()!;
        _ = await http.RunActionAsync(run.Id(), "submit");

        using var response = await http.DeleteAtAsync($"{Runs}/{run.Id()}/items/{item}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
