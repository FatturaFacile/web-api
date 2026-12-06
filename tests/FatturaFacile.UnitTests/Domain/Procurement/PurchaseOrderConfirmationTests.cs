// <copyright file="PurchaseOrderConfirmationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderConfirmationTests
{
    private static readonly DateOnly Day = new(2026, 12, 2);

    [Fact]
    public void Constructor_TrimsTheNumberAndStartsAutoAccepted()
    {
        var order = Guid.NewGuid();

        var confirmation = new PurchaseOrderConfirmation(order, "  C-1 ", Day);

        Assert.Equal((order, "C-1", Day), (confirmation.PurchaseOrderId, confirmation.ConfirmationNumber, confirmation.ConfirmedAt));
        Assert.Equal(ConfirmationReviewStatuses.AutoAccepted, confirmation.ReviewStatus);
        Assert.False(confirmation.IsPending);
        Assert.False(confirmation.HasVariance);
        Assert.False(confirmation.PriceApplied);
    }

    [Fact]
    public void Constructor_RefusesABlankOrTooLongNumber()
    {
        _ = Assert.Throws<ArgumentException>(() => new PurchaseOrderConfirmation(Guid.NewGuid(), " ", Day));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderConfirmation(Guid.NewGuid(), new string('x', PurchaseOrderConfirmation.NumberMaxLength + 1), Day));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        var tenant = Guid.NewGuid();

        confirmation.AssignTenant(tenant);

        Assert.Equal(tenant, confirmation.TenantId);
    }

    [Fact]
    public void RecordedBy_StoresTheUserAndTrimsTheNotes()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        var user = Guid.NewGuid();

        confirmation.RecordedBy(user, "  Delayed  ");

        Assert.Equal((user, "Delayed"), (confirmation.ConfirmedBy, confirmation.Notes));
        confirmation.RecordedBy(user, " ");
        Assert.Null(confirmation.Notes);
    }

    [Fact]
    public void Assess_WithAReviewWaits()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);

        confirmation.Assess(hasVariance: true, requiresReview: true, 12.5m, -2m, new DateOnly(2026, 12, 20));

        Assert.True(confirmation.IsPending);
        Assert.Equal((true, true, 12.5m, -2m, new DateOnly(2026, 12, 20)), (confirmation.HasVariance, confirmation.RequiresReview, confirmation.PriceVarianceTotal, confirmation.QuantityVarianceTotal, confirmation.PromisedDeliveryDate));
    }

    [Fact]
    public void Assess_WithoutAReviewIsAcceptedAutomatically()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        confirmation.Assess(hasVariance: true, requiresReview: true, 1m, 1m, promised: null);

        confirmation.Assess(hasVariance: false, requiresReview: false, 0m, 0m, promised: null);

        Assert.Equal(ConfirmationReviewStatuses.AutoAccepted, confirmation.ReviewStatus);
        Assert.False(confirmation.IsPending);
    }

    [Fact]
    public void MarkApplied_StoresTheMoment()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        var at = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

        confirmation.MarkApplied(at);

        Assert.Equal(at, confirmation.AppliedAt);
    }

    [Fact]
    public void Approve_RecordsTheReviewAndAppliesTheConfirmation()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        confirmation.Assess(hasVariance: true, requiresReview: true, 1m, 1m, promised: null);
        var reviewer = Guid.NewGuid();
        var at = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

        confirmation.Approve(reviewer, at, " Fine ", priceApplied: true);

        Assert.Equal(ConfirmationReviewStatuses.Approved, confirmation.ReviewStatus);
        Assert.Equal((reviewer, at, "Fine", true, at), (confirmation.ReviewedBy, confirmation.ReviewedAt, confirmation.ReviewNotes, confirmation.PriceApplied, confirmation.AppliedAt));
    }

    [Fact]
    public void Reject_RecordsTheReason()
    {
        var confirmation = new PurchaseOrderConfirmation(Guid.NewGuid(), "C-1", Day);
        var at = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

        confirmation.Reject(reviewer: null, at, " Too late ");

        Assert.Equal(ConfirmationReviewStatuses.Rejected, confirmation.ReviewStatus);
        Assert.Equal((null, at, "Too late"), (confirmation.ReviewedBy, confirmation.ReviewedAt, confirmation.RejectionReason));
        _ = Assert.Throws<ArgumentException>(() => confirmation.Reject(null, at, " "));
    }
}
