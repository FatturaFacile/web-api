// <copyright file="GoodsReceivingWorkflowEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.UnitTests.Domain.GoodsReceiving;

public sealed class GoodsReceivingWorkflowEntitiesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Receipt_IsHeldThenAuthorisedByABuyer()
    {
        var buyer = Guid.NewGuid();
        var receipt = new GoodsReceivingReceipt("GRN-1", Guid.NewGuid(), Guid.NewGuid());

        receipt.HoldForToleranceApproval();
        receipt.ApproveTolerance(buyer, "  ok  ", Now);

        Assert.Equal((ReceiptStatuses.Draft, ToleranceDecisions.Approved, buyer, Now, "ok"), (receipt.Status, receipt.ToleranceDecision, receipt.ToleranceApprovedBy, receipt.ToleranceApprovedAt, receipt.ToleranceApprovalNotes));
        Assert.Null(receipt.ToleranceRejectedBy);
    }

    [Fact]
    public void Receipt_RefusalReplacesAnEarlierAuthorisation()
    {
        var buyer = Guid.NewGuid();
        var receipt = new GoodsReceivingReceipt("GRN-1", Guid.NewGuid(), Guid.NewGuid());
        receipt.ApproveTolerance(buyer, "ok", Now);

        receipt.HoldForToleranceApproval();
        Assert.Equal(ReceiptStatuses.PendingToleranceApproval, receipt.Status);
        receipt.RejectTolerance(buyer, "too many", Now);

        Assert.Equal((ReceiptStatuses.Draft, ToleranceDecisions.Rejected, buyer, "too many"), (receipt.Status, receipt.ToleranceDecision, receipt.ToleranceRejectedBy, receipt.ToleranceRejectionNotes));
        Assert.Null(receipt.ToleranceApprovedBy);
        Assert.Null(receipt.ToleranceApprovalNotes);
        Assert.Null(receipt.ToleranceApprovedAt);
    }

    [Fact]
    public void Receipt_PostingWaitsForTheInspectionThenCompletes()
    {
        var user = Guid.NewGuid();
        var receipt = new GoodsReceivingReceipt("GRN-1", Guid.NewGuid(), Guid.NewGuid());

        receipt.MarkPosted(inspectionPending: true, user, Now, "[\"a\"]");
        Assert.Equal((ReceiptStatuses.InQualityInspection, Now, user, "[\"a\"]", Now), (receipt.Status, receipt.PostedAt, receipt.PostedBy, receipt.PurchaseReceiptIds, receipt.InternalVoucherGeneratedAt));

        receipt.CompleteInspection();
        Assert.Equal(ReceiptStatuses.Posted, receipt.Status);
        receipt.CompleteInspection();
        Assert.Equal(ReceiptStatuses.Posted, receipt.Status);
    }

    [Fact]
    public void Receipt_PostsStraightAndCancels()
    {
        var receipt = new GoodsReceivingReceipt("GRN-1", Guid.NewGuid(), Guid.NewGuid());

        receipt.MarkPosted(inspectionPending: false, Guid.NewGuid(), Now, "[]");
        Assert.Equal(ReceiptStatuses.Posted, receipt.Status);
        receipt.Cancel();
        Assert.Equal(ReceiptStatuses.Cancelled, receipt.Status);
    }

    [Fact]
    public void Line_AuthorisationOnlyChangesBlockedStatuses()
    {
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);
        line.SetTolerance(ToleranceStatuses.OverToleranceBlocked, 20m, 5m, 5m, EnforcementModes.BlockRequireBuyerApproval, isFinalDelivery: false);

        line.AuthorizeOverride();
        Assert.Equal(ToleranceStatuses.ApprovedOverride, line.ToleranceStatus);

        line.SetTolerance(ToleranceStatuses.OverToleranceWarning, 20m, 5m, 5m, EnforcementModes.Warn, isFinalDelivery: false);
        line.AuthorizeOverride();
        Assert.Equal(ToleranceStatuses.OverToleranceWarning, line.ToleranceStatus);
    }

    [Fact]
    public void Line_RecordsWhereTheStockWentAndTheInspectionOutcome()
    {
        var user = Guid.NewGuid();
        var destination = Guid.NewGuid();
        var quarantine = Guid.NewGuid();
        var downgrade = Guid.NewGuid();
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);
        line.SetQuantities(Guid.NewGuid(), 10m, 0m, 10m, 1m, quarantine: true, "PCE");

        line.RecordBooking("[\"x\"]", destination, quarantine);
        line.ResolveQuality(QualityStatuses.Downgraded, 6m, " notes ", user, Now, downgrade);

        Assert.Equal(("[\"x\"]", quarantine), (line.PurchaseReceiptLineIds, line.QuarantineLocationId));
        Assert.Equal((6m, 0m, 4m, 6m, QualityStatuses.Downgraded, Now, user, "notes", downgrade), (line.AcceptedQuantity, line.QuarantinedQuantity, line.RejectedQuantity, line.QualityReleasedQuantity, line.QualityStatus, line.QualityResolvedAt, line.QualityResolvedBy, line.QualityResolutionNotes, line.DestinationLocationId));
    }

    [Fact]
    public void Line_KeepsItsDestinationWhenTheOutcomeNamesNone()
    {
        var destination = Guid.NewGuid();
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);
        line.SetQuantities(Guid.NewGuid(), 10m, 0m, 4m, 0m, quarantine: true, "PCE");
        line.SetPlacement(destination, null);

        line.ResolveQuality(QualityStatuses.RejectedToReturn, 0m, null, Guid.NewGuid(), Now, null);

        Assert.Equal((destination, 0m, 4m, QualityStatuses.RejectedToReturn), (line.DestinationLocationId, line.AcceptedQuantity, line.RejectedQuantity, line.QualityStatus));
    }

    [Theory]
    [InlineData(QualityStatuses.PendingInspection)]
    [InlineData("unknown")]
    public void Line_RefusesANonFinalQualityStatus(string status)
    {
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => line.ResolveQuality(status, 0m, null, Guid.NewGuid(), Now, null));
    }

    [Fact]
    public void Line_RecordsANonConformityReport()
    {
        var id = Guid.NewGuid();
        var user = Guid.NewGuid();
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);

        line.RecordNcr(new NcrReport(id, "NCR-2026-0001", NcrSeverities.Major, "Broken", " Cracked ", 3m), user, Now);

        Assert.Equal((id, "NCR-2026-0001", NcrSeverities.Major, "Broken", "Cracked", 3m, Now, user), (line.NcrId, line.NcrNumber, line.NcrSeverity, line.NcrTitle, line.NcrDescription, line.NcrQuantity, line.NcrRaisedAt, line.NcrRaisedBy));
    }

    [Fact]
    public void Line_RefusesAnUnknownSeverityAndAMissingReport()
    {
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordNcr(new NcrReport(Guid.NewGuid(), "N", "dire", "T", null, 1m), Guid.NewGuid(), Now));
        Assert.Throws<ArgumentNullException>(() => line.RecordNcr(null!, Guid.NewGuid(), Now));
    }

    [Fact]
    public void Vocabularies_ListEveryValue()
    {
        Assert.Equal(["approve", "downgrade", "reject_return"], QualityOutcomes.All);
        Assert.Equal(["minor", "major", "critical"], NcrSeverities.All);
        Assert.Equal(("approved", "rejected"), (ToleranceDecisions.Approved, ToleranceDecisions.Rejected));
    }
}
