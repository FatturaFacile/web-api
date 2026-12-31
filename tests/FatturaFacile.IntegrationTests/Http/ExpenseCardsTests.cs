// <copyright file="ExpenseCardsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The corporate cards of expense management over HTTP: statements, imports and reconciliation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ExpenseCardsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ExpenseTestSupport.Root;

    /// <summary>The active cards are listed to managers by holder name; the others have no access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CardAccounts_AreListed_ToManagers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseCardAccounts");
        _ = await factory.SeedCardAsync(world.Tenant, "Zoe Zed", "1111");
        _ = await factory.SeedCardAsync(world.Tenant, "Ada Lovelace", "4242");
        _ = await factory.SeedCardAsync(world.Tenant, "Retired", "9999", active: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await owner.GetAsync(Root + "/card-accounts");
        using var readerResponse = await reader.GetAsync(Root + "/card-accounts");
        using var memberResponse = await member.GetAsync(Root + "/card-accounts");
        using var unauthorized = await anonymous.GetAsync(Root + "/card-accounts");
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Ada Lovelace", "Zoe Zed"], rows.Select(x => x.GetProperty("holder_name").GetString()));
        Assert.Equal("4242", rows[0].GetProperty("card_last4").GetString());
        Assert.Equal("EUR", rows[0].GetProperty("currency").GetString());
        Assert.Equal("Bank", rows[0].GetProperty("issuer").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The statement lines are listed by status and card, latest first and paged; only managers read them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CardTransactions_AreListed_ByStatusAndCard()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseCardTransactions");
        var card = await factory.SeedCardAsync(world.Tenant, "Ada Lovelace", "4242");
        var other = await factory.SeedCardAsync(world.Tenant, "Zoe Zed", "1111");
        var older = await factory.SeedTransactionAsync(world.Tenant, card, 20m, day: "2028-03-01");
        var newer = await factory.SeedTransactionAsync(world.Tenant, card, 30m, day: "2028-03-05");
        _ = await factory.SeedTransactionAsync(world.Tenant, card, 40m, status: "matched", day: "2028-03-03");
        _ = await factory.SeedTransactionAsync(world.Tenant, other, 50m, status: "ignored", day: "2028-03-04");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        var unmatched = await RowsAsync(owner, Root + "/card-transactions");
        var matched = await RowsAsync(owner, Root + "/card-transactions?status=matched");
        var everything = await RowsAsync(owner, Root + "/card-transactions?status=");
        var byCard = await RowsAsync(owner, Root + $"/card-transactions?status=&card_account_id={other}");
        var paged = await (await owner.GetAsync(Root + "/card-transactions?per_page=1&page=2")).ReadJsonAsync();

        Assert.Equal([newer.ToString(), older.ToString()], unmatched.Select(x => x.GetProperty("id").GetString()));
        Assert.Single(matched);
        Assert.Equal(4, everything.Length);
        Assert.Equal("ignored", Assert.Single(byCard).GetProperty("status").GetString());
        var row = unmatched[0];
        Assert.Equal("Ada Lovelace", row.GetProperty("holder_name").GetString());
        Assert.Equal("4242", row.GetProperty("card_last4").GetString());
        Assert.Equal("2028-03-05", row.GetProperty("transaction_date").GetString());
        Assert.Equal(30m, row.GetProperty("amount").AsDecimal());
        Assert.Equal(0m, row.GetProperty("matched_amount").AsDecimal());
        Assert.Equal(30m, row.GetProperty("remaining_amount").AsDecimal());
        Assert.Equal(0, row.GetProperty("matched_lines").GetArrayLength());
        Assert.Equal(2, paged.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(1, paged.GetProperty("data").GetArrayLength());

        using var badStatus = await owner.GetAsync(Root + "/card-transactions?status=bogus");
        using var badCard = await owner.GetAsync(Root + "/card-transactions?card_account_id=nope");
        using var forbidden = await member.GetAsync(Root + "/card-transactions");
        Assert.True((await badStatus.ReadJsonAsync()).HasError("status"));
        Assert.True((await badCard.ReadJsonAsync()).HasError("card_account_id"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A statement is imported once: a line already known by its external identifier is not imported twice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_AddsTheLines_AndSkipsTheKnownOnes()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseCardImport");
        var card = await factory.SeedCardAsync(world.Tenant, "Ada Lovelace", "4242", "CHF");
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var first = await ImportAsync(accountant, card, new object[]
        {
            new { external_id = "tx-1", merchant_name = " Hotel Bellevue ", transaction_date = "2028-03-02", posting_date = "2028-03-03", amount = 120.505m },
            new { external_id = "tx-2", merchant_name = "Taxi", transaction_date = "2028-03-02", amount = 15m, currency = "eur" },
            new { merchant_name = "Cash machine", transaction_date = "2028-03-02", amount = 10m },
            new { external_id = "tx-3", merchant_name = "First", transaction_date = "2028-03-02", amount = 1m },
            new { external_id = "tx-3", merchant_name = "Second", transaction_date = "2028-03-02", amount = 2m },
        });
        var again = await ImportAsync(owner, card, new object[]
        {
            new { external_id = "tx-1", merchant_name = "Hotel Bellevue", transaction_date = "2028-03-02", amount = 120.51m },
            new { external_id = "tx-4", merchant_name = "Train", transaction_date = "2028-03-04", amount = 30m },
        });

        Assert.Equal(5, first.Length);
        Assert.Equal("Hotel Bellevue", first[0].GetProperty("merchant_name").GetString());
        Assert.Equal(120.51m, first[0].GetProperty("amount").AsDecimal());
        Assert.Equal("2028-03-03", first[0].GetProperty("posting_date").GetString());
        Assert.Equal("CHF", first[0].GetProperty("currency").GetString());
        Assert.Equal("EUR", first[1].GetProperty("currency").GetString());
        Assert.Equal("unmatched", first[0].GetProperty("status").GetString());
        Assert.Equal("4242", first[0].GetProperty("card_last4").GetString());
        Assert.Equal(first[3].GetProperty("id").GetString(), first[4].GetProperty("id").GetString());
        Assert.Equal(first[0].GetProperty("id").GetString(), again[0].GetProperty("id").GetString());
        Assert.NotEqual(first[0].GetProperty("id").GetString(), again[1].GetProperty("id").GetString());
        Assert.Equal(5, await factory.TransactionCountAsync(card));

        using var missing = await accountant.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = Guid.NewGuid(), transactions = new[] { new { merchant_name = "x", transaction_date = "2028-03-02", amount = 1 } } });
        using var empty = await accountant.PostAsJsonAsync(Root + "/card-transactions/import", new { });
        using var broken = await accountant.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = card, transactions = new object[] { new { merchant_name = string.Empty, amount = 0, currency = "EU" } } });
        using var wrongTypes = await accountant.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = "x", transactions = new object[] { new { merchant_name = "x", transaction_date = "soon", amount = "much" } } });
        using var notArray = await accountant.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = card, transactions = "none" });
        using var byMember = await member.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = card, transactions = new[] { new { merchant_name = "x", transaction_date = "2028-03-02", amount = 1 } } });
        using var byReader = await reader.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = card, transactions = new[] { new { merchant_name = "x", transaction_date = "2028-03-02", amount = 1 } } });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await broken.ReadJsonAsync();
        foreach (var key in new[] { "transactions.0.merchant_name", "transactions.0.transaction_date", "transactions.0.amount", "transactions.0.currency" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>Expense lines are matched to a statement line in full or in part, and the report and the history follow.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reconcile_MatchesTheLines_AndUpdatesTheReport()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReconcileMatch");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var card = await factory.SeedCardAsync(world.Tenant);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var full = await factory.SeedTransactionAsync(world.Tenant, card, 50m);
        var split = await factory.SeedTransactionAsync(world.Tenant, card, 100m);
        var single = await factory.SeedLineAsync(world.Tenant, report, 50m);
        var partA = await factory.SeedLineAsync(world.Tenant, report, 60m, merchant: "Bar A");
        var partB = await factory.SeedLineAsync(world.Tenant, report, 40m, merchant: "Bar B");
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);

        var matched = await ReconcileAsync(accountant, full, new { action = "match", matches = new[] { new { expense_line_id = single } } });
        var partial = await ReconcileAsync(accountant, split, new { action = "match", matches = new[] { new { expense_line_id = partA, amount = 60 } } });
        var completed = await ReconcileAsync(accountant, split, new { action = "match", matches = new[] { new { expense_line_id = partB } } });

        Assert.Equal("matched", matched.GetProperty("status").GetString());
        Assert.Equal(50m, matched.GetProperty("matched_amount").AsDecimal());
        Assert.Equal(0m, matched.GetProperty("remaining_amount").AsDecimal());
        var linked = Assert.Single(matched.GetProperty("matched_lines").EnumerateArray());
        Assert.Equal(single.ToString(), linked.GetProperty("id").GetString());
        Assert.Equal(report.ToString(), linked.GetProperty("expense_report_id").GetString());
        Assert.Equal("ER-2028-0001", linked.GetProperty("report_number").GetString());
        Assert.Equal(50m, linked.GetProperty("amount").AsDecimal());
        Assert.Equal("unmatched", partial.GetProperty("status").GetString());
        Assert.Equal(60m, partial.GetProperty("matched_amount").AsDecimal());
        Assert.Equal(40m, partial.GetProperty("remaining_amount").AsDecimal());
        Assert.Equal("matched", completed.GetProperty("status").GetString());
        Assert.Equal(2, completed.GetProperty("matched_lines").GetArrayLength());

        var line = await factory.LineAsync(single);
        Assert.Equal("corporate_card", line.PaymentMethod);
        Assert.Equal(full, line.CorporateCardTransactionId);
        Assert.False(line.IsReimbursable);
        Assert.True(line.IsTraceablePayment);
        Assert.Contains("receipt_required", line.PolicyViolationsJson, StringComparison.Ordinal);
        var stored = await factory.ReportAsync(report);
        Assert.Equal(150m, stored.TotalAmount);
        Assert.Equal(0m, stored.ReimbursableAmount);
        Assert.Equal(150m, stored.NonReimbursableAmount);
        Assert.Equal(3, await factory.AuditCountAsync(report, "card_matched"));
    }

    /// <summary>A match is refused when it would break a rule: amount, currency, owner of the line, status of the report, line or action.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reconcile_RefusesWhatBreaksTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReconcileRefuse");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var card = await factory.SeedCardAsync(world.Tenant);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var swiss = await factory.SeedReportAsync(world.Tenant, memberId, currency: "CHF", number: "ER-2028-0002");
        var locked = await factory.SeedReportAsync(world.Tenant, memberId, "submitted", number: "ER-2028-0003");
        var transaction = await factory.SeedTransactionAsync(world.Tenant, card, 50m);
        var taken = await factory.SeedTransactionAsync(world.Tenant, card, 50m);
        var line = await factory.SeedLineAsync(world.Tenant, report, 50m);
        var bigLine = await factory.SeedLineAsync(world.Tenant, report, 80m, merchant: "Big");
        var chfLine = await factory.SeedLineAsync(world.Tenant, swiss, 50m, merchant: "Franc");
        var lockedLine = await factory.SeedLineAsync(world.Tenant, locked, 50m, merchant: "Locked");
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await ReconcileAsync(accountant, taken, new { action = "match", matches = new[] { new { expense_line_id = line } } });

        using var exceeds = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = bigLine } } });
        using var currency = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = chfLine } } });
        using var alreadyMatched = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = line } } });
        using var notEditable = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = lockedLine } } });
        using var unknownLine = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = Guid.NewGuid() } } });
        using var noMatches = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = Array.Empty<object>() });
        using var missingMatches = await ReconcileRawAsync(accountant, transaction, new { action = "match" });
        using var badAction = await ReconcileRawAsync(accountant, transaction, new { action = "bogus" });
        using var noAction = await ReconcileRawAsync(accountant, transaction, new { });
        using var badLine = await ReconcileRawAsync(accountant, transaction, new { action = "match", matches = new object[] { new { amount = 0 } } });
        using var wrongTypes = await ReconcileRawAsync(accountant, transaction, new { action = 3, matches = "x" });
        using var unknownTransaction = await accountant.PostAsJsonAsync($"{Root}/card-transactions/{Guid.NewGuid()}/reconcile", new { action = "ignore" });
        using var byMember = await ReconcileRawAsync(member, transaction, new { action = "ignore" });
        using var byReader = await ReconcileRawAsync(reader, transaction, new { action = "ignore" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, exceeds.StatusCode);
        var exceedsBody = await exceeds.ReadJsonAsync();
        Assert.True(exceedsBody.HasError("matches"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, currency.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, alreadyMatched.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notEditable.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLine.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMatches.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingMatches.StatusCode);
        Assert.True((await missingMatches.ReadJsonAsync()).HasError("matches"));
        Assert.True((await badAction.ReadJsonAsync()).HasError("action"));
        Assert.True((await noAction.ReadJsonAsync()).HasError("action"));
        var badLineErrors = await badLine.ReadJsonAsync();
        Assert.True(badLineErrors.HasError("matches.0.expense_line_id"));
        Assert.True(badLineErrors.HasError("matches.0.amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTransaction.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Null((await factory.LineAsync(bigLine)).CorporateCardTransactionId);
    }

    /// <summary>A matched statement line is released, a line without expense is ignored or disputed, and a matched or ignored line refuses the wrong moves.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reconcile_Unmatches_Ignores_AndDisputes()
    {
        var world = await factory.SeedPurchasesWorldAsync("ExpenseReconcileMark");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        var card = await factory.SeedCardAsync(world.Tenant);
        var report = await factory.SeedReportAsync(world.Tenant, memberId, number: "ER-2028-0001");
        var locked = await factory.SeedReportAsync(world.Tenant, memberId, "draft", number: "ER-2028-0002");
        var transaction = await factory.SeedTransactionAsync(world.Tenant, card, 50m);
        var toIgnore = await factory.SeedTransactionAsync(world.Tenant, card, 10m);
        var toDispute = await factory.SeedTransactionAsync(world.Tenant, card, 10m);
        var empty = await factory.SeedTransactionAsync(world.Tenant, card, 10m);
        var line = await factory.SeedLineAsync(world.Tenant, report, 50m);
        var other = await factory.SeedLineAsync(world.Tenant, locked, 10m, merchant: "Other");
        using var accountant = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        _ = await ReconcileAsync(accountant, transaction, new { action = "match", matches = new[] { new { expense_line_id = line } } });

        using var ignoreMatched = await ReconcileRawAsync(accountant, transaction, new { action = "ignore" });
        var released = await ReconcileAsync(accountant, transaction, new { action = "unmatch" });
        var nothing = await ReconcileAsync(accountant, empty, new { action = "unmatch" });
        var ignored = await ReconcileAsync(accountant, toIgnore, new { action = "ignore" });
        var disputed = await ReconcileAsync(accountant, toDispute, new { action = "dispute" });
        using var matchIgnored = await ReconcileRawAsync(accountant, toIgnore, new { action = "match", matches = new[] { new { expense_line_id = other } } });
        using var matchDisputed = await ReconcileRawAsync(accountant, toDispute, new { action = "match", matches = new[] { new { expense_line_id = other } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, ignoreMatched.StatusCode);
        Assert.Equal("unmatched", released.GetProperty("status").GetString());
        Assert.Equal(0m, released.GetProperty("matched_amount").AsDecimal());
        Assert.Equal(0, released.GetProperty("matched_lines").GetArrayLength());
        Assert.Equal("unmatched", nothing.GetProperty("status").GetString());
        Assert.Equal("ignored", ignored.GetProperty("status").GetString());
        Assert.Equal("disputed", disputed.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, matchIgnored.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, matchDisputed.StatusCode);
        var freed = await factory.LineAsync(line);
        Assert.Equal("employee_out_of_pocket", freed.PaymentMethod);
        Assert.Null(freed.CorporateCardTransactionId);
        Assert.True(freed.IsReimbursable);
        Assert.Equal(1, await factory.AuditCountAsync(report, "card_unmatched"));
        Assert.Equal(50m, (await factory.ReportAsync(report)).ReimbursableAmount);
    }

    private static async Task<JsonElement[]> RowsAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private static async Task<JsonElement[]> ImportAsync(HttpClient client, Guid card, object[] rows)
    {
        using var response = await client.PostAsJsonAsync(Root + "/card-transactions/import", new { card_account_id = card, transactions = rows });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()];
    }

    private static Task<HttpResponseMessage> ReconcileRawAsync(HttpClient client, Guid transaction, object body) =>
        client.PostAsJsonAsync($"{Root}/card-transactions/{transaction}/reconcile", body);

    private static async Task<JsonElement> ReconcileAsync(HttpClient client, Guid transaction, object body)
    {
        using var response = await ReconcileRawAsync(client, transaction, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
