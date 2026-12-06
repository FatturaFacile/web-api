// <copyright file="PayableOpenItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayableOpenItemTests
{
    [Fact]
    public void New_StartsOpenAndEmpty()
    {
        var supplier = Guid.NewGuid();
        var invoice = Guid.NewGuid();

        var item = new PayableOpenItem(supplier, invoice);

        Assert.Equal((supplier, invoice, PayableItemStatuses.Open, PayableKinds.Invoice), (item.SupplierId, item.PassiveInvoiceId, item.Status, item.Kind));
        Assert.Equal((PayableSources.ElectronicXml, "EUR", 0m), (item.Source, item.Currency, item.OpenAmount));
        Assert.False(item.IsHeld);
        Assert.False(item.IsCreditNote);
        Assert.False(item.HasOpenBalance);
        Assert.False(item.IsPartiallyPaid);
        Assert.Null(item.TenantId);
    }

    [Fact]
    public void Describe_AndApplyLedger_StoreTheDocument()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);
        var other = Guid.NewGuid();

        item.AssignTenant(Guid.NewGuid());
        item.Describe(other, PayableSources.SwissQr, PayableKinds.CreditNote, "CN-1", new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1), "CHF");
        item.ApplyLedger(100m, 40m, 2m, 60m, PayableItemStatuses.Open);
        item.SetCreditorIban("CH93");

        Assert.Equal((other, PayableSources.SwissQr, "CN-1", "CHF"), (item.SupplierId, item.Source, item.DocumentNumber, item.Currency));
        Assert.True(item.IsCreditNote);
        Assert.Equal((100m, 40m, 2m, 60m), (item.OriginalAmount, item.PaidAmount, item.DiscountTakenAmount, item.OpenAmount));
        Assert.True(item.HasOpenBalance);
        Assert.True(item.IsPartiallyPaid);
        Assert.Equal("CH93", item.CreditorIban);
        Assert.NotNull(item.TenantId);
    }

    [Fact]
    public void SetTerms_StoresTheDocumentDiscount()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);

        item.SetTerms(2m, 10, "Notes");

        Assert.Equal((2m, 10, "Notes"), (item.SkontoPercentage, item.SkontoDays, item.Notes));
    }

    [Fact]
    public void PutOnHold_RemembersTheStatusBeforeAndReleaseRestoresIt()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);
        item.MoveTo(PayableItemStatuses.InProposal);
        var at = new DateTime(2026, 5, 1, 10, 0, 0, DateTimeKind.Utc);
        var by = Guid.NewGuid();

        item.PutOnHold(PayableItemStatuses.Disputed, "Wrong price", at, by);

        Assert.True(item.IsHeld);
        Assert.Equal((PayableItemStatuses.InProposal, "Wrong price", at, by), (item.StatusBeforeHold, item.HoldReason, item.HeldAt, item.HeldBy));

        item.ReleaseHold(PayableItemStatuses.InProposal);

        Assert.False(item.IsHeld);
        Assert.Equal(PayableItemStatuses.InProposal, item.Status);
        Assert.Null(item.StatusBeforeHold);
        Assert.Null(item.HoldReason);
        Assert.Null(item.HeldAt);
        Assert.Null(item.HeldBy);
    }

    [Fact]
    public void ForgetReservedStatusBeforeHold_FallsBackToOpen()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);
        item.MoveTo(PayableItemStatuses.Authorized);
        item.PutOnHold(PayableItemStatuses.Blocked, "Check", DateTime.UtcNow, null);

        item.ForgetReservedStatusBeforeHold();

        Assert.Equal(PayableItemStatuses.Open, item.StatusBeforeHold);
    }

    [Fact]
    public void ApplyManualSettlement_ReducesTheBalance()
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);
        item.ApplyLedger(100m, 0m, 0m, 100m, PayableItemStatuses.Open);

        item.ApplyManualSettlement(48.999m, 1m);
        item.ApplyManualSettlement(20m, 0m);

        Assert.Equal((69m, 1m, 31m), (item.PaidAmount, item.DiscountTakenAmount, item.OpenAmount));
    }

    [Theory]
    [InlineData("2026-04-01", -4)]
    [InlineData("2026-04-05", 0)]
    [InlineData("2026-04-15", 10)]
    public void DaysPastDue_IsSignedAgainstTheDueDate(string today, int expected)
    {
        var item = new PayableOpenItem(Guid.NewGuid(), null);
        item.Describe(Guid.NewGuid(), PayableSources.Manual, PayableKinds.Invoice, "A", new DateOnly(2026, 3, 5), new DateOnly(2026, 4, 5), "EUR");

        Assert.Equal(expected, item.DaysPastDue(DateOnly.Parse(today, System.Globalization.CultureInfo.InvariantCulture)));
    }
}
