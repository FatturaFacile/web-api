import os

root = r"C:/Users/david/source/repos/forks/forkB/tests/FatturaFacile.IntegrationTests"
os.makedirs(root + "/Http", exist_ok=True)


def gen(folder, name, body):
    header = '// <copyright file="{0}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'.format(name)
    with open(os.path.join(root, folder, name + ".cs"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write(header + body.strip("\n") + "\n")


gen("Support", "ReceivablesItemsTestSupport", """
using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds the receivables of a customer and reads the receivable item endpoints.
/// </summary>
public static class ReceivablesItemsTestSupport
{
    public const string Root = "/api/v1/invoicing/receivables";

    public const string LedgerRoot = "/api/v1/invoicing/customer-ledger";

    public static Task<(HttpClient Client, CatalogWorld World, Guid Customer)> SeedReceivablesAsync(this ApiFactory factory, string label, int invoices = 1)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedReceivablesCoreAsync(factory, label, invoices);
    }

    public static Task<JsonElement> ListItemsAsync(this HttpClient client, string query = "")
    {
        ArgumentNullException.ThrowIfNull(client);
        return ListItemsCoreAsync(client, query);
    }

    public static async Task<string> FirstItemIdAsync(this HttpClient client) =>
        (await client.ListItemsAsync()).EnumerateArray().First().Id();

    public static Task<HttpResponseMessage> AllocateAsync(this HttpClient client, string itemId, decimal amount, string type = "payment")
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(Root + "/allocations", new
        {
            allocations = new[] { new { receivable_item_id = itemId, type, amount, value_date = "2026-06-01", reference = "BANK-1", notes = "Wire" } },
        });
    }

    private static async Task<(HttpClient Client, CatalogWorld World, Guid Customer)> SeedReceivablesCoreAsync(ApiFactory factory, string label, int invoices)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        for (var index = 0; index < invoices; index++)
        {
            _ = await factory.SeedDraftInvoiceAsync(world.Tenant, customer, approved: true);
        }

        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world, customer);
    }

    private static async Task<JsonElement> ListItemsCoreAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Root + "/items" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
""")

gen("Http", "ReceivablesItemsTests", """
using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesItemsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task List_SyncsTheInvoicesAndAppliesTheFilters()
    {
        var (client, world, acme) = await factory.SeedReceivablesAsync("RiList", invoices: 2);
        using var http = client;
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        _ = await factory.SeedDraftInvoiceAsync(world.Tenant, beta, approved: true);
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        var all = await http.ListItemsAsync();
        var ofAcme = await http.ListItemsAsync($"?customer_id={acme}");
        var overdue = await http.ListItemsAsync("?status=overdue");
        var open = await http.ListItemsAsync("?status=open");
        var openOnly = await http.ListItemsAsync("?open_only=1");
        var invoices = await http.ListItemsAsync("?document_type=invoice&currency=EUR");
        var debitNotes = await http.ListItemsAsync("?document_type=debit_note");
        var current = await http.ListItemsAsync("?bucket=current");
        var unknownBucket = await http.ListItemsAsync("?bucket=nope");
        var dueWindow = await http.ListItemsAsync("?due_from=2000-01-01&due_to=2099-01-01&issued_from=2000-01-01&issued_to=2099-01-01");
        var paged = await http.ListItemsAsync("?per_page=1");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(2, ofAcme.GetArrayLength());
        Assert.Equal(3, overdue.GetArrayLength());
        Assert.Equal(0, open.GetArrayLength());
        Assert.Equal(3, openOnly.GetArrayLength());
        Assert.Equal(3, invoices.GetArrayLength());
        Assert.Equal(0, debitNotes.GetArrayLength());
        Assert.Equal(0, current.GetArrayLength());
        Assert.Equal(0, unknownBucket.GetArrayLength());
        Assert.Equal(3, dueWindow.GetArrayLength());
        Assert.InRange(paged.GetArrayLength(), 1, 3);
        var first = all.EnumerateArray().First();
        Assert.Equal((122m, 122m, 0m), (first.GetProperty("original_amount").AsDecimal(), first.GetProperty("open_amount").AsDecimal(), first.GetProperty("settled_amount").AsDecimal()));
        Assert.Equal(("overdue", "open", "invoice"), (first.GetProperty("status").GetString(), first.GetProperty("stored_status").GetString(), first.GetProperty("document_type").GetString()));
        Assert.True(first.GetProperty("days_past_due").GetInt32() > 0);
    }

    [Fact]
    public async Task List_RejectsInvalidFilters()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiListBad");
        using var http = client;

        using var response = await http.GetAtAsync(Root + "/items?customer_id=" + Guid.NewGuid() + "&status=nope&document_type=x&currency=EU&open_only=maybe&due_from=bad&issued_from=2026-03-01&issued_to=2026-01-01");
        var body = await response.ReadJsonAsync();
        using var notUuid = await http.GetAtAsync(Root + "/items?customer_id=abc");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "customer_id", "status", "document_type", "currency", "open_only", "due_from", "issued_to" })
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notUuid.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheItemWithItsAllocationsAndAnswers404()
    {
        var (client, world, _) = await factory.SeedReceivablesAsync("RiShow");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        using var allocated = await http.AllocateAsync(id, 22m);
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        using var show = await http.GetAtAsync($"{Root}/items/{id}");
        var item = (await show.ReadJsonAsync()).GetProperty("data");
        using var missing = await http.GetAtAsync($"{Root}/items/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, allocated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(1, item.GetProperty("allocations").GetArrayLength());
        Assert.Equal(("partially_paid", 100m), (item.GetProperty("stored_status").GetString(), item.GetProperty("open_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Dispute_OpensAndClosesTheDispute()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiDispute");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        var path = $"{Root}/items/{id}/dispute";

        using var open = await http.PostAsJsonAsync(path, new { disputed = true, reason = "Wrong price" });
        var disputed = (await open.ReadJsonAsync()).GetProperty("data");
        using var close = await http.PostAsJsonAsync(path, new { disputed = false });
        var released = (await close.ReadJsonAsync()).GetProperty("data");
        using var noFlag = await http.PostAsJsonAsync(path, new { reason = "x" });
        using var noReason = await http.PostAsJsonAsync(path, new { disputed = true });
        using var longReason = await http.PostAsJsonAsync(path, new { disputed = true, reason = new string('x', 501) });
        using var wrongType = await http.PostAsJsonAsync(path, new { disputed = "yes" });
        using var missing = await http.PostAsJsonAsync($"{Root}/items/{Guid.NewGuid()}/dispute", new { disputed = true, reason = "x" });

        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        Assert.Equal(("disputed", "Wrong price"), (disputed.GetProperty("status").GetString(), disputed.GetProperty("dispute_reason").GetString()));
        Assert.Equal(HttpStatusCode.OK, close.StatusCode);
        Assert.NotEqual("disputed", released.GetProperty("status").GetString());
        Assert.Equal(JsonValueKindNull, released.GetProperty("dispute_reason").ValueKind);
        Assert.True((await noFlag.ReadJsonAsync()).HasError("disputed"));
        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await longReason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Allocate_RecordsTheAllocationsAndReverseUndoesThem()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiAllocate");
        using var http = client;
        var id = await http.FirstItemIdAsync();

        using var allocate = await http.AllocateAsync(id, 22m);
        var result = (await allocate.ReadJsonAsync()).GetProperty("data");
        var allocation = result.GetProperty("allocations")[0];
        var allocationId = allocation.Id();
        using var reverse = await http.PostAsJsonAsync($"{Root}/allocations/{allocationId}/reverse", new { });
        var reversed = (await reverse.ReadJsonAsync()).GetProperty("data");
        using var again = await http.PostAsJsonAsync($"{Root}/allocations/{allocationId}/reverse", new { });
        using var missing = await http.PostAsJsonAsync($"{Root}/allocations/{Guid.NewGuid()}/reverse", new { });
        var after = await http.ListItemsAsync();

        Assert.Equal(HttpStatusCode.Created, allocate.StatusCode);
        Assert.Equal(1, result.GetProperty("items").GetArrayLength());
        Assert.Equal((22m, "payment", "BANK-1"), (allocation.GetProperty("amount").AsDecimal(), allocation.GetProperty("source_type").GetString(), allocation.GetProperty("source_reference").GetString()));
        Assert.Equal(100m, result.GetProperty("items")[0].GetProperty("open_amount").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, reverse.StatusCode);
        Assert.NotEqual(JsonValueKindNull, reversed.GetProperty("reversed_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("allocation"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(122m, after.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task Allocate_RejectsInvalidBodiesWithoutRecordingAnything()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RiAllocateBad");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        const string path = Root + "/allocations";

        using var empty = await http.PostAsJsonAsync(path, new { });
        using var none = await http.PostAsJsonAsync(path, new { allocations = Array.Empty<object>() });
        using var lines = await http.PostAsJsonAsync(path, new
        {
            allocations = new object[]
            {
                new { receivable_item_id = Guid.NewGuid(), type = "gift", amount = 0, value_date = "2026-06-01" },
                new { receivable_item_id = id, type = "payment", amount = 1.234m },
                new { receivable_item_id = "nope", amount = "x", value_date = "bad" },
            },
        });
        using var tooMuch = await http.AllocateAsync(id, 100_000m);
        var after = await http.ListItemsAsync();

        Assert.True((await empty.ReadJsonAsync()).HasError("allocations"));
        Assert.True((await none.ReadJsonAsync()).HasError("allocations"));
        var errors = await lines.ReadJsonAsync();
        foreach (var field in new[] { "allocations.0.receivable_item_id", "allocations.0.type", "allocations.0.amount", "allocations.1.amount", "allocations.1.value_date", "allocations.2.receivable_item_id", "allocations.2.amount", "allocations.2.value_date" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(122m, after.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }
}
""".replace("JsonValueKindNull", "JsonValueKind.Null").replace("using System.Net;", "using System.Net;" + chr(10) + "using System.Text.Json;", 1))

gen("Http", "ReceivablesCustomerTests", """
using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesItemsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesCustomerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Ledger_ListsTheDocumentsWithARunningBalanceAndAppliesTheFilters()
    {
        var (client, _, customer) = await factory.SeedReceivablesAsync("RcLedger");
        using var http = client;
        var path = $"{Root}/customers/{customer}/ledger";

        using var ledger = await http.GetAtAsync(path);
        var data = (await ledger.ReadJsonAsync()).GetProperty("data");
        using var chf = await http.GetAtAsync(path + "?currency=CHF&document_type=invoice&status=open&from=2000-01-01&to=2099-01-01");
        using var backwards = await http.GetAtAsync(path + "?from=2026-03-01&to=2026-01-01");
        using var unknown = await http.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/ledger");

        Assert.Equal(HttpStatusCode.OK, ledger.StatusCode);
        Assert.Equal(1, data.GetProperty("movements").GetArrayLength());
        Assert.Equal((122m, "document"), (data.GetProperty("closing_balance").AsDecimal(), data.GetProperty("movements")[0].GetProperty("kind").GetString()));
        Assert.Equal(0, (await chf.ReadJsonAsync()).GetProperty("data").GetProperty("movements").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.True((await backwards.ReadJsonAsync()).HasError("to"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task UnreconciledPayments_ListsNothingWithoutManualPaymentsAnd404ForUnknownCustomers()
    {
        var (client, _, customer) = await factory.SeedReceivablesAsync("RcUnrec");
        using var http = client;

        using var response = await http.GetAtAsync($"{Root}/customers/{customer}/unreconciled-payments");
        using var unknown = await http.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/unreconciled-payments");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Statement_BuildsTheOpeningMovementsOpenItemsAgingAndCredit()
    {
        var (client, _, customer) = await factory.SeedReceivablesAsync("RcStatement");
        using var http = client;
        var path = $"{Root}/customers/{customer}/statement";

        using var statement = await http.GetAtAsync(path + "?from=2000-01-01&to=2099-12-31&currency=EUR");
        var data = (await statement.ReadJsonAsync()).GetProperty("data");
        using var defaults = await http.GetAtAsync(path);
        var byDefault = (await defaults.ReadJsonAsync()).GetProperty("data");
        using var later = await http.GetAtAsync(path + "?from=2090-01-01&to=2099-12-31");
        var afterwards = (await later.ReadJsonAsync()).GetProperty("data");
        using var backwards = await http.GetAtAsync(path + "?from=2026-03-01&to=2026-01-01");
        using var unknown = await http.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/statement");

        Assert.Equal(HttpStatusCode.OK, statement.StatusCode);
        Assert.Equal(("Acme", "EUR"), (data.GetProperty("customer").GetProperty("name").GetString(), data.GetProperty("currency").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(data.GetProperty("tenant").GetProperty("name").GetString()));
        Assert.Equal((0m, 122m, 122m), (data.GetProperty("opening_balance").AsDecimal(), data.GetProperty("closing_balance").AsDecimal(), data.GetProperty("total_open").AsDecimal()));
        Assert.Equal(1, data.GetProperty("movements").GetArrayLength());
        var openItem = Assert.Single(data.GetProperty("open_items").EnumerateArray());
        Assert.Equal((122m, true, "overdue"), (openItem.GetProperty("open_amount").AsDecimal(), openItem.GetProperty("is_overdue").GetBoolean(), openItem.GetProperty("status").GetString()));
        Assert.Equal(122m, data.GetProperty("total_overdue").AsDecimal());
        Assert.Equal(122m, data.GetProperty("aging").GetProperty("total_open").AsDecimal());
        Assert.True(data.GetProperty("credit").TryGetProperty("total_exposure", out _));
        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal("EUR", byDefault.GetProperty("currency").GetString());
        Assert.Equal(0, afterwards.GetProperty("movements").GetArrayLength());
        Assert.Equal(122m, afterwards.GetProperty("opening_balance").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Theory]
    [InlineData("pdf")]
    [InlineData("xlsx")]
    public async Task StatementExport_AnswersServiceUnavailableUntilARendererIsConfigured(string format)
    {
        var (client, _, customer) = await factory.SeedReceivablesAsync("RcExport" + format);
        using var http = client;

        using var response = await http.GetAtAsync($"{Root}/customers/{customer}/statement/{format}?from=2026-01-01&to=2026-12-31");
        using var unknown = await http.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/statement/{format}");
        using var backwards = await http.GetAtAsync($"{Root}/customers/{customer}/statement/{format}?from=2026-03-01&to=2026-01-01");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
    }

    [Fact]
    public async Task SendStatement_QueuesTheDispatchAndRequiresARecipient()
    {
        var (client, _, customer) = await factory.SeedReceivablesAsync("RcSend");
        using var http = client;
        var path = $"{Root}/customers/{customer}/statement/send";

        using var noRecipient = await http.PostAsJsonAsync(path, new { from = "2026-01-01", to = "2026-03-01" });
        using var queued = await http.PostAsJsonAsync(path, new { from = "2026-01-01", to = "2026-03-01", recipient = "ar@acme.test", locale = "de" });
        var dispatch = (await queued.ReadJsonAsync()).GetProperty("data");
        using var empty = await http.PostAsJsonAsync(path, new { });
        using var invalid = await http.PostAsJsonAsync(path, new { from = "2026-03-01", to = "2026-01-01", recipient = "nobody", locale = "xx" });
        using var unknown = await http.PostAsJsonAsync($"{Root}/customers/{Guid.NewGuid()}/statement/send", new { from = "2026-01-01", to = "2026-03-01", recipient = "ar@acme.test" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRecipient.StatusCode);
        Assert.True((await noRecipient.ReadJsonAsync()).HasError("recipient"));
        Assert.Equal(HttpStatusCode.Accepted, queued.StatusCode);
        Assert.Equal(("queued", "ar@acme.test"), (dispatch.GetProperty("status").GetString(), dispatch.GetProperty("recipient").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var field in new[] { "to", "recipient", "locale" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task CustomerLedger_ListsTheEntriesAndAgesTheOpenInvoices()
    {
        var (client, world, customer) = await factory.SeedReceivablesAsync("RcLedgerEntries");
        using var http = client;
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");

        using var statement = await http.GetAtAsync($"{LedgerRoot}/{customer}/statement");
        var entries = (await statement.ReadJsonAsync()).GetProperty("data");
        using var paged = await http.GetAtAsync($"{LedgerRoot}/{customer}/statement?per_page=1&sort_by=entry_date");
        using var aging = await http.GetAtAsync($"{LedgerRoot}/{customer}/aging");
        var buckets = (await aging.ReadJsonAsync()).GetProperty("data").GetProperty("aging_buckets");
        using var unknown = await http.GetAtAsync($"{LedgerRoot}/{Guid.NewGuid()}/statement");
        using var unknownAging = await http.GetAtAsync($"{LedgerRoot}/{Guid.NewGuid()}/aging");
        using var foreignStatement = await http.GetAtAsync($"{LedgerRoot}/{foreign}/statement");
        using var foreignAging = await http.GetAtAsync($"{LedgerRoot}/{foreign}/aging");

        Assert.Equal(HttpStatusCode.OK, statement.StatusCode);
        var entry = Assert.Single(entries.EnumerateArray());
        Assert.Equal(("invoice", 122m), (entry.GetProperty("entry_type").GetString(), entry.GetProperty("debit_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Equal(HttpStatusCode.OK, aging.StatusCode);
        Assert.Equal(122m, buckets.GetProperty("total_outstanding").AsDecimal());
        Assert.Equal(buckets.GetProperty("total_outstanding").AsDecimal(), buckets.GetProperty("current").AsDecimal() + buckets.GetProperty("days_1_30").AsDecimal() + buckets.GetProperty("days_31_60").AsDecimal() + buckets.GetProperty("days_61_90").AsDecimal() + buckets.GetProperty("days_90_plus").AsDecimal());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownAging.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignStatement.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignAging.StatusCode);
    }
}
""")

gen("Http", "ReceivablesItemsCrossCuttingTests", """
using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReceivablesItemsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ReceivablesItemsCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] ReadPaths =
    [
        "/items",
        "/items/{id}",
        "/customers/{id}/ledger",
        "/customers/{id}/unreconciled-payments",
        "/customers/{id}/statement",
        "/customers/{id}/statement/pdf",
        "/customers/{id}/statement/xlsx",
    ];

    private static readonly string[] WritePaths =
    [
        "/items/{id}/dispute",
        "/allocations",
        "/allocations/{id}/reverse",
        "/customers/{id}/statement/send",
    ];

    [Fact]
    public async Task Anonymous_IsUnauthorizedOnEveryEndpoint()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        Assert.Equal(ReadPaths.Length + WritePaths.Length + 2, responses.Count);
        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task UserWithoutTheInvoicingModule_IsForbiddenOnEveryEndpoint()
    {
        var world = await factory.SeedCatalogWorldAsync("RxDenied");
        using var client = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var responses = await SendAllAsync(client, Guid.CreateVersion7());

        foreach (var response in responses)
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            response.Dispose();
        }
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var (owner, world, customer) = await factory.SeedReceivablesAsync("RxReader");
        using var ownerClient = owner;
        var id = await ownerClient.FirstItemIdAsync();
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Root + "/items");
        using var show = await reader.GetAtAsync($"{Root}/items/{id}");
        using var ledger = await reader.GetAtAsync($"{LedgerRoot}/{customer}/aging");
        using var dispute = await reader.PostAsJsonAsync($"{Root}/items/{id}/dispute", new { disputed = true, reason = "x" });
        using var allocate = await reader.AllocateAsync(id, 1m);
        using var reverse = await reader.PostAsJsonAsync($"{Root}/allocations/{Guid.NewGuid()}/reverse", new { });
        using var send = await reader.PostAsJsonAsync($"{Root}/customers/{customer}/statement/send", new { from = "2026-01-01", to = "2026-02-01", recipient = "a@b.test" });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ledger.StatusCode);
        foreach (var response in new[] { dispute, allocate, reverse, send })
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(122m, (await ownerClient.ListItemsAsync()).EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var path in WritePaths)
        {
            using var response = await client.PostAsJsonAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { });
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    [Fact]
    public async Task Allocate_WithAnIdempotencyKey_RecordsTheAllocationOnlyOnce()
    {
        var (client, _, _) = await factory.SeedReceivablesAsync("RxIdem");
        using var http = client;
        var id = await http.FirstItemIdAsync();
        var key = "ri-" + Guid.NewGuid().ToString("N");
        var body = new { allocations = new[] { new { receivable_item_id = id, type = "payment", amount = 10m, value_date = "2026-06-01" } } };

        using var first = await http.PostIdempotentAsync(Root + "/allocations", body, key);
        using var replay = await http.PostIdempotentAsync(Root + "/allocations", body, key);
        var items = await http.ListItemsAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(112m, items.EnumerateArray().First().GetProperty("open_amount").AsDecimal());
    }

    [Fact]
    public async Task Items_OfAnotherTenant_AreInvisible()
    {
        var (client, world, _) = await factory.SeedReceivablesAsync("RxTenancy");
        using var http = client;
        var foreign = await factory.AddContactAsync(world.Foreign, "Other");
        _ = await factory.SeedDraftInvoiceAsync(world.Foreign, foreign, approved: true);

        using var byCustomer = await http.GetAtAsync($"{Root}/items?customer_id={foreign}");
        using var ledger = await http.GetAtAsync($"{Root}/customers/{foreign}/ledger");
        using var statement = await http.GetAtAsync($"{Root}/customers/{foreign}/statement");
        using var send = await http.PostAsJsonAsync($"{Root}/customers/{foreign}/statement/send", new { from = "2026-01-01", to = "2026-02-01", recipient = "a@b.test" });
        using var unreconciled = await http.GetAtAsync($"{Root}/customers/{foreign}/unreconciled-payments");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, byCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, ledger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, statement.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, send.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unreconciled.StatusCode);
    }

    private static async Task<List<HttpResponseMessage>> SendAllAsync(HttpClient client, Guid id)
    {
        List<HttpResponseMessage> responses = [];
        foreach (var path in ReadPaths)
        {
            responses.Add(await client.GetAtAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal)));
        }

        foreach (var path in WritePaths)
        {
            responses.Add(await client.PostAsJsonAsync(Root + path.Replace("{id}", id.ToString(), StringComparison.Ordinal), new { }));
        }

        responses.Add(await client.GetAtAsync($"{LedgerRoot}/{id}/statement"));
        responses.Add(await client.GetAtAsync($"{LedgerRoot}/{id}/aging"));
        return responses;
    }
}
""")
print("integ done")
