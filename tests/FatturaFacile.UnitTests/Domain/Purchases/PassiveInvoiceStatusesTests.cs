// <copyright file="PassiveInvoiceStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PassiveInvoiceStatusesTests
{
    [Fact]
    public void PaymentBlocking_ListsTheStatusesThatStopThePayment() =>
        Assert.Equal(["pending", "in_approval", "rejected", "match_blocked"], PassiveInvoiceStatuses.PaymentBlocking);

    [Fact]
    public void DocumentTypes_AreTheFatturaPaCodes() =>
        Assert.Equal(("TD01", "TD04"), (PassiveInvoiceStatuses.InvoiceDocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType));
}
