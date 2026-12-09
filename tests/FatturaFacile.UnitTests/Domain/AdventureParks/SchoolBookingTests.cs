// <copyright file="SchoolBookingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class SchoolBookingTests
{
    private static readonly DateOnly Visit = new(2026, 9, 21);

    private static readonly DateTime Now = new(2026, 9, 22, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ANewBooking_IsADraftWithTheDefaults()
    {
        var booking = New();

        Assert.Equal((SchoolBookingStatuses.Draft, true, 10m, 0m), (booking.Status, booking.SplitPayment, booking.VatRate, booking.TotalAmount));
        Assert.Equal((0, 0, 0, 0), (booking.FreeTeachers, booking.ChargedTeachers, booking.PicnicSeats, booking.DisabledStudents));
        Assert.Null(booking.InvoiceId);
        Assert.Null(booking.InvoicedAt);
    }

    [Fact]
    public void TheConstructor_RefusesBlankTexts()
    {
        Assert.Throws<ArgumentException>(() => new SchoolBooking(" ", "UF1234", Visit, "09:00", "13:00", 20));
        Assert.Throws<ArgumentException>(() => new SchoolBooking("Scuola", string.Empty, Visit, "09:00", "13:00", 20));
        Assert.Throws<ArgumentException>(() => new SchoolBooking("Scuola", "UF1234", Visit, string.Empty, "13:00", 20));
        Assert.Throws<ArgumentException>(() => new SchoolBooking("Scuola", "UF1234", Visit, "09:00", " ", 20));
    }

    [Fact]
    public void ApplyQuote_StoresTheResultOfThePricing()
    {
        var booking = New();

        booking.ApplyQuote(new SchoolQuote(2, 1, 24, 147m));

        Assert.Equal((2, 1, 24, 147m), (booking.FreeTeachers, booking.ChargedTeachers, booking.PicnicSeats, booking.TotalAmount));
        Assert.Throws<ArgumentNullException>(() => booking.ApplyQuote(null!));
    }

    [Fact]
    public void TheLifeCycle_WalksFromDraftToInvoiced()
    {
        var booking = New();
        var invoice = Guid.CreateVersion7();

        booking.Confirm();
        booking.Complete();
        booking.MarkInvoiced(invoice, "INV-2026-0001", Now);

        Assert.Equal(SchoolBookingStatuses.Invoiced, booking.Status);
        Assert.Equal(invoice, booking.InvoiceId);
        Assert.Equal("INV-2026-0001", booking.InvoiceNumber);
        Assert.Equal(Now, booking.InvoicedAt);
    }

    [Fact]
    public void AConfirmedBooking_CanBeInvoicedWithoutBeingCompleted()
    {
        var booking = New();
        booking.Confirm();

        booking.MarkInvoiced(Guid.CreateVersion7(), "INV-1", Now);

        Assert.Equal(SchoolBookingStatuses.Invoiced, booking.Status);
    }

    [Fact]
    public void Confirm_RefusesABookingThatIsNotADraft()
    {
        var booking = New();
        booking.Confirm();

        var refusal = Assert.Throws<AdventureParksRuleException>(booking.Confirm);

        Assert.Equal("adventure_parks_invalid_transition", refusal.Code);
        Assert.Equal("CONFIRMED", refusal.Parameters["from"]);
        Assert.Equal("CONFIRMED", refusal.Parameters["to"]);
    }

    [Fact]
    public void Complete_RefusesABookingThatIsNotConfirmed()
    {
        var refusal = Assert.Throws<AdventureParksRuleException>(New().Complete);

        Assert.Equal("adventure_parks_invalid_transition", refusal.Code);
        Assert.Equal("DRAFT", refusal.Parameters["from"]);
        Assert.Equal("COMPLETED", refusal.Parameters["to"]);
    }

    [Fact]
    public void AssertInvoiceable_RefusesADraft_AndAnInvoicedBooking()
    {
        var booking = New();
        var draft = Assert.Throws<AdventureParksRuleException>(booking.AssertInvoiceable);
        booking.Confirm();
        var invoice = Guid.CreateVersion7();
        booking.MarkInvoiced(invoice, "INV-1", Now);

        var again = Assert.Throws<AdventureParksRuleException>(booking.AssertInvoiceable);
        var twice = Assert.Throws<AdventureParksRuleException>(() => booking.MarkInvoiced(Guid.CreateVersion7(), "INV-2", Now));

        Assert.Equal("booking_not_confirmed", draft.Code);
        Assert.Equal("already_invoiced", again.Code);
        Assert.Equal(invoice, again.Parameters["invoice_id"]);
        Assert.Equal("already_invoiced", twice.Code);
        Assert.Equal("INV-1", booking.InvoiceNumber);
        Assert.Throws<ArgumentException>(() => New().MarkInvoiced(Guid.CreateVersion7(), " ", Now));
    }

    [Fact]
    public void AssertEditable_RefusesOnlyAnInvoicedBooking()
    {
        var booking = New();
        booking.AssertEditable();
        booking.Confirm();
        booking.AssertEditable();
        booking.MarkInvoiced(Guid.CreateVersion7(), "INV-1", Now);

        Assert.Equal("already_invoiced", Assert.Throws<AdventureParksRuleException>(booking.AssertEditable).Code);
    }

    [Fact]
    public void AssertDeletable_AllowsOnlyADraft()
    {
        var booking = New();
        booking.AssertDeletable();
        booking.Confirm();

        var refusal = Assert.Throws<AdventureParksRuleException>(booking.AssertDeletable);

        Assert.Equal("booking_locked", refusal.Code);
        Assert.Equal("CONFIRMED", refusal.Parameters["status"]);
    }

    [Fact]
    public void AssignTenant_StampsTheBooking()
    {
        var booking = New();
        var tenant = Guid.CreateVersion7();

        booking.AssignTenant(tenant);

        Assert.Equal(tenant, booking.TenantId);
    }

    [Fact]
    public void ABookedWorkshop_KeepsItsPriceAndStudents()
    {
        var line = new SchoolBookingWorkshop(Guid.CreateVersion7(), Guid.CreateVersion7(), 20, 7.5m);
        var tenant = Guid.CreateVersion7();
        line.AssignTenant(tenant);

        Assert.Equal((20, 7.5m, (Guid?)tenant), (line.QuantityStudents, line.UnitPrice, line.TenantId));
    }

    private static SchoolBooking New() => new("Scuola Manzoni", "UF1234", Visit, "09:00", "13:00", 20);
}
