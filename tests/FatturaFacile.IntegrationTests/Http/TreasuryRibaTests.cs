// <copyright file="TreasuryRibaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The Ri.Ba. collections: the batch and its receipts, the approval through the payment batch routes, the CBI flat file, the outcome of
/// each receipt (paid, unpaid with the commission of the bank), the portfolio and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryRibaTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Riba = "/api/v1/treasury/riba";
    private const string Batches = "/api/v1/treasury/payment-batches";
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string BankIban = "IT60X0542811101000000123456";
    private const string CustomerIban = "IT28W8000000292100645211208";

    private static DateOnly Now => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Create_StoresTheBatchAndItsReceipts_AndTheListsShowAndFilterThem()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaCreate");
        await factory.SetCompanyTaxIdsAsync(world.Tenant, "IT01234567890", null);
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "RB-1", Now.AddDays(-20), Now.AddDays(10), 122m);
        var second = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "RB-2", Now.AddDays(-20), Now.AddDays(10), 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);

        using var created = await client.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "ab123",
            batch_reference = "RB-REF-1",
            receipts = new[] { new { invoice_id = invoice, due_date = Now.AddDays(10).Day() } },
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var batchId = data.GetProperty("payment_batch_id").GetString()!;
        var receipt = data.GetProperty("receipts")[0];

        using var partial = await client.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "CD456",
            receipts = new[] { new { invoice_id = second, due_date = Now.AddDays(12).Day(), amount = 40m, debtor_abi = "11111", debtor_cab = "22222" } },
        });
        using var rest = await client.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "CD456",
            receipts = new[] { new { invoice_id = second, due_date = Now.AddDays(12).Day() } },
        });
        using var tooMuch = await client.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "CD456",
            receipts = new[] { new { invoice_id = second, due_date = Now.AddDays(12).Day(), amount = 1m } },
        });
        var partialData = (await partial.ReadJsonAsync()).GetProperty("data");
        var restData = (await rest.ReadJsonAsync()).GetProperty("data");

        using var shown = await client.GetAtAsync($"{Riba}/batches/{batchId}");
        using var list = await client.GetAtAsync(Riba + "/batches");
        using var drafts = await client.GetAtAsync($"{Riba}/batches?status=draft&bank_account_id={bank}");
        using var exported = await client.GetAtAsync(Riba + "/batches?status=exported");
        using var values = await client.GetAtAsync(Riba + "/batches?grid_values=status");
        using var badBank = await client.GetAtAsync(Riba + "/batches?bank_account_id=nope");
        using var badStatus = await client.GetAtAsync(Riba + "/batches?status=" + new string('s', 31));
        using var unknown = await client.GetAtAsync($"{Riba}/batches/{Guid.NewGuid()}");
        using var noFile = await client.GetAtAsync($"{Riba}/batches/{batchId}/file");
        using var noFileUnknown = await client.GetAtAsync($"{Riba}/batches/{Guid.NewGuid()}/file");
        using var asBatch = await client.GetAtAsync($"{Batches}/{batchId}");
        using var portfolio = await client.GetAtAsync(Riba + "/portfolio");
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        var paymentBatch = (await asBatch.ReadJsonAsync()).GetProperty("data");
        var totals = (await portfolio.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("AB123", data.GetProperty("sia_code").GetString());
        Assert.Equal(("pending", 1, 122m, "20121"), (receipt.GetProperty("status").GetString(), receipt.GetProperty("receipt_number").GetInt32(), receipt.GetProperty("amount").AsDecimal(), receipt.GetProperty("debtor_postal_code").GetString()));
        Assert.Equal(("Acme Srl", "RSSMRA80A01H501U", "Via Roma 10", "Milano MI", "80000", "00292"), (
            receipt.GetProperty("debtor_name").GetString(),
            receipt.GetProperty("debtor_tax_code").GetString(),
            receipt.GetProperty("debtor_address").GetString(),
            receipt.GetProperty("debtor_city").GetString(),
            receipt.GetProperty("debtor_abi").GetString(),
            receipt.GetProperty("debtor_cab").GetString()));
        Assert.Equal(HttpStatusCode.Created, partial.StatusCode);
        Assert.Equal(("11111", "22222", 40m), (partialData.GetProperty("receipts")[0].GetProperty("debtor_abi").GetString(), partialData.GetProperty("receipts")[0].GetProperty("debtor_cab").GetString(), partialData.GetProperty("receipts")[0].GetProperty("amount").AsDecimal()));
        Assert.Equal(60m, restData.GetProperty("receipts")[0].GetProperty("amount").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(("riba", "draft", 1, 122m, "EUR", "cbi_riba"), (
            shownData.GetProperty("payment_batch").GetProperty("payment_method").GetString(),
            shownData.GetProperty("payment_batch").GetProperty("status").GetString(),
            shownData.GetProperty("payment_batch").GetProperty("item_count").GetInt32(),
            shownData.GetProperty("payment_batch").GetProperty("total_amount").AsDecimal(),
            shownData.GetProperty("payment_batch").GetProperty("currency").GetString(),
            shownData.GetProperty("payment_batch").GetProperty("format").GetString()));
        Assert.Equal(3, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(3, (await drafts.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await exported.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badBank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noFileUnknown.StatusCode);
        Assert.Equal(("riba", "customer", "RB-REF-1"), (paymentBatch.GetProperty("payment_method").GetString(), paymentBatch.GetProperty("lines")[0].GetProperty("recipient_type").GetString(), paymentBatch.GetProperty("batch_reference").GetString()));
        Assert.Equal(3, totals.GetProperty("by_status").GetProperty("pending").GetProperty("count").GetInt32());
        Assert.Equal(222m, totals.GetProperty("by_status").GetProperty("pending").GetProperty("amount").AsDecimal());
        Assert.Equal(3, totals.GetProperty("open_receipts").GetArrayLength());
    }

    [Fact]
    public async Task Create_RefusesInvalidForms_AndWhatRibaCannotCollect()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaRefuse");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var noAddress = await factory.AddRibaCustomerAsync(world.Tenant, "No Address", CustomerIban, postalCode: null);
        var noTaxCode = await factory.AddRibaCustomerAsync(world.Tenant, "No Tax Code", CustomerIban, fiscalCode: null);
        var noBank = await factory.AddRibaCustomerAsync(world.Tenant, "No Bank", iban: null);
        var foreignBank = await factory.AddRibaCustomerAsync(world.Tenant, "Foreign Bank", "DE89370400440532013000");
        var longPostal = await factory.AddRibaCustomerAsync(world.Tenant, "Long Postal", CustomerIban, postalCode: "SW1A 1AA");
        var due = Now.AddDays(10);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "RF-1", Now, due, 100m);
        var proforma = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "RF-P", Now, due, 100m, InvoiceTypes.Proforma);
        var addressless = await factory.AddCustomerInvoiceAsync(world.Tenant, noAddress, "RF-A", Now, due, 100m);
        var taxless = await factory.AddCustomerInvoiceAsync(world.Tenant, noTaxCode, "RF-T", Now, due, 100m);
        var bankless = await factory.AddCustomerInvoiceAsync(world.Tenant, noBank, "RF-B", Now, due, 100m);
        var foreign = await factory.AddCustomerInvoiceAsync(world.Tenant, foreignBank, "RF-F", Now, due, 100m);
        var postal = await factory.AddCustomerInvoiceAsync(world.Tenant, longPostal, "RF-L", Now, due, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);
        var foreignAccount = await OpenBankAsync(client, "DE89370400440532013000");

        using var empty = await client.PostAsJsonAsync(Riba + "/batches", new { });
        using var invalid = await client.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = Guid.NewGuid(),
            sia_code = "abc",
            batch_reference = new string('r', 21),
            receipts = new object[]
            {
                new { invoice_id = invoice, due_date = due.Day(), amount = 0, debtor_abi = "12" },
                new { invoice_id = invoice, due_date = due.Day(), amount = 100_000_000_000m, debtor_cab = "abcde" },
                new { invoice_id = Guid.NewGuid() },
            },
        });
        using var noReceipts = await client.PostAsJsonAsync(Riba + "/batches", new { bank_account_id = bank, sia_code = "AB123", receipts = Array.Empty<object>() });
        using var wrongTypes = await client.PostAsJsonAsync(Riba + "/batches", new { bank_account_id = 5, sia_code = 5, receipts = new object[] { new { invoice_id = 1, due_date = "soon", amount = "much" } } });
        using var notItalian = await client.PostAsJsonAsync(Riba + "/batches", Body(foreignAccount, invoice));
        using var proformaRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, proforma));
        using var noAddressRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, addressless));
        using var noTaxCodeRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, taxless));
        using var noBankRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, bankless));
        using var foreignRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, foreign));
        using var postalRefused = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, postal));
        using var first = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, invoice, "TAKEN-1"));
        using var taken = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, invoice, "TAKEN-1"));
        using var generated = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, proforma, null, 1m));
        using var overOpen = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, invoice, null, 5m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("bank_account_id", "sia_code", "receipts");
        (await invalid.ReadJsonAsync()).AssertErrors("bank_account_id", "sia_code", "batch_reference", "receipts.0.amount", "receipts.0.debtor_abi", "receipts.1.invoice_id", "receipts.1.amount", "receipts.1.debtor_cab", "receipts.2.invoice_id", "receipts.2.due_date");
        (await noReceipts.ReadJsonAsync()).AssertErrors("receipts");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        foreach (var refused in new[] { notItalian, proformaRefused, noAddressRefused, noTaxCodeRefused, noBankRefused, foreignRefused, postalRefused, taken, generated, overOpen })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        (await notItalian.ReadJsonAsync()).AssertErrors("bank_account_id");
        (await taken.ReadJsonAsync()).AssertErrors("batch_reference");
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    }

    [Fact]
    public async Task Workflow_ExportsTheFlatFile_AndEachReceiptEndsPaidOrUnpaid()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaFlow");
        var bankLedger = await factory.AddLedgerAccountAsync(world.Tenant, "1081", "asset");
        await factory.SetCompanyTaxIdsAsync(world.Tenant, "IT01234567890", null);
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"riba-approver-{Guid.NewGuid():N}@api.test");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Società Ünïcode Srl", CustomerIban);
        var first = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "FL-1", Now.AddDays(-30), Now.AddDays(5), 122m);
        var second = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "FL-2", Now.AddDays(-30), Now.AddDays(5), 80m);
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author, ledger: bankLedger);
        using var created = await author.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "AB123",
            batch_reference = "FLOW-1",
            receipts = new[] { new { invoice_id = first, due_date = Now.AddDays(5).Day() }, new { invoice_id = second, due_date = Now.AddDays(5).Day() } },
        });
        var batch = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("payment_batch_id").GetString()!;
        var receipts = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("receipts").EnumerateArray().Select(r => r.Id()).ToList();

        using var early = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        using var pendingPaid = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[0]}/paid", new { paid_at = Now.Day() });
        using var submitted = await author.PostAsync($"{Batches}/{batch}/submit-approval", content: null);
        using var approved = await approver.PostAsync($"{Batches}/{batch}/approve", content: null);
        using var exported = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        using var exportedAgain = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        using var file = await author.GetAtAsync($"{Riba}/batches/{batch}/file");
        var text = await file.Content.ReadAsStringAsync();
        var records = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var exportData = (await exported.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pendingPaid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal((64, "FLOW-1.txt"), (exportData.GetProperty("file_sha256").GetString()!.Length, exportData.GetProperty("file_name").GetString()));
        Assert.All(exportData.GetProperty("receipts").EnumerateArray(), r => Assert.Equal("presented", r.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exportedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);
        Assert.Equal("text/plain", file.Content.Headers.ContentType?.MediaType);
        Assert.Equal(16, records.Length);
        Assert.All(records, r => Assert.Equal(120, r.Length));
        Assert.StartsWith(" IBAB123054", records[0], StringComparison.Ordinal);
        Assert.StartsWith(" EFAB123054", records[^1], StringComparison.Ordinal);
        Assert.Contains("SOCIETA UNICODE SRL", records[3], StringComparison.Ordinal);

        using var paid = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[0]}/paid", new { paid_at = Now.Day() });
        using var paidAgain = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[0]}/paid", new { paid_at = Now.Day() });
        var (paidTotal, paidStatus) = await factory.CollectedAsync(first);
        var balanceAfterPaid = await BalanceAsync(author, bank);
        using var partlyDone = await author.GetAtAsync($"{Batches}/{batch}");
        using var unpaid = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[1]}/unpaid", new { reason = "Insufficient funds", unpaid_at = Now.Day(), fee = 5.5m });
        var balanceAfterUnpaid = await BalanceAsync(author, bank);
        using var undone = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[0]}/unpaid", new { reason = "Reversed", unpaid_at = Now.Day() });
        using var unpaidAgain = await author.PostAsJsonAsync($"{Riba}/receipts/{receipts[0]}/unpaid", new { reason = "Again", unpaid_at = Now.Day() });
        var (undoneTotal, undoneStatus) = await factory.CollectedAsync(first);
        using var ended = await author.GetAtAsync($"{Batches}/{batch}");
        using var portfolio = await author.GetAtAsync($"{Riba}/portfolio?bank_account_id={bank}");
        var totals = (await portfolio.ReadJsonAsync()).GetProperty("data").GetProperty("by_status");

        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal("paid", (await paid.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, paidAgain.StatusCode);
        Assert.Equal((122m, "paid"), (paidTotal, paidStatus));
        Assert.Equal(122m, balanceAfterPaid);
        Assert.Equal("partially_executed", (await partlyDone.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var unpaidData = (await unpaid.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, unpaid.StatusCode);
        Assert.Equal(("unpaid", 5.5m, "Insufficient funds"), (unpaidData.GetProperty("status").GetString(), unpaidData.GetProperty("unpaid_fee").AsDecimal(), unpaidData.GetProperty("unpaid_reason").GetString()));
        Assert.Equal(116.5m, balanceAfterUnpaid);
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryRibaUnpaidFeeSource));
        Assert.Equal(HttpStatusCode.OK, undone.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unpaidAgain.StatusCode);
        Assert.Equal((0m, "unpaid"), (undoneTotal, undoneStatus));
        Assert.Equal(-5.5m, await BalanceAsync(author, bank));
        Assert.Equal("rejected", (await ended.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal((2, 202m), (totals.GetProperty("unpaid").GetProperty("count").GetInt32(), totals.GetProperty("unpaid").GetProperty("amount").AsDecimal()));
    }

    [Fact]
    public async Task Outcome_RefusesInvalidForms_AndReceiptsThatCannotChangeStatus()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaOutcome");
        await factory.SetCompanyTaxIdsAsync(world.Tenant, null, "RSSMRA80A01H501U");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"outcome-approver-{Guid.NewGuid():N}@api.test");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "OC-1", Now.AddDays(-30), Now.AddDays(-2), 100m);
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var (batch, receipt) = await CreateAsync(author, bank, invoice, Now.AddDays(-1));

        using var pendingUnpaid = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/unpaid", new { reason = "Too early", unpaid_at = Now.Day() });
        await ApproveAndExportAsync(author, approver, batch);
        using var empty = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/paid", new { });
        using var wrongType = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/paid", new { paid_at = 5 });
        using var unknownPaid = await author.PostAsJsonAsync($"{Riba}/receipts/{Guid.NewGuid()}/paid", new { paid_at = Now.Day() });
        using var noReason = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/unpaid", new { });
        using var longReason = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/unpaid", new { reason = new string('r', 256), unpaid_at = "x", fee = -1 });
        using var unknownUnpaid = await author.PostAsJsonAsync($"{Riba}/receipts/{Guid.NewGuid()}/unpaid", new { reason = "x", unpaid_at = Now.Day() });
        using var unlinkedFee = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/unpaid", new { reason = "Fee", unpaid_at = Now.Day(), fee = 3m });
        using var portfolio = await author.GetAtAsync(Riba + "/portfolio");
        using var inRange = await author.GetAtAsync($"{Riba}/portfolio?due_from={Now.AddDays(-5).Day()}&due_to={Now.Day()}");
        using var outOfRange = await author.GetAtAsync($"{Riba}/portfolio?due_from={Now.AddDays(5).Day()}");
        using var badRange = await author.GetAtAsync($"{Riba}/portfolio?due_from={Now.Day()}&due_to={Now.AddDays(-5).Day()}");
        using var badDate = await author.GetAtAsync(Riba + "/portfolio?due_from=soon&bank_account_id=nope");
        var open = (await portfolio.ReadJsonAsync()).GetProperty("data").GetProperty("open_receipts")[0];

        Assert.Equal(HttpStatusCode.UnprocessableEntity, pendingUnpaid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("paid_at");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPaid.StatusCode);
        (await noReason.ReadJsonAsync()).AssertErrors("reason", "unpaid_at");
        (await longReason.ReadJsonAsync()).AssertErrors("reason", "unpaid_at", "fee");
        Assert.Equal(HttpStatusCode.NotFound, unknownUnpaid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unlinkedFee.StatusCode);
        Assert.True(open.GetProperty("overdue").GetBoolean());
        Assert.Equal(1, (await inRange.ReadJsonAsync()).GetProperty("data").GetProperty("open_receipts").GetArrayLength());
        Assert.Empty((await outOfRange.ReadJsonAsync()).GetProperty("data").GetProperty("open_receipts").EnumerateArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        (await badDate.ReadJsonAsync()).AssertErrors("due_from", "bank_account_id");
    }

    [Fact]
    public async Task Collection_IsRefusedWhenTheInvoiceWasCollectedElsewhere_AndTheCompanyNeedsATaxCode()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaElsewhere");
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"else-approver-{Guid.NewGuid():N}@api.test");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "EL-1", Now.AddDays(-30), Now.AddDays(2), 100m);
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        var (batch, receipt) = await CreateAsync(author, bank, invoice, Now.AddDays(2));
        await ApproveAsync(author, approver, batch);

        using var noTaxCode = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        await factory.SetCompanyTaxIdsAsync(world.Tenant, "01234567890", null);
        using var exported = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.SingleAsync(ctx.Set<Invoice>().IgnoreQueryFilters(), i => i.Id == invoice);
            stored.ApplyCollected(90m);
            return await ctx.SaveChangesAsync();
        });
        using var above = await author.PostAsJsonAsync($"{Riba}/receipts/{receipt}/paid", new { paid_at = Now.Day() });
        using var creditTransfer = await author.PostAsJsonAsync($"{Batches}/{batch}/confirm", new { bank_reference = "X" });
        using var pain002 = await author.PostAsJsonAsync($"{Batches}/{batch}/pain002", new { xml = "<Document/>" });
        using var cancelled = await author.PostAsJsonAsync($"{Batches}/{batch}/cancel", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTaxCode.StatusCode);
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, above.StatusCode);
        (await above.ReadJsonAsync()).AssertErrors("amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditTransfer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pain002.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
    }

    [Fact]
    public async Task Cancelling_ABatch_FreesTheAmountItCommitted()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaCancel");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var invoice = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "CN-1", Now, Now.AddDays(30), 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bank = await OpenBankAsync(client);
        var (batch, _) = await CreateAsync(client, bank, invoice, Now.AddDays(30));

        using var blocked = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, invoice));
        using var cancelled = await client.PostAsJsonAsync($"{Batches}/{batch}/cancel", new { });
        using var again = await client.PostAsJsonAsync(Riba + "/batches", Body(bank, invoice));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
    }

    [Fact]
    public async Task Reconciliation_MatchesTheCreditsOfAnExportedBatch_AutomaticallyAndByHand()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrRibaMatch");
        await factory.SetCompanyTaxIdsAsync(world.Tenant, "IT01234567890", null);
        var accountant = await factory.AddTreasuryApproverAsync(world.Tenant, $"match-approver-{Guid.NewGuid():N}@api.test");
        var customer = await factory.AddRibaCustomerAsync(world.Tenant, "Acme Srl", CustomerIban);
        var first = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "MT-1", Now.AddDays(-30), Now.AddDays(5), 122m);
        var second = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "MT-2", Now.AddDays(-30), Now.AddDays(5), 80m);
        using var author = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(accountant);
        var bank = await OpenBankAsync(author);
        using var created = await author.PostAsJsonAsync(Riba + "/batches", new
        {
            bank_account_id = bank,
            sia_code = "AB123",
            receipts = new[] { new { invoice_id = first, due_date = Now.AddDays(5).Day() }, new { invoice_id = second, due_date = Now.AddDays(5).Day() } },
        });
        var batch = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("payment_batch_id").GetString()!;
        await ApproveAndExportAsync(author, approver, batch);
        var payments = await factory.PaymentLinesAsync(Guid.Parse(batch));

        using var imported = await author.PostAsJsonAsync("/api/v1/treasury/statements/import", new
        {
            bank_account_id = bank,
            statement_date = Now.Day(),
            lines = new object[]
            {
                new { amount = 122m, customer_reference = payments[0].EndToEndId },
                new { amount = 80m, bank_reference = "MANUAL-1" },
            },
        });
        var statementId = Guid.Parse((await imported.ReadJsonAsync()).GetProperty("data").Id());
        using var reconciled = await author.PostAsJsonAsync("/api/v1/treasury/reconciliations/auto-reconcile", new { bank_statement_id = statementId });
        var reconciliation = (await reconciled.ReadJsonAsync()).GetProperty("data");
        var open = await factory.InGlobalScopeAsync(async ctx =>
            await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.SingleAsync(
                Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.IgnoreQueryFilters(ctx.Set<BankStatementLine>()),
                l => l.BankStatementId == statementId && !l.Reconciled));
        var manual = new
        {
            bank_reconciliation_id = reconciliation.Id(),
            matched_entity_type = ReconciliationMatch.CustomerPayment,
            matched_entity_id = payments[1].Id,
        };

        using var matched = await author.PostAsJsonAsync($"/api/v1/treasury/reconciliations/lines/{open.Id}/match", manual);
        using var matchedAgain = await author.PostAsJsonAsync($"/api/v1/treasury/reconciliations/lines/{open.Id}/match", manual);
        var after = await factory.PaymentLinesAsync(Guid.Parse(batch));

        Assert.Equal(HttpStatusCode.Created, imported.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reconciled.StatusCode);
        Assert.Equal("in_progress", reconciliation.GetProperty("status").GetString());
        Assert.Equal(PaymentLineStatuses.Cleared, after[0].Status);
        Assert.Equal(HttpStatusCode.OK, matched.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, matchedAgain.StatusCode);
    }

    private static object Body(string bank, Guid invoice, string? reference = null, decimal? amount = null) => new
    {
        bank_account_id = bank,
        sia_code = "AB123",
        batch_reference = reference,
        receipts = new[] { new { invoice_id = invoice, due_date = Now.AddDays(10).Day(), amount } },
    };

    private static async Task<string> OpenBankAsync(HttpClient client, string iban = BankIban, Guid? ledger = null)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = "Bank " + iban[..4], iban, currency = "EUR", gl_account_id = ledger });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<decimal> BalanceAsync(HttpClient client, string bank)
    {
        using var response = await client.GetAtAsync($"{Accounts}/{bank}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("current_balance").AsDecimal();
    }

    private static async Task<(string Batch, string Receipt)> CreateAsync(HttpClient client, string bank, Guid invoice, DateOnly due)
    {
        using var response = await client.PostAsJsonAsync(Riba + "/batches", new { bank_account_id = bank, sia_code = "AB123", receipts = new[] { new { invoice_id = invoice, due_date = due.Day() } } });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        return (data.GetProperty("payment_batch_id").GetString()!, data.GetProperty("receipts")[0].Id());
    }

    private static async Task ApproveAsync(HttpClient author, HttpClient approver, string batch)
    {
        using var submitted = await author.PostAsync($"{Batches}/{batch}/submit-approval", content: null);
        using var approved = await approver.PostAsync($"{Batches}/{batch}/approve", content: null);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
    }

    private static async Task ApproveAndExportAsync(HttpClient author, HttpClient approver, string batch)
    {
        await ApproveAsync(author, approver, batch);
        using var exported = await author.PostAsync($"{Riba}/batches/{batch}/export", content: null);
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
    }
}
