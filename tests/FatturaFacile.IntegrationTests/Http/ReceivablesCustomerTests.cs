// <copyright file="ReceivablesCustomerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
        var (client, world, customer) = await factory.SeedReceivablesAsync("RcStatement");
        using var http = client;

        // Without a currency the statement is in the one of the company
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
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
