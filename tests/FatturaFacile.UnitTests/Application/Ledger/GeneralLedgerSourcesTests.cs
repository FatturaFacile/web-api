// <copyright file="GeneralLedgerSourcesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GeneralLedgerSourcesTests
{
    [Fact]
    public void Values_ListsEveryFilter() =>
        Assert.Equal(["all", "invoices", "payments", "banking"], GeneralLedgerSources.Values);

    [Theory]
    [InlineData(null)]
    [InlineData(GeneralLedgerSources.All)]
    [InlineData("anything")]
    public void TypesOf_EveryJournalIsNotRestricted(string? source) =>
        Assert.Null(GeneralLedgerSources.TypesOf(source));

    [Fact]
    public void TypesOf_InvoicesAreTheSalesAndPurchaseDocuments() =>
        Assert.Equal(["sales_invoice", "credit_note", "vendor_invoice", "vendor_credit_note", "vendor_invoice_reclassification"], GeneralLedgerSources.TypesOf(GeneralLedgerSources.Invoices));

    [Fact]
    public void TypesOf_PaymentsAreTheReceiptsAndThePayments() =>
        Assert.Equal(["customer_payment", "supplier_payment", "vat_settlement_payment", "withholding_settlement_payment"], GeneralLedgerSources.TypesOf(GeneralLedgerSources.Payments));

    [Fact]
    public void TypesOf_BankingIsTheBankStatementTypes() =>
        Assert.Equal(["bank_statement", "bank_transaction"], GeneralLedgerSources.TypesOf(GeneralLedgerSources.Banking));
}
