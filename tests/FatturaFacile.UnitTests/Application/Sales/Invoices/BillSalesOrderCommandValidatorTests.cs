// <copyright file="BillSalesOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillSalesOrderCommandValidatorTests
{
    private readonly BillSalesOrderCommandValidator _validator = new();

    [Fact]
    public async Task AnOrderWithoutLinesIsValid() =>
        Assert.True((await Validate(new BillSalesOrderCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task ALineWithAnItemAndAPositiveQuantityIsValid()
    {
        var command = Command(new RequestedOrderLine(Guid.NewGuid(), 0.5m));

        Assert.True((await Validate(command)).IsValid);
    }

    [Fact]
    public async Task AnEmptyListOfLinesIsRefused()
    {
        var result = await Validate(Command());

        var error = result.Errors.Single();
        Assert.Equal(("lines", "The lines field must have at least 1 items."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task ALineWithoutItemOrQuantityIsRefused()
    {
        var result = await Validate(Command(new RequestedOrderLine(null, null)));

        Assert.Equal(["lines.0.quantity", "lines.0.sales_order_item_id"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.quantity field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.0.sales order item id field is required.", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ANonPositiveQuantityIsRefused(int quantity)
    {
        var result = await Validate(Command(new RequestedOrderLine(Guid.NewGuid(), 1m), new RequestedOrderLine(Guid.NewGuid(), quantity)));

        var error = result.Errors.Single();
        Assert.Equal(("lines.1.quantity", "The lines.1.quantity field must be greater than 0."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task TheOverridesAreChecked()
    {
        var command = new BillSalesOrderCommand(Guid.NewGuid())
        {
            Overrides = new BillingOverrides
            {
                Date = new Optional<DateOnly?>(new DateOnly(2026, 6, 15)),
                DueDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 1)),
            },
        };

        var result = await Validate(command);

        Assert.Equal("due_date", result.Errors.Single().PropertyName);
    }

    private static BillSalesOrderCommand Command(params RequestedOrderLine[] lines) =>
        new(Guid.NewGuid()) { Lines = new Optional<IReadOnlyList<RequestedOrderLine>?>(lines) };

    private Task<ValidationResult> Validate(BillSalesOrderCommand command) => _validator.ValidateAsync(command);
}
