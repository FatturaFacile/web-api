// <copyright file="PayablesBatchesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Payables;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PayablesBatchesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Preview_ProposesTheRunWithoutSavingIt()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbPreview");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2030-01-01", prioritize_skonto = true, currency = "eur", supplier_id = world.Supplier });
        var preview = (await response.ReadJsonAsync()).GetProperty("data");
        var batch = preview.GetProperty("batch");
        var batches = await ReadDataAsync(http, Root + "/batches");
        var items = await http.ListPayablesAsync("?status=open");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, preview.GetProperty("candidates").GetArrayLength());
        Assert.Equal(0, preview.GetProperty("credit_notes").GetArrayLength());
        Assert.Equal(0, preview.GetProperty("excluded").GetArrayLength());
        Assert.Equal(("preview", "draft"), (batch.GetProperty("id").GetString(), batch.GetProperty("status").GetString()));
        Assert.Equal(366m, batch.GetProperty("totals").GetProperty("gross_amount").AsDecimal());
        Assert.Equal(0, batches.GetArrayLength());
        Assert.Equal(2, items.GetArrayLength());
    }

    [Fact]
    public async Task Preview_WithTickedItems_ProposesOnlyThose()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbTicked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.FirstPayableIdAsync();

        using var response = await http.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2030-01-01", prioritize_skonto = false, currency = "EUR", item_ids = new[] { first }, set_off_ids = Array.Empty<string>() });
        var batch = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("batch");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, batch.GetProperty("totals").GetProperty("lines").GetInt32());
    }

    [Fact]
    public async Task Preview_BeforeTheDueDate_ListsNothingAsDue()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbEarly");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2026-01-01", prioritize_skonto = false, currency = "EUR" });
        var preview = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, preview.GetProperty("batch").GetProperty("totals").GetProperty("lines").GetInt32());
    }

    [Fact]
    public async Task Preview_RejectsInvalidCriteria()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbPreviewBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string path = Root + "/batches/preview";

        using var empty = await http.PostAsJsonAsync(path, new { });
        var emptyBody = await empty.ReadJsonAsync();
        using var invalid = await http.PostAsJsonAsync(path, new { cutoff_date = "soon", prioritize_skonto = true, currency = "EU", supplier_id = Guid.NewGuid(), item_ids = new[] { "x" }, set_off_ids = new[] { "y" } });
        var invalidBody = await invalid.ReadJsonAsync();
        using var wrongTypes = await http.PostAsJsonAsync(path, new { cutoff_date = 5, prioritize_skonto = "yes", currency = 3, supplier_id = 4, item_ids = "a", set_off_ids = 1 });
        using var tooMany = await http.PostAsJsonAsync(path, new { cutoff_date = "2030-01-01", prioritize_skonto = true, item_ids = Enumerable.Range(0, 2001).Select(_ => Guid.NewGuid().ToString()).ToArray() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("cutoff_date"));
        Assert.True(emptyBody.HasError("prioritize_skonto"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "cutoff_date", "currency", "supplier_id", "item_ids.0", "set_off_ids.0" })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
    }

    [Fact]
    public async Task Create_SavesTheRunAndReservesTheItems()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ids = (await http.ListPayablesAsync()).EnumerateArray().Select(row => row.Id()).ToArray();

        using var response = await http.CreateBatchAsync(ids);
        var batch = (await response.ReadJsonAsync()).GetProperty("data");
        var items = await http.ListPayablesAsync("?status=in_batch");
        using var again = await http.CreateBatchAsync(ids);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("draft", batch.GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(batch.GetProperty("number").GetString()));
        Assert.Equal((366m, 0m, 366m, 1, 2), (batch.GetProperty("totals").GetProperty("gross_amount").AsDecimal(), batch.GetProperty("totals").GetProperty("set_off_amount").AsDecimal(), batch.GetProperty("totals").GetProperty("net_amount").AsDecimal(), batch.GetProperty("totals").GetProperty("transfers").GetInt32(), batch.GetProperty("totals").GetProperty("lines").GetInt32()));
        var transfer = Assert.Single(batch.GetProperty("transfers").EnumerateArray());
        Assert.Equal(("CH9300762011623852957", world.Supplier.ToString(), 2), (transfer.GetProperty("iban").GetString(), transfer.GetProperty("supplier_id").GetString(), transfer.GetProperty("lines").GetArrayLength()));
        Assert.Equal(2, items.GetArrayLength());
        Assert.All(items.EnumerateArray(), row => Assert.Equal(batch.Id(), row.GetProperty("batch_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task Create_RejectsInvalidCriteria()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbCreateBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string path = Root + "/batches";

        using var missingLists = await http.PostAsJsonAsync(path, new { cutoff_date = "2030-01-01", prioritize_skonto = false, currency = "EUR" });
        var missingBody = await missingLists.ReadJsonAsync();
        using var emptyItems = await http.CreateBatchAsync([]);
        using var unknownItem = await http.CreateBatchAsync([Guid.NewGuid().ToString()]);
        using var badItem = await http.CreateBatchAsync(["nope"]);
        using var nullItems = await http.PostAsJsonAsync(path, new { cutoff_date = "2030-01-01", prioritize_skonto = false, item_ids = (string[]?)null, set_off_ids = Array.Empty<string>() });
        var batches = await ReadDataAsync(http, path);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingLists.StatusCode);
        Assert.True(missingBody.HasError("item_ids"));
        Assert.True(missingBody.HasError("set_off_ids"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyItems.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownItem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badItem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullItems.StatusCode);
        Assert.Equal(0, batches.GetArrayLength());
    }

    [Fact]
    public async Task List_FiltersAndPagesTheRuns()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbList", invoices: 3);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ids = (await http.ListPayablesAsync()).EnumerateArray().Select(row => row.Id()).ToArray();
        var first = await http.CreateBatchIdAsync([ids[0]]);
        var second = await http.CreateBatchIdAsync([ids[1]]);
        using var cancelled = await http.PostEmptyAsync($"{Root}/batches/{second}/cancel");

        var all = await ReadDataAsync(http, Root + "/batches");
        var drafts = await ReadDataAsync(http, Root + "/batches?status=draft");
        var cancelledRuns = await ReadDataAsync(http, Root + "/batches?status=cancelled");
        var sorted = await ReadDataAsync(http, Root + "/batches?sort_by=created_at");
        using var paged = await http.GetAtAsync(Root + "/batches?per_page=1&page=2");
        var pagedBody = await paged.ReadJsonAsync();
        using var invalid = await http.GetAtAsync(Root + "/batches?status=nope&per_page=0&page=0");
        var invalidBody = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(2, all.GetArrayLength());
        Assert.Equal(first, Assert.Single(drafts.EnumerateArray()).Id());
        Assert.Equal(second, Assert.Single(cancelledRuns.EnumerateArray()).Id());
        Assert.Equal(2, sorted.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Equal(1, pagedBody.GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "status", "per_page", "page" })
        {
            Assert.True(invalidBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task Show_ReturnsTheRunAndAnswers404()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateBatchIdAsync();

        var batch = await ReadDataAsync(http, $"{Root}/batches/{id}");
        using var missing = await http.GetAtAsync($"{Root}/batches/{Guid.NewGuid()}");

        Assert.Equal(id, batch.Id());
        Assert.Equal("draft", batch.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, batch.GetProperty("executed_at").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Run_GoesThroughSubmitApproveAndExecute()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbFlow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var bank = (await factory.PostingAccountsAsync(world.Tenant))["bank"];
        var id = await owner.CreateBatchIdAsync(bank: bank);
        var path = $"{Root}/batches/{id}";
        using var earlyExecute = await owner.PostEmptyAsync(path + "/execute");
        using var earlyApprove = await approver.PostEmptyAsync(path + "/approve");
        using var submit = await owner.PostEmptyAsync(path + "/submit");
        var submitted = (await submit.ReadJsonAsync()).GetProperty("data");
        using var submitAgain = await owner.PostEmptyAsync(path + "/submit");
        using var selfApprove = await owner.PostEmptyAsync(path + "/approve");
        using var badReason = await approver.PostAsJsonAsync(path + "/approve", new { reason = "ab" });

        using var approve = await approver.PostAsJsonAsync(path + "/approve", new { reason = "Funds available" });
        var approved = (await approve.ReadJsonAsync()).GetProperty("data");
        var authorized = await approver.ListPayablesAsync("?status=authorized");
        using var execute = await owner.PostEmptyAsync(path + "/execute");
        var executed = (await execute.ReadJsonAsync()).GetProperty("data");
        var paid = await owner.ListPayablesAsync("?status=paid");
        using var cancelExecuted = await owner.PostEmptyAsync(path + "/cancel");
        using var executeAgain = await owner.PostEmptyAsync(path + "/execute");

        Assert.Equal(HttpStatusCode.Conflict, earlyExecute.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, earlyApprove.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal("pending_approval", submitted.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, submitAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, selfApprove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("approved", approved.GetProperty("status").GetString());
        // Only a rejection keeps its reason on the run
        Assert.Equal(("approved", null), (approved.GetProperty("approval").GetProperty("decision").GetString(), approved.GetProperty("approval").GetProperty("reason").GetString()));
        Assert.Equal(2, authorized.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        Assert.Equal("executed", executed.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.String, executed.GetProperty("executed_at").ValueKind);
        Assert.Equal(2, paid.GetArrayLength());
        Assert.All(paid.EnumerateArray(), row => Assert.Equal(0m, row.GetProperty("open_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.Conflict, cancelExecuted.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, executeAgain.StatusCode);
    }

    [Fact]
    public async Task Approve_WithoutABody_IsAccepted()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbNoBody");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateBatchIdAsync();
        using var submit = await owner.PostEmptyAsync($"{Root}/batches/{id}/submit");

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{Root}/batches/{id}/approve");
        using var approve = await approver.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
    }

    [Fact]
    public async Task Reject_FreesTheItems()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateBatchIdAsync();
        var path = $"{Root}/batches/{id}";
        using var early = await approver.PostAsJsonAsync(path + "/reject", new { reason = "Too early" });
        using var submit = await owner.PostEmptyAsync(path + "/submit");

        using var noReason = await approver.PostEmptyAsync(path + "/reject");
        using var reject = await approver.PostAsJsonAsync(path + "/reject", new { reason = "Cash flow" });
        var rejected = (await reject.ReadJsonAsync()).GetProperty("data");
        var open = await owner.ListPayablesAsync("?status=open");
        using var cancelRejected = await owner.PostEmptyAsync(path + "/cancel");

        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reject.StatusCode);
        Assert.Equal("rejected", rejected.GetProperty("status").GetString());
        Assert.Equal(("rejected", "Cash flow"), (rejected.GetProperty("approval").GetProperty("decision").GetString(), rejected.GetProperty("approval").GetProperty("reason").GetString()));
        Assert.Equal(2, open.GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, cancelRejected.StatusCode);
    }

    [Fact]
    public async Task Cancel_DropsADraftAndFreesTheItems()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbCancel");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateBatchIdAsync();

        using var cancel = await http.PostEmptyAsync($"{Root}/batches/{id}/cancel");
        var cancelled = (await cancel.ReadJsonAsync()).GetProperty("data");
        var open = await http.ListPayablesAsync("?status=open");
        using var again = await http.PostEmptyAsync($"{Root}/batches/{id}/cancel");
        using var missing = await http.PostEmptyAsync($"{Root}/batches/{Guid.NewGuid()}/cancel");
        using var newRun = await http.CreateBatchAsync(open.EnumerateArray().Select(row => row.Id()));

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal(2, open.GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Created, newRun.StatusCode);
    }

    [Fact]
    public async Task Execute_IsRefusedWhileAnItemOfTheRunIsHeld()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbHeld");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var id = await owner.CreateBatchIdAsync();
        var path = $"{Root}/batches/{id}";
        using var submit = await owner.PostEmptyAsync(path + "/submit");
        using var approve = await approver.PostEmptyAsync(path + "/approve");
        var item = await owner.FirstPayableIdAsync();
        using var block = await owner.PostAsJsonAsync($"{Root}/items/{item}/block", new { kind = "dispute", reason = "Wrong price" });

        using var execute = await owner.PostEmptyAsync(path + "/execute");
        using var released = await owner.PostAsJsonAsync($"{Root}/items/{item}/release", new { reason = "Settled" });
        using var executeAgain = await owner.PostEmptyAsync(path + "/execute");

        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.OK, block.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, execute.StatusCode);
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(HttpStatusCode.OK, executeAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
    }

    [Fact]
    public async Task Run_OffsetsACreditNoteAgainstTheInvoices()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbCredit");
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "CN-1", DocumentType = "TD04", Net = 30m });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var invoices = (await owner.ListPayablesAsync("?document_type=xml_invoice")).EnumerateArray().Select(row => row.Id()).ToArray();
        var credit = Assert.Single((await owner.ListPayablesAsync("?document_type=credit_note")).EnumerateArray()).Id();

        using var preview = await owner.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2030-01-01", prioritize_skonto = false, currency = "EUR" });
        var proposed = (await preview.ReadJsonAsync()).GetProperty("data");
        var bank = (await factory.PostingAccountsAsync(world.Tenant))["bank"];
        using var create = await owner.CreateBatchAsync(invoices, [credit], bank: bank);
        var batch = (await create.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/batches/{batch.Id()}";
        using var submit = await owner.PostEmptyAsync(path + "/submit");
        using var approve = await approver.PostEmptyAsync(path + "/approve");
        using var execute = await owner.PostEmptyAsync(path + "/execute");
        var paidCredit = await owner.ListPayablesAsync("?document_type=credit_note&status=paid");

        Assert.Equal(1, proposed.GetProperty("credit_notes").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.Equal(36.6m, batch.GetProperty("totals").GetProperty("set_off_amount").AsDecimal());
        Assert.Equal(329.4m, batch.GetProperty("totals").GetProperty("net_amount").AsDecimal());
        var setOff = Assert.Single(batch.GetProperty("set_offs").EnumerateArray());
        Assert.Equal(credit, setOff.GetProperty("credit_note_id").GetString());
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        Assert.Equal(1, paidCredit.GetArrayLength());
    }

    [Fact]
    public async Task Run_TakesTheCashDiscountOfTheSupplierAgreement()
    {
        var world = await factory.SeedPayablesWorldAsync("ApbSkonto");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var term = new PayableSupplierTerm(world.Supplier, 2m, 36500);
            term.AssignTenant(world.Tenant);
            _ = ctx.PayableSupplierTerms.Add(term);
            return await ctx.SaveChangesAsync();
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(world.ApproverEmail);
        var listed = await owner.ListPayablesAsync("?skonto_only=true");

        using var preview = await owner.PostAsJsonAsync(Root + "/batches/preview", new { cutoff_date = "2030-01-01", prioritize_skonto = true, currency = "EUR" });
        var savings = (await preview.ReadJsonAsync()).GetProperty("data").GetProperty("batch").GetProperty("totals").GetProperty("skonto_savings").AsDecimal();
        var bank = (await factory.PostingAccountsAsync(world.Tenant))["bank"];
        using var create = await owner.PostAsJsonAsync(Root + "/batches", new { cutoff_date = "2030-01-01", prioritize_skonto = true, currency = "EUR", item_ids = listed.EnumerateArray().Select(row => row.Id()).ToArray(), set_off_ids = Array.Empty<string>(), bank_account_id = bank });
        var batch = (await create.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/batches/{batch.Id()}";
        using var submit = await owner.PostEmptyAsync(path + "/submit");
        using var approve = await approver.PostEmptyAsync(path + "/approve");
        using var execute = await owner.PostEmptyAsync(path + "/execute");
        var summary = await ReadDataAsync(owner, Root + "/items/summary?currency=EUR");

        Assert.Equal(2, listed.GetArrayLength());
        Assert.True(listed.EnumerateArray().First().GetProperty("skonto").GetProperty("percent").AsDecimal() > 0m);
        Assert.True(savings > 0m);
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.True(batch.GetProperty("totals").GetProperty("skonto_savings").AsDecimal() > 0m);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal(HttpStatusCode.OK, execute.StatusCode);
        Assert.Equal(0m, summary.GetProperty("total_open").AsDecimal());
    }
}
