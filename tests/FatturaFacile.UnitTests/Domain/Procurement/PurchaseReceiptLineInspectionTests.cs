// <copyright file="PurchaseReceiptLineInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReceiptLineInspectionTests
{
    [Fact]
    public void InQuarantine_IsTheAcceptedQuantityLessWhatWentBack()
    {
        var line = NewLine(10m, 8m);
        line.RecordReturned(3m);

        Assert.Equal(5m, line.InQuarantine);
        Assert.Equal(line.Returnable, line.InQuarantine);
    }

    [Fact]
    public void IsInspectionPending_FollowsTheStatusOfTheLine()
    {
        var line = NewLine(10m, 10m);
        Assert.False(line.IsInspectionPending);

        line.Value(1m, inspectionRequired: true);

        Assert.True(line.IsInspectionPending);
    }

    [Fact]
    public void Inspect_ReleasingEverythingPassesTheLine()
    {
        var line = Pending(10m, 10m);

        var status = line.Inspect(10m, "  Fine  ");

        Assert.Equal((PurchaseReceiptLine.PassedInspection, PurchaseReceiptLine.PassedInspection, 10m, "Fine"), (status, line.InspectionStatus, line.QuantityReleased, line.InspectionNotes));
        Assert.False(line.IsInspectionPending);
    }

    [Fact]
    public void Inspect_ReleasingAPartMakesTheLinePartial()
    {
        var line = Pending(10m, 10m);

        var status = line.Inspect(4m, null);

        Assert.Equal((PurchaseReceiptLine.PartialInspection, 4m, null), (status, line.QuantityReleased, line.InspectionNotes));
    }

    [Fact]
    public void Inspect_ReleasingNothingFailsTheLine()
    {
        var line = Pending(10m, 10m);

        var status = line.Inspect(0m, " ");

        Assert.Equal((PurchaseReceiptLine.FailedInspection, 0m, null), (status, line.QuantityReleased, line.InspectionNotes));
    }

    [Fact]
    public void Inspect_ComparesWithWhatIsStillInQuarantine()
    {
        var line = Pending(10m, 10m);
        line.RecordReturned(4m);

        Assert.Equal(PurchaseReceiptLine.PassedInspection, line.Inspect(6m, null));
    }

    [Fact]
    public void Inspect_RefusesAQuantityOutOfRange()
    {
        var line = Pending(10m, 10m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.Inspect(-0.0001m, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.Inspect(10.0001m, null));
        Assert.True(line.IsInspectionPending);
    }

    [Fact]
    public void Inspect_RefusesNotesBeyondTheLimit() =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => Pending(10m, 10m).Inspect(1m, new string('n', PurchaseReceiptLine.InspectionNotesMaxLength + 1)));

    private static PurchaseReceiptLine NewLine(decimal received, decimal accepted) =>
        new(Guid.NewGuid(), Guid.NewGuid(), received, accepted, received - accepted);

    private static PurchaseReceiptLine Pending(decimal received, decimal accepted)
    {
        var line = NewLine(received, accepted);
        line.Value(1m, inspectionRequired: true);
        return line;
    }
}
