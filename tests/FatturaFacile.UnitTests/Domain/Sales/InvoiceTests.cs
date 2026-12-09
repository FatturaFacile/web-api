// <copyright file="InvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class InvoiceTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void New_StartsAsAnUnpaidDraftWithDefaults()
    {
        var invoice = Create();

        Assert.Equal(("EUR", InvoiceStatuses.Draft, InvoiceStatuses.Unpaid, 122m), (invoice.Currency, invoice.Status, invoice.PaymentStatus, invoice.ReceivableAmount));
        Assert.False(invoice.IsCreditNote);
        Assert.False(invoice.IsProforma);
    }

    [Theory]
    [InlineData("weird", "EUR")]
    [InlineData(InvoiceTypes.Standard, "EU")]
    public void New_WithInvalidArguments_Throws(string type, string currency) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Invoice(Guid.CreateVersion7(), "N", type, new DateOnly(2026, 1, 1), currency));

    [Fact]
    public void New_WithoutNumberOrType_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Invoice(Guid.CreateVersion7(), " ", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "EUR"));
        Assert.Throws<ArgumentNullException>(() => new Invoice(Guid.CreateVersion7(), "N", null!, new DateOnly(2026, 1, 1), "EUR"));
        Assert.ThrowsAny<ArgumentException>(() => new Invoice(Guid.CreateVersion7(), "N", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), " "));
    }

    [Fact]
    public void Setters_StoreTheirValues()
    {
        var invoice = Create();
        var tenant = Guid.CreateVersion7();
        var term = Guid.CreateVersion7();
        var agreement = Guid.CreateVersion7();
        var ids = Enumerable.Range(0, 5).Select(_ => Guid.CreateVersion7()).ToArray();

        invoice.AssignTenant(tenant);
        invoice.SetDueDate(new DateOnly(2026, 4, 1));
        invoice.SetNotes("n");
        invoice.SetLocale("it-CH");
        invoice.SetFiscalFlags(" ch ", splitPayment: true, reverseCharge: true);
        invoice.SetPaymentDetails(term, "MP05", "30 days");
        invoice.SetExchangeRate(1.5m, "document");
        invoice.SetForeignTrade("DAP", "Zurich", 1m, 2m, agreement, "Origin", dutyExemptionEligible: true);
        invoice.SetSources(ids[0], ids[1], ids[2], ids[3], ids[4]);
        invoice.MarkDeposit();
        invoice.SetNumbering(2026, 7);

        Assert.Equal((tenant, new DateOnly(2026, 4, 1), "n", "it-CH"), (invoice.TenantId, invoice.DueDate, invoice.Notes, invoice.Locale));
        Assert.Equal(("CH", true, true), (invoice.Jurisdiction, invoice.SplitPayment, invoice.ReverseCharge));
        Assert.Equal((term, "MP05", "30 days", 1.5m, "document"), (invoice.PaymentTermId, invoice.PaymentMethod, invoice.PaymentTerms, invoice.ExchangeRate, invoice.ExchangeRateSource));
        Assert.Equal(("DAP", "Zurich", 1m, 2m, agreement, "Origin", true), (invoice.Incoterm, invoice.IncotermPlace, invoice.FreightAmount, invoice.InsuranceAmount, invoice.FreeTradeAgreementId, invoice.OriginDeclarationText, invoice.DutyExemptionEligible));
        Assert.Equal((ids[0], ids[1], ids[2], ids[3], ids[4]), (invoice.QuoteId, invoice.SalesOrderId, invoice.DeliveryNoteId, invoice.ProformaId, invoice.RelatedInvoiceId));
        Assert.Equal((true, 2026, 7), (invoice.IsDeposit, invoice.FiscalYear, invoice.SequentialNumber));
    }

    [Fact]
    public void Setters_RejectInvalidValues()
    {
        var invoice = Create();

        Assert.Throws<ArgumentNullException>(() => invoice.SetFiscalFlags(null!, false, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetFiscalFlags("FR", false, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetExchangeRate(0m, "document"));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetForeignTrade("XXX", null, null, null, null, null, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetForeignTrade(null, null, -1m, null, null, null, false));
        Assert.Throws<ArgumentOutOfRangeException>(() => invoice.SetForeignTrade(null, null, null, -1m, null, null, false));
    }

    [Fact]
    public void AmountDue_ExcludesTheVatUnderSplitPayment()
    {
        var invoice = Create();
        invoice.SetFiscalFlags("IT", splitPayment: true, reverseCharge: false);
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);

        Assert.Equal((100m, 100m, 100m), (invoice.AmountDue, invoice.OutstandingAmount, invoice.ReceivableAmount));
    }

    [Fact]
    public void Issue_PostsTheInvoiceAndRecordsWhoAndWhen()
    {
        var invoice = Create();
        var user = Guid.CreateVersion7();

        invoice.Issue(Now, user);

        Assert.Equal((InvoiceStatuses.Posted, Now, user, InvoiceStatuses.Unpaid), (invoice.Status, invoice.PostedAt, invoice.PostedBy, invoice.PaymentStatus));
    }

    [Fact]
    public void Issue_ACreditNote_IsSettledAsPaid()
    {
        var invoice = Create(InvoiceTypes.CreditNote);

        invoice.Issue(Now, by: null);

        Assert.Equal((InvoiceStatuses.Paid, 122m, 0m), (invoice.PaymentStatus, invoice.TotalPaid, invoice.ReceivableAmount));
    }

    [Fact]
    public void Issue_AProforma_Throws() =>
        Assert.Throws<BusinessRuleViolationException>(() => Create(InvoiceTypes.Proforma).Issue(Now, by: null));

    [Fact]
    public void ChangeStatus_FollowsTheMachine()
    {
        var invoice = Create();

        invoice.ChangeStatus(InvoiceStatuses.Approved);
        invoice.ChangeStatus(InvoiceStatuses.Posted);

        Assert.Equal(InvoiceStatuses.Posted, invoice.Status);
        Assert.Throws<BusinessRuleViolationException>(() => invoice.ChangeStatus(InvoiceStatuses.Draft));
        Assert.Throws<ArgumentNullException>(() => invoice.ChangeStatus(null!));
    }

    [Theory]
    [InlineData(0, InvoiceStatuses.Unpaid)]
    [InlineData(-1, InvoiceStatuses.Unpaid)]
    [InlineData(50, InvoiceStatuses.PartiallyPaid)]
    [InlineData(122, InvoiceStatuses.Paid)]
    [InlineData(130, InvoiceStatuses.Paid)]
    public void ApplyCollected_DerivesThePaymentStatus(int collected, string expected)
    {
        var invoice = Create();

        invoice.ApplyCollected(collected);

        Assert.Equal((expected, collected), (invoice.PaymentStatus, invoice.TotalPaid));
    }

    [Fact]
    public void LinkJournalEntry_KeepsTheEntryThatBookedTheIssue()
    {
        var invoice = Create();
        var entry = Guid.NewGuid();

        invoice.LinkJournalEntry(entry);
        Assert.Equal(entry, invoice.JournalEntryId);

        invoice.LinkJournalEntry(null);
        Assert.Null(invoice.JournalEntryId);
    }

    [Fact]
    public void SetPublicAdministrationReference_StoresTheOrderReferenceAndTheCodes()
    {
        var invoice = Create();

        invoice.SetPublicAdministrationReference("order", "MIEE12345A", new DateOnly(2026, 6, 15), "CUP0000000000001", "ABCDE12345");

        Assert.Equal(("order", "MIEE12345A", new DateOnly(2026, 6, 15)), (invoice.PaReferenceBlock, invoice.PaReferenceId, invoice.PaReferenceDate));
        Assert.Equal(("CUP0000000000001", "ABCDE12345"), (invoice.PaCup, invoice.PaCig));

        invoice.SetPublicAdministrationReference(null, " ", null, null, null);

        Assert.Null(invoice.PaReferenceBlock);
        Assert.Null(invoice.PaReferenceId);
        Assert.Null(invoice.PaReferenceDate);
        Assert.Null(invoice.PaCup);
        Assert.Null(invoice.PaCig);
        Assert.ThrowsAny<ArgumentException>(() => invoice.SetPublicAdministrationReference(new string('x', 256), null, null, null, null));
    }

    private static Invoice Create(string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.CreateVersion7(), "INV-2026-0001", type, new DateOnly(2026, 3, 1), "eur");
        invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
        return invoice;
    }
}
