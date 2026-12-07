// <copyright file="BankReconciliationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankReconciliationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = BankingTestSupport.ReconciliationRoot;

    [Fact]
    public async Task Transactions_DefaultToTheOpenLinesAndHonourTheStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankTransactions");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()), CamtEntry.Debit(10m, "Bank charges")));

        using var open = await client.GetAtAsync(Root + "/transactions");
        using var matched = await client.GetAtAsync(Root + "/transactions?status=matched");
        using var all = await client.GetAtAsync(Root + "/transactions?status=all&per_page=5&page=1");
        using var credit = await client.GetAtAsync(Root + "/transactions?status=all&direction=credit");
        using var search = await client.GetAtAsync(Root + "/transactions?status=all&search=CHARGES");

        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        Assert.Equal(1, (await open.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await matched.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        var allJson = await all.ReadJsonAsync();
        Assert.Equal((2, 5), (allJson.GetProperty("meta").GetProperty("total").GetInt32(), allJson.GetProperty("meta").GetProperty("per_page").GetInt32()));
        Assert.Equal(1, (await credit.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Bank charges", Assert.Single((await search.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("description").GetString());
    }

    [Theory]
    [InlineData("?status=pending", "status")]
    [InlineData("?direction=sideways", "direction")]
    [InlineData("?statement_id=nope", "statement_id")]
    [InlineData("?page=0", "page")]
    [InlineData("?per_page=3", "per_page")]
    public async Task Transactions_WithABadFilter_AreRejectedWith422(string query, string field)
    {
        var world = await factory.SeedPurchasesWorldAsync("BankTransactionsBad" + field);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/transactions" + query);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task Transactions_CanBeNarrowedToAStatement_AndAnUnknownStatementIsRejected()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankTransactionsStatement");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "one")));
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(20m, "two")));

        using var narrowed = await client.GetAtAsync($"{Root}/transactions?statement_id={statement.Id()}");
        using var unknown = await client.GetAtAsync($"{Root}/transactions?statement_id={Guid.CreateVersion7()}");

        Assert.Equal(1, (await narrowed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    [Fact]
    public async Task Exceptions_ListTheOpenLinesWithTheirCode()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankExceptions");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(
            BankingTestSupport.Iban,
            CamtEntry.Credit(500m, "Payment " + invoice.GetProperty("invoice_number").GetString()),
            CamtEntry.Debit(10m, "Unknown")));

        using var all = await client.GetAtAsync(Root + "/exceptions");
        using var mismatch = await client.GetAtAsync(Root + "/exceptions?code=amount_mismatch");
        using var unmatched = await client.GetAtAsync(Root + "/exceptions?code=unmatched&direction=debit");
        var codes = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(row => row.GetProperty("exception_code").GetString()!).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(["amount_mismatch", "unmatched"], codes);
        Assert.Equal(invoice.Id(), Assert.Single((await mismatch.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("exception_candidate_id").GetString());
        Assert.Equal("Unknown", Assert.Single((await unmatched.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("description").GetString());
    }

    [Fact]
    public async Task Exceptions_WithAnUnknownCode_AreRejectedWith422()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankExceptionsBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + "/exceptions?code=other");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("code"));
    }

    [Fact]
    public async Task Match_PaysTheInvoiceOfAWorklistLine()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankWorklistMatch");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "unrelated")));

        using var response = await client.PostAtAsync($"{Root}/transactions/{statement.StatementLineId()}/match", new { invoice_id = invoice.Id() });
        var line = (await response.ReadJsonAsync()).GetProperty("data");
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("invoice", true), (line.GetProperty("reconciliation_type").GetString(), line.GetProperty("reconciled").GetBoolean()));
        Assert.Equal("paid", paid.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task Match_RejectsBadInputAndUnknownRows()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankWorklistMatchBad");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "unrelated")));
        var path = $"{Root}/transactions/{statement.StatementLineId()}/match";

        using var noInvoice = await client.PostAtAsync(path, new { });
        using var unknownInvoice = await client.PostAtAsync(path, new { invoice_id = Guid.CreateVersion7() });
        using var missing = await client.PostAtAsync($"{Root}/transactions/{Guid.CreateVersion7()}/match", new { invoice_id = invoice.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noInvoice.StatusCode);
        Assert.True((await noInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(JsonValueKind.Object, (await noInvoice.ReadJsonAsync()).GetProperty("errors").ValueKind);
    }
}
