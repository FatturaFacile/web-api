// <copyright file="PurchaseReturnCreditNoteTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReturnCreditNoteTests
{
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void AwaitsCreditNote_IsTrueOnlyForACreditRequest()
    {
        var credit = NewReturn();
        credit.Open(credit: true, null, null, null, At);
        var replacement = NewReturn();
        replacement.Open(credit: false, null, null, null, At);

        Assert.True(credit.AwaitsCreditNote);
        Assert.False(replacement.AwaitsCreditNote);
        Assert.False(NewReturn().AwaitsCreditNote);
    }

    [Fact]
    public void RecordCreditNote_CreditsTheReturnWithTheDocumentAndTheReference()
    {
        var purchaseReturn = NewReturn();
        purchaseReturn.Open(credit: true, null, null, null, At);
        var document = Guid.NewGuid();

        purchaseReturn.RecordCreditNote(document, " CN-1 ");

        Assert.Equal((PurchaseReturnStatuses.Credited, (Guid?)document, "CN-1"), (purchaseReturn.Status, purchaseReturn.CreditNotePassiveInvoiceId, purchaseReturn.CreditNoteReference));
        Assert.False(purchaseReturn.AwaitsCreditNote);
    }

    [Fact]
    public void RecordCreditNote_AReferenceAloneIsEnough()
    {
        var purchaseReturn = NewReturn();

        purchaseReturn.RecordCreditNote(null, "CN-2");

        Assert.Equal((PurchaseReturnStatuses.Credited, null, "CN-2"), (purchaseReturn.Status, purchaseReturn.CreditNotePassiveInvoiceId, purchaseReturn.CreditNoteReference));
    }

    [Fact]
    public void RecordCreditNote_BlankReferenceIsNotStored()
    {
        var purchaseReturn = NewReturn();

        purchaseReturn.RecordCreditNote(Guid.NewGuid(), "  ");

        Assert.Null(purchaseReturn.CreditNoteReference);
    }

    [Fact]
    public void RecordCreditNote_RefusesAReferenceBeyondTheLimit() =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => NewReturn().RecordCreditNote(null, new string('r', 256)));

    private static PurchaseReturn NewReturn() => new(Guid.NewGuid(), Guid.NewGuid(), "RTV-1", new DateOnly(2026, 12, 2), Guid.NewGuid());
}
