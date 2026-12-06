// <copyright file="SalesOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void New_StartsAsADraftWithTheStoredDefaults()
    {
        var contact = Guid.NewGuid();

        var order = new SalesOrder(contact, " SO-2026-0001 ", Day, " EUR ");

        Assert.Equal((contact, "SO-2026-0001", Day, "EUR"), (order.ContactId, order.OrderNumber, order.Date, order.Currency));
        Assert.Equal(SalesOrderStatus.Draft, order.Status);
        Assert.Equal(("pending_check", "pending", "unfulfilled", "unbilled"), (order.CreditStatus, order.InventoryStatus, order.FulfillmentStatus, order.BillingStatus));
        Assert.Null(order.TenantId);
        Assert.Null(order.ConfirmedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void New_RequiresANumber(string number) =>
        Assert.Throws<ArgumentException>(() => new SalesOrder(Guid.NewGuid(), number, Day, "EUR"));

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void New_RequiresAThreeCharacterCurrency(string currency) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesOrder(Guid.NewGuid(), "SO-1", Day, currency));

    [Fact]
    public void New_RejectsABlankCurrency() =>
        Assert.Throws<ArgumentException>(() => new SalesOrder(Guid.NewGuid(), "SO-1", Day, " "));

    [Fact]
    public void Header_SettersChangeTheFields()
    {
        var order = NewOrder();
        var contact = Guid.NewGuid();
        var quote = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var priceList = Guid.NewGuid();
        var policy = Guid.NewGuid();

        order.ChangeContact(contact);
        order.ChangeDate(Day.AddDays(1));
        order.ChangeCurrency("CHF");
        order.SetDueDate(Day.AddDays(30));
        order.SetNotes("  note  ");
        order.LinkQuote(quote);
        order.AssignTenant(tenant);
        order.SetCommercialTerms(priceList, policy, " 30 days ", " courier ");
        order.SetTotals(100m, 10m, 90m, 19.8m, 109.8m);

        Assert.Equal((contact, Day.AddDays(1), "CHF", Day.AddDays(30)), (order.ContactId, order.Date, order.Currency, order.DueDate));
        Assert.Equal(("note", quote, tenant), (order.Notes, order.QuoteId, order.TenantId));
        Assert.Equal((priceList, policy, "30 days", "courier"), (order.PriceListId, order.DiscountPolicyId, order.PaymentTerms, order.ShippingMethod));
        Assert.Equal((100m, 10m, 90m, 19.8m, 109.8m), (order.Subtotal, order.DiscountAmount, order.TotalNet, order.TotalTax, order.TotalGross));
    }

    [Fact]
    public void SetNotes_WithABlankTextClearsTheNotes()
    {
        var order = NewOrder();
        order.SetNotes("x");

        order.SetNotes(" ");

        Assert.Null(order.Notes);
    }

    [Fact]
    public void SetIncoterm_StoresAValidCodeAndPlace()
    {
        var order = NewOrder();

        order.SetIncoterm("DAP", " Zurich ");

        Assert.Equal(("DAP", "Zurich"), (order.Incoterm, order.IncotermPlace));
    }

    [Fact]
    public void SetIncoterm_WithNullClearsBoth()
    {
        var order = NewOrder();
        order.SetIncoterm("DAP", "Zurich");

        order.SetIncoterm(null, null);

        Assert.Null(order.Incoterm);
        Assert.Null(order.IncotermPlace);
    }

    [Fact]
    public void SetIncoterm_RejectsAnUnknownCode() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewOrder().SetIncoterm("XYZ", null));

    [Fact]
    public void SetIncoterm_RejectsAPlaceThatIsTooLong() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewOrder().SetIncoterm("DAP", new string('x', SalesOrder.IncotermPlaceMaxLength + 1)));

    [Fact]
    public void ChangeStatus_FollowsTheStateMachine()
    {
        var order = NewOrder();

        order.ChangeStatus(SalesOrderStatus.Confirmed);
        order.ChangeStatus(SalesOrderStatus.Confirmed);
        var error = Assert.Throws<BusinessRuleViolationException>(() => order.ChangeStatus(SalesOrderStatus.Draft));

        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
        Assert.Equal(SalesOrder.InvalidStatusTransitionCode, error.Code);
    }

    [Fact]
    public void ChangeStatus_RequiresAStatus() =>
        Assert.Throws<ArgumentNullException>(() => NewOrder().ChangeStatus(null!));

    [Fact]
    public void Confirm_ConfirmsAndRecordsTheTimeOnce()
    {
        var order = NewOrder();
        var first = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

        order.Confirm(first);
        order.Confirm(first.AddDays(1));

        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
        Assert.Equal(first, order.ConfirmedAt);
        Assert.Equal(SalesOrder.CreditNotChecked, order.CreditStatus);
        Assert.Null(order.CreditHoldReason);
    }

    [Fact]
    public void Confirm_OfACancelledOrderIsRefused()
    {
        var order = NewOrder();
        order.ChangeStatus(SalesOrderStatus.Cancelled);

        _ = Assert.Throws<BusinessRuleViolationException>(() => order.Confirm(DateTime.UtcNow));
    }

    [Fact]
    public void Cancel_CancelsReleasesTheStockAndKeepsTheReason()
    {
        var order = NewOrder();
        order.SetNotes("first");

        order.Cancel("customer left");

        Assert.Equal(SalesOrderStatus.Cancelled, order.Status);
        Assert.Equal(SalesOrder.InventoryReleased, order.InventoryStatus);
        Assert.Equal("first\nCancellation reason: customer left", order.Notes);
    }

    [Fact]
    public void Cancel_WithoutNotesStartsTheNotesWithTheReason()
    {
        var order = NewOrder();

        order.Cancel("customer left");

        Assert.Equal("Cancellation reason: customer left", order.Notes);
    }

    [Fact]
    public void Cancel_OfAShippedOrderIsRefused()
    {
        var order = NewOrder();
        order.ChangeStatus(SalesOrderStatus.Shipped);

        _ = Assert.Throws<BusinessRuleViolationException>(() => order.Cancel("late"));
    }

    [Fact]
    public void Cancel_RequiresAReason() =>
        Assert.Throws<ArgumentException>(() => NewOrder().Cancel(" "));

    private static SalesOrder NewOrder() => new(Guid.NewGuid(), "SO-2026-0001", Day, "EUR");
}
