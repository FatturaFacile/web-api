// <copyright file="PurchaseReceiptInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReceiptInspectionTests
{
    private static readonly DateTime At = new(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void RecordInspection_StaysPendingWhileALineWaits()
    {
        var receipt = NewReceipt();
        var inspector = Guid.NewGuid();

        var status = receipt.RecordInspection([PurchaseReceiptLine.PassedInspection, PurchaseReceiptLine.PendingInspection], inspector, At);

        Assert.Equal((PurchaseReceipt.PendingInspection, null, (Guid?)inspector), (status, receipt.InspectedAt, receipt.InspectedBy));
        Assert.Equal(PurchaseReceipt.PendingInspection, receipt.InspectionStatus);
    }

    [Fact]
    public void RecordInspection_PassesWhenEveryLinePassed()
    {
        var receipt = NewReceipt();
        var inspector = Guid.NewGuid();

        var status = receipt.RecordInspection([PurchaseReceiptLine.PassedInspection, PurchaseReceiptLine.PassedInspection], inspector, At);

        Assert.Equal((PurchaseReceipt.PassedInspection, (DateTime?)At, (Guid?)inspector), (status, receipt.InspectedAt, receipt.InspectedBy));
    }

    [Fact]
    public void RecordInspection_FailsWhenEveryLineFailed()
    {
        var receipt = NewReceipt();

        var status = receipt.RecordInspection([PurchaseReceiptLine.FailedInspection], Guid.NewGuid(), At);

        Assert.Equal((PurchaseReceipt.FailedInspection, (DateTime?)At), (status, receipt.InspectedAt));
    }

    [Theory]
    [InlineData(PurchaseReceiptLine.PassedInspection, PurchaseReceiptLine.FailedInspection)]
    [InlineData(PurchaseReceiptLine.PartialInspection, PurchaseReceiptLine.PartialInspection)]
    [InlineData(PurchaseReceiptLine.PassedInspection, PurchaseReceiptLine.PartialInspection)]
    public void RecordInspection_MixedOutcomesAreConditional(string first, string second)
    {
        var receipt = NewReceipt();

        var status = receipt.RecordInspection([first, second], Guid.NewGuid(), At);

        Assert.Equal((PurchaseReceipt.ConditionalInspection, (DateTime?)At), (status, receipt.InspectedAt));
    }

    [Fact]
    public void RecordInspection_AReceiptWithoutLinesIsConditional()
    {
        var receipt = NewReceipt();

        Assert.Equal(PurchaseReceipt.ConditionalInspection, receipt.RecordInspection([], Guid.NewGuid(), At));
    }

    [Fact]
    public void RecordInspection_RefusesMissingStatuses() =>
        _ = Assert.Throws<ArgumentNullException>(() => NewReceipt().RecordInspection(null!, Guid.NewGuid(), At));

    private static PurchaseReceipt NewReceipt()
    {
        var receipt = new PurchaseReceipt(Guid.NewGuid(), "RCV-1", new DateOnly(2026, 12, 2), Guid.NewGuid());
        receipt.Describe(null, null, inspectionRequired: true, null, null);
        return receipt;
    }
}
