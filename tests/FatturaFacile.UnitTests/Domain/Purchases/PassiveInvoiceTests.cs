// <copyright file="PassiveInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PassiveInvoiceTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void New_StartsUnpaidWithTheStoredDefaults()
    {
        var supplier = Guid.NewGuid();

        var invoice = new PassiveInvoice(supplier, " F-1 ", Day);

        Assert.Equal((supplier, "F-1", Day), (invoice.SupplierId, invoice.InvoiceNumber, invoice.Date));
        Assert.Equal(("EUR", "TD01", PassiveInvoiceStatuses.Unpaid, PassiveInvoiceStatuses.ApprovalNotRequired), (invoice.Currency, invoice.DocumentType, invoice.PaymentStatus, invoice.ApprovalStatus));
        Assert.False(invoice.IsReconciled);
        Assert.False(invoice.IsCreditNote);
        Assert.False(invoice.IsPaymentBlocked);
        Assert.Null(invoice.TenantId);
    }

    [Fact]
    public void New_RequiresANumber() =>
        Assert.Throws<ArgumentException>(() => new PassiveInvoice(Guid.NewGuid(), " ", Day));

    [Fact]
    public void SetKind_StoresTheTypeAndUpperCasesTheCurrency()
    {
        var invoice = NewInvoice();

        invoice.SetKind("TD04", "chf");

        Assert.Equal(("TD04", "CHF", true), (invoice.DocumentType, invoice.Currency, invoice.IsCreditNote));
    }

    [Fact]
    public void SetKind_RejectsABlankTypeAndAWrongCurrency()
    {
        var invoice = NewInvoice();

        Assert.Throws<ArgumentException>(() => invoice.SetKind(" ", "EUR"));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetKind("TD01", "EU"));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetKind("TD01", "EURO"));
    }

    [Fact]
    public void SetTerms_StoresTheDueDateAndTheRate()
    {
        var invoice = NewInvoice();

        invoice.SetTerms(Day.AddDays(30), 1.08m);

        Assert.Equal((Day.AddDays(30), 1.08m), (invoice.DueDate, invoice.ExchangeRate));
        invoice.SetTerms(null, null);
        Assert.Null(invoice.DueDate);
        Assert.Null(invoice.ExchangeRate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetTerms_RejectsARateNotGreaterThanZero(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewInvoice().SetTerms(null, rate));

    [Fact]
    public void SetAmounts_DerivesTheAmountDueAndTheOpenAmount()
    {
        var invoice = NewInvoice();

        invoice.SetAmounts(1220m, 1000m, 220m, 20m, 2m, 100m);

        Assert.Equal((1220m, 1000m, 220m, 20m, 2m, 100m), (invoice.TotalAmount, invoice.TotalNet, invoice.TotalTax, invoice.SplitPaymentTaxAmount, invoice.StampDutyAmount, invoice.WithholdingTaxAmount));
        Assert.Equal((1100m, 1100m), (invoice.AmountDue, invoice.OpenAmount));
    }

    [Fact]
    public void SetSource_TrimsTheNamesAndKeepsThePayloads()
    {
        var invoice = NewInvoice();

        invoice.SetSource(" hash ", " file.xml ", "<xml/>", "SPC");

        Assert.Equal(("hash", "file.xml", "<xml/>", "SPC"), (invoice.DocumentHash, invoice.SdiFileName, invoice.XmlPayload, invoice.QrRawPayload));
        invoice.SetSource(" ", null, null, null);
        Assert.Null(invoice.DocumentHash);
        Assert.Null(invoice.SdiFileName);
    }

    [Fact]
    public void SetWithholdingsAndCostAccount_StoreTheValues()
    {
        var invoice = NewInvoice();
        var account = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        invoice.SetWithholdings("[]");
        invoice.SetCostAccount(account, PassiveInvoiceStatuses.CostSourceManual);
        invoice.AssignTenant(tenant);

        Assert.Equal(("[]", account, "manual", tenant), (invoice.Withholdings, invoice.CostAccountId, invoice.CostAccountSource, invoice.TenantId));
        Assert.Throws<ArgumentException>(() => invoice.SetCostAccount(account, " "));
    }

    [Theory]
    [InlineData(0, PassiveInvoiceStatuses.Unpaid, false)]
    [InlineData(-5, PassiveInvoiceStatuses.Unpaid, false)]
    [InlineData(40, PassiveInvoiceStatuses.PartiallyPaid, false)]
    [InlineData(100, PassiveInvoiceStatuses.Paid, true)]
    [InlineData(120, PassiveInvoiceStatuses.Paid, true)]
    public void ApplyPaid_DerivesTheStatusAndTheReconciliation(int paid, string expected, bool reconciled)
    {
        var invoice = NewInvoice();
        invoice.SetAmounts(100m, 100m, 0m, 0m, 0m, 0m);

        invoice.ApplyPaid(paid);

        Assert.Equal((expected, paid, reconciled), (invoice.PaymentStatus, invoice.TotalPaid, invoice.IsReconciled));
    }

    [Fact]
    public void MarkPaid_SetsThePaidStatus()
    {
        var invoice = NewInvoice();

        invoice.MarkPaid();

        Assert.Equal(PassiveInvoiceStatuses.Paid, invoice.PaymentStatus);
    }

    [Fact]
    public void LinkJournalEntry_KeepsTheEntryThatPostedTheDocument()
    {
        var invoice = NewInvoice();
        var entry = Guid.NewGuid();

        invoice.LinkJournalEntry(entry);

        Assert.Equal(entry, invoice.GlJournalEntryId);
    }

    private static PassiveInvoice NewInvoice() => new(Guid.NewGuid(), "F-1", Day);
}
