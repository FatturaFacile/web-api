// <copyright file="BankingPostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankingPostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task MarkPaid_PostsTheSupplierPaymentWhenTheDefaultBankAccountIsLinked()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPostMarkPaid");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "BP-1", ExchangeRate = 1m, Posted = true });

        using var response = await client.PostAtAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id}/mark-paid");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.SupplierPaymentSource));
        Assert.Equal(-122m, await factory.NetDebitAsync(accounts["bank"]));
        Assert.Equal(122m, await factory.NetDebitAsync(accounts[PostingAccountRoles.Payables]));
    }

    [Fact]
    public async Task MarkPaid_PostsNothingForADocumentThatIsNotInTheLedger()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPostUnlinked");
        _ = await factory.AddBankAccountAsync(world.Tenant, ledgerAccountId: null);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "BP-2", ExchangeRate = 1m });

        using var response = await client.PostAtAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id}/mark-paid");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, await factory.CountEntriesAsync(world.Tenant, JournalTypes.SupplierPaymentSource));
    }

    [Fact]
    public async Task MarkPaid_UsesTheStandardBankAccountWhenNoBankAccountIsLinked()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPostStandard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "BP-4", ExchangeRate = 1m, Posted = true });

        using var response = await client.PostAtAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id}/mark-paid");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.SupplierPaymentSource));
    }

    [Fact]
    public async Task PaymentImport_PostsTheReceiptToTheBankLedgerAccount()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPostImport");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);

        _ = await client.ImportAsync(CamtEntry.Credit(122m, "Payment " + invoice.GetProperty("invoice_number").GetString()));

        Assert.Equal(122m, await factory.NetDebitAsync(accounts["bank"]));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.CustomerPaymentSource));
    }

    [Fact]
    public async Task StatementDebit_PaysTheSupplierInvoiceAndUnmatchReversesIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("BankPostDebit");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "BP-3", ExchangeRate = 1m, Posted = true });

        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Debit(122m, "Transfer BP-3")));
        var line = statement.GetProperty("lines").EnumerateArray().Single();
        var afterImport = await factory.NetDebitAsync(accounts["bank"]);
        using var unmatch = await client.PostAtAsync($"{BankingTestSupport.StatementsRoot}/lines/{line.Id()}/unmatch");
        using var shown = await client.GetAtAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id}");

        Assert.Equal(("passive_invoice", invoice.Id.ToString()), (line.GetProperty("reconciliation_type").GetString(), line.GetProperty("matched_document_id").GetString()));
        Assert.Equal(-122m, afterImport);
        Assert.Equal(HttpStatusCode.OK, unmatch.StatusCode);
        Assert.Equal(0m, await factory.NetDebitAsync(accounts["bank"]));
        Assert.Equal("unpaid", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("payment_status").GetString());
    }
}
