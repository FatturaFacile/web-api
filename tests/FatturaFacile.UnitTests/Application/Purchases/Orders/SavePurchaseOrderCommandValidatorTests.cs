// <copyright file="SavePurchaseOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Purchases.Orders;

public sealed class SavePurchaseOrderCommandValidatorTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task Create_WithAllRequiredFields_IsValid()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(ValidCreate(supplier.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_WithoutFields_ReportsTheRequiredOnes()
    {
        var result = await Validate(new SavePurchaseOrderCommand());

        Assert.Equal(["currency", "date", "items", "supplier_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The supplier id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_WithNullValues_ReportsTheRequiredOnes()
    {
        var command = new SavePurchaseOrderCommand
        {
            SupplierId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["currency", "date", "items", "supplier_id"], Fields(result));
    }

    [Fact]
    public async Task Update_WithoutFields_IsValid()
    {
        var result = await Validate(new SavePurchaseOrderCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_WithNullValues_ReportsTheTypeMessages()
    {
        var command = new SavePurchaseOrderCommand(Guid.NewGuid())
        {
            SupplierId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["currency", "date", "items", "supplier_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field must be an array.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Supplier_MustExist()
    {
        var result = await Validate(ValidCreate(Guid.NewGuid()));

        Assert.Equal(["supplier_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected supplier id is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Supplier_CannotBeACustomerOnly()
    {
        var customer = _purchases.AddSupplier("Acme", ContactTypes.Customer);

        var result = await Validate(ValidCreate(customer.Id));

        Assert.Equal(["supplier_id"], Fields(result));
    }

    [Fact]
    public async Task Supplier_MayBeBothSupplierAndCustomer()
    {
        var both = _purchases.AddSupplier("Acme", ContactTypes.Both);

        var result = await Validate(ValidCreate(both.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Currency_MustHaveThreeCharacters()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(ValidCreate(supplier.Id) with { Currency = Set<string?>("EURO") });

        Assert.Equal(["currency"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The currency field must be 3 characters.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Notes_CannotExceedTheLimit()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(ValidCreate(supplier.Id) with { Notes = Set<string?>(new string('n', 2001)) });

        Assert.Equal(["notes"], Fields(result));
    }

    [Fact]
    public async Task DeliveryDueDate_CannotPrecedeTheDate()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(ValidCreate(supplier.Id) with { DeliveryDueDate = Set<DateOnly?>(new DateOnly(2026, 6, 14)) });

        Assert.Equal(["delivery_due_date"], Fields(result));
    }

    [Fact]
    public async Task DeliveryDueDate_OnTheDateOrLaterIsValid()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var same = await Validate(ValidCreate(supplier.Id) with { DeliveryDueDate = Set<DateOnly?>(new DateOnly(2026, 6, 15)) });
        var later = await Validate(ValidCreate(supplier.Id) with { DeliveryDueDate = Set<DateOnly?>(new DateOnly(2026, 7, 1)) });

        Assert.True(same.IsValid);
        Assert.True(later.IsValid);
    }

    [Fact]
    public async Task DeliveryDueDate_OnAnUpdateWithoutADateIsNotCompared()
    {
        var result = await Validate(new SavePurchaseOrderCommand(Guid.NewGuid()) { DeliveryDueDate = Set<DateOnly?>(new DateOnly(2020, 1, 1)) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Items_CannotBeEmpty()
    {
        var supplier = _purchases.AddSupplier("Acme");

        var result = await Validate(ValidCreate(supplier.Id) with { Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>([]) });

        Assert.Equal(["items"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field must have at least 1 items.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Lines_ReportEveryInvalidFieldWithItsIndex()
    {
        var supplier = _purchases.AddSupplier("Acme");
        var unknown = Guid.NewGuid();
        _purchases.Products.Setup(p => p.ExistsAsync(unknown, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        PurchaseOrderLineInput[] lines =
        [
            PurchasesHarness.Line(),
            new(unknown, " ", 0m, -1m, 101m),
            new(null, new string('d', 1001), -2m, 5m, -3m),
            new(null, null, null, null, null),
        ];

        var result = await Validate(ValidCreate(supplier.Id) with { Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>(lines) });

        Assert.Equal(
            [
                "items.1.description",
                "items.1.product_id",
                "items.1.quantity",
                "items.1.tax_rate",
                "items.1.unit_price",
                "items.2.description",
                "items.2.quantity",
                "items.2.tax_rate",
                "items.3.description",
                "items.3.quantity",
                "items.3.tax_rate",
                "items.3.unit_price",
            ],
            Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items.1.quantity field must be greater than 0.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items.1.unit_price field must be at least 0.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items.1.tax_rate field must not be greater than 100.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items.3.quantity field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items.2.description field must not be greater than 1000 characters.", StringComparison.Ordinal));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SavePurchaseOrderCommand ValidCreate(Guid supplier) => new()
    {
        SupplierId = Set<Guid?>(supplier),
        Date = Set<DateOnly?>(new DateOnly(2026, 6, 15)),
        Currency = Set<string?>("EUR"),
        Items = Set<IReadOnlyList<PurchaseOrderLineInput>?>([PurchasesHarness.Line()]),
    };

    private Task<ValidationResult> Validate(SavePurchaseOrderCommand command) =>
        new SavePurchaseOrderCommandValidator(_purchases.Contacts, _purchases.Products.Object).ValidateAsync(command);
}
