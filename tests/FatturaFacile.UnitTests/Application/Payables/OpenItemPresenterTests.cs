// <copyright file="OpenItemPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class OpenItemPresenterTests
{
    [Theory]
    [InlineData(PayableItemStatuses.Disputed, 100, false, "disputed")]
    [InlineData(PayableItemStatuses.Blocked, 100, true, "administrative_block")]
    [InlineData(PayableItemStatuses.Paid, 100, false, "settled")]
    [InlineData(PayableItemStatuses.Open, 0, false, "settled")]
    [InlineData(PayableItemStatuses.InProposal, 100, false, "in_payment_run")]
    [InlineData(PayableItemStatuses.Authorized, 100, true, "in_payment_run")]
    [InlineData(PayableItemStatuses.Open, 100, true, "invoice_not_approved")]
    [InlineData(PayableItemStatuses.Open, 100, false, null)]
    public void PaymentBlock_FollowsTheLaravelPrecedence(string status, int open, bool invoiceNotApproved, string? expected)
    {
        var item = new PayableOpenItem(Guid.NewGuid(), passiveInvoiceId: null);
        item.ApplyLedger(100m, 0m, 0m, open, status);

        Assert.Equal(expected, OpenItemPresenter.PaymentBlock(item, invoiceNotApproved));
    }

    [Fact]
    public void PaymentBlock_RejectsAMissingItem() =>
        Assert.Throws<ArgumentNullException>(() => OpenItemPresenter.PaymentBlock(null!, invoiceNotApproved: false));

    [Fact]
    public void MapEvent_ParsesTheJsonContext()
    {
        var entry = new PayableOpenItemEvent(Guid.NewGuid(), PayableOpenItemEvent.Released, new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));
        var actor = Guid.NewGuid();
        entry.Describe("disputed", "open", "Checked", actor, /*lang=json,strict*/ "{\"held_reason\":\"dispute\"}");

        var dto = OpenItemPresenter.MapEvent(entry);

        Assert.Equal((entry.Id, "released", "disputed", "open", "Checked", actor), (dto.Id, dto.Event, dto.FromStatus, dto.ToStatus, dto.Reason, dto.ActorId));
        Assert.Equal("dispute", dto.Context!.Value.GetProperty("held_reason").GetString());
        Assert.Equal("2026-12-01T09:00:00+00:00", dto.OccurredAt);
    }

    [Fact]
    public void MapEvent_WithoutContext_HasNone()
    {
        var entry = new PayableOpenItemEvent(Guid.NewGuid(), PayableOpenItemEvent.Created, new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc));

        var dto = OpenItemPresenter.MapEvent(entry);

        Assert.Null(dto.Context);
        Assert.Null(dto.ActorId);
    }

    [Fact]
    public void MapEvent_RejectsAMissingEntry() =>
        Assert.Throws<ArgumentNullException>(() => OpenItemPresenter.MapEvent(null!));

    [Fact]
    public void Map_DrawsAHeldItemAndAnUnnamedSupplier()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), passiveInvoiceId: null);
        item.Describe(item.SupplierId, PayableSources.Manual, PayableKinds.Invoice, "M-1", new DateOnly(2026, 11, 1), new DateOnly(2026, 12, 31), "EUR");
        item.ApplyLedger(100m, 0m, 0m, 100m, PayableItemStatuses.Open);
        item.PutOnHold(PayableItemStatuses.Disputed, "Wrong price", new DateTime(2026, 12, 1, 9, 0, 0, DateTimeKind.Utc), by: null);
        var skonto = new SkontoResult(Eligible: true, 2m, new DateOnly(2026, 12, 31), 30, 2m, 98m, 100m, SkontoSources.Document, 45);
        var row = new PayableItemRow(item, string.Empty, skonto, PaymentRunId: null);

        var dto = OpenItemPresenter.Map(row, new DateOnly(2027, 1, 10), invoiceNotApproved: false);

        Assert.Null(dto.SupplierName);
        Assert.Equal(("dispute", "Wrong price", "2026-12-01T09:00:00+00:00", null), (dto.Hold!.Type, dto.Hold.Reason, dto.Hold.HeldAt, dto.Hold.HeldBy));
        Assert.Equal(10, dto.DaysPastDue);
        Assert.Equal((true, "2.00", new DateOnly(2026, 12, 31), 30, "2.00", "98.00", "100.00", 45), (dto.SkontoEligible, dto.SkontoPercentage, dto.SkontoDeadlineDate, dto.SkontoDaysRemaining, dto.SkontoSavingsAmount, dto.NetPayableWithSkonto, dto.StandardAmount, dto.SkontoNetDays));
        Assert.Null(dto.CreatedAt);
        Assert.Null(dto.UpdatedAt);
    }

    [Fact]
    public void Map_NeverReportsNegativeDaysPastDue()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), passiveInvoiceId: null);
        item.Describe(item.SupplierId, PayableSources.Manual, PayableKinds.Invoice, "M-1", new DateOnly(2026, 11, 1), new DateOnly(2026, 12, 31), "EUR");
        item.ApplyLedger(100m, 0m, 0m, 100m, PayableItemStatuses.Open);
        var row = new PayableItemRow(item, "Acme", SkontoCalculator.Calculate(null, item.DocumentDate, 100m, false, false, new DateOnly(2026, 12, 1)), PaymentRunId: null);

        var dto = OpenItemPresenter.Map(row, new DateOnly(2026, 12, 1), invoiceNotApproved: false);

        Assert.Equal((0, "Acme", null), (dto.DaysPastDue, dto.SupplierName, dto.Hold));
    }

    [Fact]
    public void Map_RejectsAMissingRow() =>
        Assert.Throws<ArgumentNullException>(() => OpenItemPresenter.Map(null!, new DateOnly(2026, 12, 1), invoiceNotApproved: false));
}
