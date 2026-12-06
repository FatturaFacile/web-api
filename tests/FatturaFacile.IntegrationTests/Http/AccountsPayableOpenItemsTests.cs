// <copyright file="AccountsPayableOpenItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PayablesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccountsPayableOpenItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ap = "/api/v1/accounts-payable";

    [Fact]
    public async Task List_DrawsTheOpenItemsWithTheirDiscountFigures()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Ap + "/open-items");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rows = body.GetProperty("data");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(JsonValueKind.Object, body.GetProperty("meta").ValueKind);
        var first = rows[0];
        Assert.Equal(world.Supplier.ToString(), first.GetProperty("supplier_id").GetString());
        Assert.StartsWith("Supplier ", first.GetProperty("supplier_name").GetString(), StringComparison.Ordinal);
        Assert.Equal(("invoice", "electronic_xml", "open", "EUR"), (first.GetProperty("kind").GetString(), first.GetProperty("source").GetString(), first.GetProperty("status").GetString(), first.GetProperty("currency").GetString()));
        Assert.Equal(("122.00", "0.00", "0.00", "122.00"), (first.GetProperty("original_amount").GetString(), first.GetProperty("paid_amount").GetString(), first.GetProperty("discount_taken_amount").GetString(), first.GetProperty("open_amount").GetString()));
        Assert.Equal(JsonValueKind.Null, first.GetProperty("hold").ValueKind);
        Assert.Equal(JsonValueKind.Null, first.GetProperty("payment_block").ValueKind);
        Assert.Equal(JsonValueKind.Null, first.GetProperty("payment_run_id").ValueKind);
        Assert.False(first.GetProperty("skonto_eligible").GetBoolean());
        Assert.Equal(("0.00", "122.00", "122.00"), (first.GetProperty("skonto_savings_amount").GetString(), first.GetProperty("net_payable_with_skonto").GetString(), first.GetProperty("standard_amount").GetString()));
        Assert.True(first.GetProperty("days_past_due").GetInt32() > 0);
        Assert.Equal("CH9300762011623852957", first.GetProperty("creditor_iban").GetString());
        Assert.Equal(JsonValueKind.String, first.GetProperty("created_at").ValueKind);
    }

    [Fact]
    public async Task List_AppliesTheFiltersAndPages()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiFilter");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var other = await factory.AddContactAsync(world.Tenant, "Other supplier", FatturaFacile.Domain.Crm.ContactTypes.Supplier);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, other, new PassiveInvoiceSeed { Number = "OTHER-1", Net = 50m });

        var all = await ReadDataAsync(http, Ap + "/open-items");
        var ofSupplier = await ReadDataAsync(http, $"{Ap}/open-items?supplier_id={other}");
        var open = await ReadDataAsync(http, Ap + "/open-items?status=open&kind=invoice&currency=eur&only_payable=true");
        var paid = await ReadDataAsync(http, Ap + "/open-items?status=paid");
        var credit = await ReadDataAsync(http, Ap + "/open-items?kind=credit_note");
        var searched = await ReadDataAsync(http, Ap + "/open-items?search=other-1");
        var window = await ReadDataAsync(http, Ap + "/open-items?due_from=2000-01-01&due_to=2099-01-01&as_of=2026-12-01");
        var narrow = await ReadDataAsync(http, Ap + "/open-items?due_from=2099-01-01");
        var eligible = await ReadDataAsync(http, Ap + "/open-items?skonto_eligible=true");
        var sorted = await ReadDataAsync(http, Ap + "/open-items?sort_by=due_date");
        using var paged = await http.GetAtAsync(Ap + "/open-items?per_page=2&page=2");
        var pagedBody = await paged.ReadJsonAsync();

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal("OTHER-1", Assert.Single(ofSupplier.EnumerateArray()).GetProperty("document_number").GetString());
        Assert.Equal(3, open.GetArrayLength());
        Assert.Equal(0, paid.GetArrayLength());
        Assert.Equal(0, credit.GetArrayLength());
        Assert.Equal(1, searched.GetArrayLength());
        Assert.Equal(3, window.GetArrayLength());
        Assert.Equal(0, narrow.GetArrayLength());
        Assert.Equal(0, eligible.GetArrayLength());
        Assert.Equal(3, sorted.GetArrayLength());
        Assert.Equal(1, pagedBody.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task List_RejectsInvalidFilters()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiBad", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(Ap + "/open-items?supplier_id=abc&status=nope&kind=x&currency=EU&due_from=bad&as_of=soon&only_payable=maybe&skonto_eligible=maybe&per_page=0&page=0&search=" + new string('x', 101));
        var body = await response.ReadJsonAsync();
        using var order = await http.GetAtAsync(Ap + "/open-items?due_from=2026-03-01&due_to=2026-01-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "supplier_id", "status", "kind", "currency", "due_from", "as_of", "only_payable", "skonto_eligible", "per_page", "page", "search" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, order.StatusCode);
    }

    [Fact]
    public async Task Create_RegistersAManualItemAndLogsIt()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiCreate", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Ap + "/open-items", ValidBody(world.Supplier));
        var item = (await response.ReadJsonAsync()).GetProperty("data");
        var shown = await ReadDataAsync(http, $"{Ap}/open-items/{item.Id()}");
        var history = await ReadDataAsync(http, $"{Ap}/open-items/{item.Id()}/history");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("manual", "invoice", "M-1", "EUR", "open"), (item.GetProperty("source").GetString(), item.GetProperty("kind").GetString(), item.GetProperty("document_number").GetString(), item.GetProperty("currency").GetString(), item.GetProperty("status").GetString()));
        Assert.Equal(("100.50", "CH9300762011623852957", "Rent"), (item.GetProperty("open_amount").GetString(), item.GetProperty("creditor_iban").GetString(), item.GetProperty("notes").GetString()));
        Assert.Equal(("2.00", "document", true), (item.GetProperty("skonto_percentage").GetString(), item.GetProperty("skonto_terms_source").GetString(), item.GetProperty("skonto_eligible").GetBoolean()));
        Assert.Equal(item.Id(), shown.Id());
        var entry = Assert.Single(history.EnumerateArray());
        Assert.Equal(("created", "open"), (entry.GetProperty("event").GetString(), entry.GetProperty("to_status").GetString()));
        Assert.Equal("manual", entry.GetProperty("context").GetProperty("source").GetString());
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_RegistersTheItemOnlyOnce()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiIdem", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ap-oi-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(Ap + "/open-items", ValidBody(world.Supplier), key);
        using var replay = await http.PostIdempotentAsync(Ap + "/open-items", ValidBody(world.Supplier), key);
        var items = await ReadDataAsync(http, Ap + "/open-items");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, items.GetArrayLength());
    }

    [Fact]
    public async Task Create_RejectsInvalidBodies()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiCreateBad", invoices: 0);
        var foreign = await factory.SeedPayablesWorldAsync("ApiOiCreateForeign", invoices: 0);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(Ap + "/open-items", new { });
        var emptyBody = await empty.ReadJsonAsync();
        using var invalid = await http.PostAsJsonAsync(Ap + "/open-items", new
        {
            supplier_id = Guid.NewGuid(),
            kind = "receipt",
            document_number = new string('x', 101),
            document_date = "soon",
            due_date = "later",
            currency = "EU",
            amount = 0,
            creditor_iban = "not an iban",
            skonto_percentage = 101,
            skonto_days = 366,
            notes = new string('x', 2001),
        });
        var invalidBody = await invalid.ReadJsonAsync();
        using var wrongTypes = await http.PostAsJsonAsync(Ap + "/open-items", new { supplier_id = "abc", document_number = 5, amount = "abc", skonto_days = "x", notes = true });
        var typesBody = await wrongTypes.ReadJsonAsync();
        using var foreignSupplier = await http.PostAsJsonAsync(Ap + "/open-items", ValidBody(foreign.Supplier));
        using var order = await http.PostAsJsonAsync(Ap + "/open-items", ValidBody(world.Supplier, dueInDays: -10));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "supplier_id", "document_number", "document_date", "due_date", "currency", "amount" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "supplier_id", "kind", "document_number", "document_date", "due_date", "currency", "amount", "creditor_iban", "skonto_percentage", "skonto_days", "notes" })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        foreach (var field in new[] { "supplier_id", "document_number", "amount", "skonto_days", "notes" })
        {
            Assert.True(typesBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, order.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheItemAtTheAsOfDateAndAnswers404And422()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);

        var item = await ReadDataAsync(http, $"{Ap}/open-items/{id}?as_of=2026-04-01");
        using var missing = await http.GetAtAsync($"{Ap}/open-items/{Guid.NewGuid()}");
        using var invalid = await http.GetAtAsync($"{Ap}/open-items/{id}?as_of=soon");

        Assert.Equal(id, item.Id());
        Assert.Equal(world.Supplier.ToString(), item.GetProperty("supplier_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Block_PutsTheItemUnderAdministrativeBlock()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiBlock");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);
        var path = $"{Ap}/open-items/{id}/block";

        using var blocked = await http.PostAsJsonAsync(path, new { reason = "Missing documents" });
        var item = (await blocked.ReadJsonAsync()).GetProperty("data");
        using var again = await http.PostAsJsonAsync(path, new { reason = "Again" });
        using var disputeWhileHeld = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/dispute", new { reason = "Wrong price" });

        Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        Assert.Equal(("blocked", "administrative_block", "administrative_block"), (item.GetProperty("status").GetString(), item.GetProperty("hold").GetProperty("type").GetString(), item.GetProperty("payment_block").GetString()));
        Assert.Equal("Missing documents", item.GetProperty("hold").GetProperty("reason").GetString());
        Assert.Equal(JsonValueKind.String, item.GetProperty("hold").GetProperty("held_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, disputeWhileHeld.StatusCode);
    }

    [Fact]
    public async Task Dispute_PutsTheItemInDispute()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiDispute", invoices: 0);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "OPEN-1", Net = 100m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);

        using var disputed = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/dispute", new { reason = "Wrong price" });
        var item = (await disputed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, disputed.StatusCode);
        Assert.Equal(("disputed", "dispute", "disputed"), (item.GetProperty("status").GetString(), item.GetProperty("hold").GetProperty("type").GetString(), item.GetProperty("payment_block").GetString()));
    }

    [Fact]
    public async Task Hold_RejectsInvalidBodiesAndUnknownItems()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiHoldBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);

        foreach (var action in new[] { "block", "dispute", "release" })
        {
            var path = $"{Ap}/open-items/{id}/{action}";
            using var none = await http.PostAsJsonAsync(path, new { });
            using var shortReason = await http.PostAsJsonAsync(path, new { reason = "ab" });
            using var longReason = await http.PostAsJsonAsync(path, new { reason = new string('x', 1001) });
            using var wrongType = await http.PostAsJsonAsync(path, new { reason = true });
            using var missing = await http.PostAsJsonAsync($"{Ap}/open-items/{Guid.NewGuid()}/{action}", new { reason = "Check" });

            foreach (var response in new[] { none, shortReason, longReason, wrongType })
            {
                Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            }

            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        }
    }

    [Fact]
    public async Task Release_LiftsTheHoldAndTheHistoryKeepsTheTrail()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiRelease");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);
        using var notHeld = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/release", new { reason = "Nothing to lift" });
        using var disputed = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/dispute", new { reason = "Wrong price" });

        using var released = await http.PostAsJsonAsync($"{Ap}/open-items/{id}/release", new { reason = "Credit note received" });
        var item = (await released.ReadJsonAsync()).GetProperty("data");
        var history = await ReadDataAsync(http, $"{Ap}/open-items/{id}/history");
        using var missing = await http.GetAtAsync($"{Ap}/open-items/{Guid.NewGuid()}/history");

        Assert.Equal(HttpStatusCode.Conflict, notHeld.StatusCode);
        Assert.Equal(HttpStatusCode.OK, disputed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(("open", JsonValueKind.Null), (item.GetProperty("status").GetString(), item.GetProperty("hold").ValueKind));
        Assert.Equal(["disputed", "released"], history.EnumerateArray().Select(e => e.GetProperty("event").GetString()!));
        var entry = history[1];
        Assert.Equal(("disputed", "open", "Credit note received"), (entry.GetProperty("from_status").GetString(), entry.GetProperty("to_status").GetString(), entry.GetProperty("reason").GetString()));
        Assert.Equal("dispute", entry.GetProperty("context").GetProperty("held_reason").GetString());
        Assert.Equal(JsonValueKind.String, entry.GetProperty("occurred_at").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task SkontoTerms_SetsAndClearsTheDocumentOverride()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiSkonto");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);
        var path = $"{Ap}/open-items/{id}/skonto-terms";

        using var set = await http.PutAsJsonAsync(path, new { skonto_percentage = 2, skonto_days = 365 });
        var item = (await set.ReadJsonAsync()).GetProperty("data");
        using var cleared = await http.PutAsJsonAsync(path, new { skonto_percentage = (decimal?)null, skonto_days = (int?)null });
        var clearedItem = (await cleared.ReadJsonAsync()).GetProperty("data");
        var history = await ReadDataAsync(http, $"{Ap}/open-items/{id}/history");

        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.Equal(("2.00", "document", "2027-03-05"), (item.GetProperty("skonto_percentage").GetString(), item.GetProperty("skonto_terms_source").GetString(), item.GetProperty("skonto_deadline_date").GetString()));
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.False(clearedItem.GetProperty("skonto_eligible").GetBoolean());
        Assert.Equal(JsonValueKind.Null, clearedItem.GetProperty("skonto_percentage").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedItem.GetProperty("skonto_terms_source").ValueKind);
        Assert.Equal(["skonto_terms_changed", "skonto_terms_changed"], history.EnumerateArray().Select(e => e.GetProperty("event").GetString()!));
    }

    [Fact]
    public async Task SkontoTerms_RejectsInvalidBodiesAndUnknownItems()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiSkontoBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await FirstItemIdAsync(http);
        var path = $"{Ap}/open-items/{id}/skonto-terms";

        using var absent = await http.PutAsJsonAsync(path, new { });
        var absentBody = await absent.ReadJsonAsync();
        using var half = await http.PutAsJsonAsync(path, new { skonto_percentage = 2, skonto_days = (int?)null });
        using var range = await http.PutAsJsonAsync(path, new { skonto_percentage = 101, skonto_days = 366 });
        using var zero = await http.PutAsJsonAsync(path, new { skonto_percentage = 0, skonto_days = -1 });
        using var types = await http.PutAsJsonAsync(path, new { skonto_percentage = "abc", skonto_days = "x" });
        using var missing = await http.PutAsJsonAsync($"{Ap}/open-items/{Guid.NewGuid()}/skonto-terms", new { skonto_percentage = (decimal?)null, skonto_days = (int?)null });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, absent.StatusCode);
        Assert.True(absentBody.HasError("skonto_percentage"));
        Assert.True(absentBody.HasError("skonto_days"));
        foreach (var response in new[] { half, range, zero, types })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task OpenItemsReservedByARun_ShowTheRunAndTheInvoiceApprovalBlocks()
    {
        var world = await factory.SeedPayablesWorldAsync("ApiOiRun", invoices: 1);
        _ = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "PENDING-1", Net = 100m, ApprovalStatus = "pending" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var all = await ReadDataAsync(http, Ap + "/open-items");
        var pending = all.EnumerateArray().Single(row => string.Equals(row.GetProperty("document_number").GetString(), "PENDING-1", StringComparison.Ordinal));
        var reservable = all.EnumerateArray().Single(row => !string.Equals(row.GetProperty("document_number").GetString(), "PENDING-1", StringComparison.Ordinal));
        var batch = await http.CreateBatchIdAsync([reservable.Id()]);

        var reserved = await ReadDataAsync(http, $"{Ap}/open-items/{reservable.Id()}");

        Assert.Equal("invoice_not_approved", pending.GetProperty("payment_block").GetString());
        Assert.Equal(("in_proposal", "in_payment_run", batch), (reserved.GetProperty("status").GetString(), reserved.GetProperty("payment_block").GetString(), reserved.GetProperty("payment_run_id").GetString()));
    }

    private static object ValidBody(Guid supplier, int dueInDays = 30) => new
    {
        supplier_id = supplier,
        kind = "invoice",
        document_number = "M-1",
        document_date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        due_date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(dueInDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        currency = "eur",
        amount = 100.495m,
        creditor_iban = "ch93 0076 2011 6238 5295 7",
        skonto_percentage = 2,
        skonto_days = 60,
        notes = "Rent",
    };

    private static async Task<string> FirstItemIdAsync(HttpClient http) =>
        (await ReadDataAsync(http, Ap + "/open-items")).EnumerateArray().First().Id();
}
