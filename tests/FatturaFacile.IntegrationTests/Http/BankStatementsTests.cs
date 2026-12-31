// <copyright file="BankStatementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankStatementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = BankingTestSupport.StatementsRoot;

    [Fact]
    public async Task Import_StoresTheStatementAndReconcilesTheCreditThatNamesAnInvoice()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImport");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()), CamtEntry.Debit(10m, "Bank charges"));

        using var response = await client.UploadStatementAsync(Root + "/import", xml);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(("camt053", BankingTestSupport.Iban, 2, "partially_reconciled", 1), (data.GetProperty("source_format").GetString(), data.GetProperty("account_iban").GetString(), data.GetProperty("total_entries").GetInt32(), data.GetProperty("status").GetString(), data.GetProperty("reconciled_entries").GetInt32()));
        Assert.Equal((122m, 10m), (data.GetProperty("total_credits").AsDecimal(), data.GetProperty("total_debits").AsDecimal()));
        Assert.Equal("paid", paid.GetProperty("payment_status").GetString());
        Assert.Equal(122m, await factory.NetDebitAsync(accounts["bank"]));
    }

    [Fact]
    public async Task Import_WithAutoReconcileOff_LeavesTheLinesOpen()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImportOff");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()));

        var data = await client.ImportStatementAsync(xml, "false");
        var unpaid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(("draft", 0), (data.GetProperty("status").GetString(), data.GetProperty("reconciled_entries").GetInt32()));
        Assert.Equal("unpaid", unpaid.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task Import_OfTheSameFileTwice_IsRejected()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImportTwice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "x"));

        _ = await client.ImportStatementAsync(xml);
        using var second = await client.UploadStatementAsync(Root + "/import", xml);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
    }

    [Fact]
    public async Task Import_OfOverlappingStatements_CountsTheDuplicateLines()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImportOverlap");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var shared = new CamtEntry("CRDT", 10m, "EUR", "x", "REF-SHARED");
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, shared));

        var data = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, shared, CamtEntry.Credit(5m, "y")));

        Assert.Equal((1, 1), (data.GetProperty("total_entries").GetInt32(), data.GetProperty("duplicate_lines").GetInt32()));
    }

    [Theory]
    [InlineData("statement.xml", "<not-xml")]
    [InlineData("statement.xml", "IBAN CBI FLAT FILE")]
    [InlineData("statement.cbi", "IBAN CBI FLAT FILE")]
    [InlineData("statement.pdf", "<a/>")]
    [InlineData("statement.xml", "<Document><Other/></Document>")]
    public async Task Import_OfAnInvalidOrUnsupportedFile_IsRejectedWith422(string fileName, string content)
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImportBad" + Guid.NewGuid().ToString("N")[..6]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.UploadStatementAsync(Root + "/import", content, fileName);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Import_WithoutAFileOrWithABadFlag_IsRejectedWith422()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankImportNoFile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var xml = BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "x"));

        using var none = await client.PostAsync(new Uri(Root + "/import", UriKind.Relative), new MultipartFormDataContent().Readable());
        using var flag = await client.UploadStatementAsync(Root + "/import", xml, autoReconcile: "maybe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.True((await none.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, flag.StatusCode);
        Assert.True((await flag.ReadJsonAsync()).HasError("auto_reconcile"));
    }

    [Fact]
    public async Task Index_ListsTheStatementsWithFiltersAndMeta()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "one")));
        _ = await client.ImportStatementAsync(BankingTestSupport.BuildCamt("CH5604835012345678009", CamtEntry.Credit(20m, "two")));

        using var all = await client.GetAtAsync(Root);
        using var byIban = await client.GetAtAsync(Root + "?iban=ch56 0483 5012 3456 7800 9");
        using var byStatus = await client.GetAtAsync(Root + "?status=reconciled");
        using var byFormat = await client.GetAtAsync(Root + "?source_format=camt053&per_page=1");

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, (await all.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await byIban.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await byStatus.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Single((await byFormat.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Theory]
    [InlineData("?status=bogus", "status")]
    [InlineData("?source_format=mt940", "source_format")]
    public async Task Index_WithAnUnknownFilter_IsRejectedWith422(string query, string field)
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankIndexBad" + field);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + query);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(field));
    }

    [Fact]
    public async Task Show_ReturnsTheStatementWithItsLines_OrNotFound()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(10m, "one")));

        using var found = await client.GetAtAsync($"{Root}/{statement.Id()}");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var data = (await found.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal(statement.Id(), data.Id());
        Assert.Single(data.GetProperty("lines").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Reconcile_BooksTheLinesThatNowMatch_OrNotFound()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankReconcile");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString())), "false");

        using var response = await client.PostAtAsync($"{Root}/{statement.Id()}/reconcile");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.CreateVersion7()}/reconcile");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("reconciled", 1), (data.GetProperty("status").GetString(), data.GetProperty("reconciled_entries").GetInt32()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Categorize_FilesTheLineAndPostsTheEntry()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankCategorize");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Debit(12m, "Monthly fee")));

        using var response = await client.PostAtAsync($"{Root}/lines/{statement.StatementLineId()}/categorize", new { category = "bank_fee", ledger_account_code = "6100", notes = "fee" });
        var line = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((true, "category", "bank_fee", "6100"), (line.GetProperty("reconciled").GetBoolean(), line.GetProperty("reconciliation_type").GetString(), line.GetProperty("reconciliation_category").GetString(), line.GetProperty("ledger_account_code").GetString()));
        Assert.NotEqual(System.Text.Json.JsonValueKind.Null, line.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(-12m, await factory.NetDebitAsync(accounts["bank"]));
    }

    [Fact]
    public async Task Categorize_RejectsBadInput_UnknownLinesAndReconciledLines()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankCategorizeBad");
        _ = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Debit(12m, "Monthly fee")));
        var path = $"{Root}/lines/{statement.StatementLineId()}/categorize";

        using var noCategory = await client.PostAtAsync(path, new { });
        using var badCategory = await client.PostAtAsync(path, new { category = "invoice" });
        using var badCode = await client.PostAtAsync(path, new { category = "tax", ledger_account_code = "9999" });
        using var missing = await client.PostAtAsync($"{Root}/lines/{Guid.CreateVersion7()}/categorize", new { category = "tax" });
        using var done = await client.PostAtAsync(path, new { category = "tax" });
        using var again = await client.PostAtAsync(path, new { category = "tax" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCategory.StatusCode);
        Assert.True((await noCategory.ReadJsonAsync()).HasError("category"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCategory.StatusCode);
        Assert.True((await badCode.ReadJsonAsync()).HasError("ledger_account_code"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task ManualMatch_PaysTheInvoiceWithTheChosenHandling()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankManualMatch");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(100m, "unrelated")));

        using var response = await client.PostAtAsync($"{Root}/lines/{statement.StatementLineId()}/manual-match", new { invoice_id = invoice.Id(), difference_handling = "write_off" });
        var line = (await response.ReadJsonAsync()).GetProperty("data");
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("invoice", invoice.Id(), 100m), (line.GetProperty("reconciliation_type").GetString(), line.GetProperty("matched_document_id").GetString(), line.GetProperty("reconciled_amount").AsDecimal()));
        Assert.Equal("paid", paid.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task ManualMatch_RejectsAnExcessWithoutHandlingBadInputAndUnknownRows()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankManualMatchBad");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(500m, "unrelated"), CamtEntry.Debit(5m, "out")));
        var credit = $"{Root}/lines/{statement.StatementLineId()}/manual-match";

        using var excess = await client.PostAtAsync(credit, new { invoice_id = invoice.Id() });
        using var noInvoice = await client.PostAtAsync(credit, new { });
        using var unknownInvoice = await client.PostAtAsync(credit, new { invoice_id = Guid.CreateVersion7() });
        using var badHandling = await client.PostAtAsync(credit, new { invoice_id = invoice.Id(), difference_handling = "round" });
        using var wrongDirection = await client.PostAtAsync($"{Root}/lines/{statement.StatementLineId(1)}/manual-match", new { invoice_id = invoice.Id() });
        using var missing = await client.PostAtAsync($"{Root}/lines/{Guid.CreateVersion7()}/manual-match", new { invoice_id = invoice.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, excess.StatusCode);
        Assert.True((await noInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.True((await badHandling.ReadJsonAsync()).HasError("difference_handling"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongDirection.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Unmatch_ReopensTheLineAndRestoresTheInvoice_OrNotFound()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankUnmatch");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString())));

        using var response = await client.PostAtAsync($"{Root}/lines/{statement.StatementLineId()}/unmatch");
        using var missing = await client.PostAtAsync($"{Root}/lines/{Guid.CreateVersion7()}/unmatch");
        var line = (await response.ReadJsonAsync()).GetProperty("data");
        var reopened = await client.GetInvoiceAsync(invoice.Id());
        var shown = (await (await client.GetAtAsync($"{Root}/{statement.Id()}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(line.GetProperty("reconciled").GetBoolean());
        Assert.Equal("unpaid", reopened.GetProperty("payment_status").GetString());
        Assert.Equal("draft", shown.GetProperty("status").GetString());
        Assert.Equal(0m, await factory.NetDebitAsync(accounts["bank"]));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
