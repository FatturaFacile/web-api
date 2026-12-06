// <copyright file="SaveSalesOrderCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SaveSalesOrderCommandValidatorTests
{
    private readonly SalesOrderHarness _sales = new();

    [Fact]
    public async Task Create_WithAllRequiredFields_IsValid()
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_WithoutFields_ReportsTheRequiredOnes()
    {
        var result = await Validate(new SaveSalesOrderCommand());

        Assert.Equal(["contact_id", "currency", "date", "items"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The contact id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_WithNullValues_ReportsTheRequiredOnes()
    {
        var command = new SaveSalesOrderCommand
        {
            ContactId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["contact_id", "currency", "date", "items"], Fields(result));
    }

    [Fact]
    public async Task Update_WithoutFields_IsValid()
    {
        var result = await Validate(new SaveSalesOrderCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_WithNullValues_ReportsTheTypeMessages()
    {
        var command = new SaveSalesOrderCommand(Guid.NewGuid())
        {
            ContactId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<SalesOrderLineInput>?>(null),
            Status = Set<string?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["contact_id", "currency", "date", "items", "status"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field must be an array.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Contact_MustExist()
    {
        var result = await Validate(ValidCreate(Guid.NewGuid()));

        Assert.Equal(["contact_id"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected contact id is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Currency_MustHaveThreeCharacters()
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Currency = Set<string?>("EURO") });

        Assert.Equal(["currency"], Fields(result));
    }

    [Fact]
    public async Task Texts_AreLimitedInLength()
    {
        var contact = _sales.AddContact("Acme");
        var command = ValidCreate(contact.Id) with
        {
            Notes = Set<string?>(new string('n', SalesOrder.NotesMaxLength + 1)),
            IncotermPlace = Set<string?>(new string('p', SalesOrder.IncotermPlaceMaxLength + 1)),
        };

        var result = await Validate(command);

        Assert.Equal(["incoterm_place", "notes"], Fields(result));
    }

    [Theory]
    [InlineData("DAP", true)]
    [InlineData("XYZ", false)]
    [InlineData("dap", false)]
    public async Task Incoterm_MustBeAKnownCode(string code, bool valid)
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Incoterm = Set<string?>(code) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task Incoterm_CanBeCleared()
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Incoterm = Set<string?>(null) });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(SalesOrderStatus.Draft, true)]
    [InlineData(SalesOrderStatus.Confirmed, true)]
    [InlineData(SalesOrderStatus.Cancelled, true)]
    [InlineData(SalesOrderStatus.Approved, false)]
    [InlineData(SalesOrderStatus.OnHold, false)]
    [InlineData("nope", false)]
    public async Task Status_MustBeAManualStatus(string status, bool valid)
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Status = Set<string?>(status) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task DueDate_MustNotPrecedeTheDate()
    {
        var contact = _sales.AddContact("Acme");
        var date = new DateOnly(2026, 6, 15);

        var before = await Validate(ValidCreate(contact.Id) with { DueDate = Set<DateOnly?>(date.AddDays(-1)) });
        var same = await Validate(ValidCreate(contact.Id) with { DueDate = Set<DateOnly?>(date) });
        var withoutDate = await Validate(new SaveSalesOrderCommand(Guid.NewGuid()) { DueDate = Set<DateOnly?>(date) });
        var cleared = await Validate(ValidCreate(contact.Id) with { DueDate = Set<DateOnly?>(null) });

        Assert.Equal(["due_date"], Fields(before));
        Assert.True(same.IsValid);
        Assert.True(withoutDate.IsValid);
        Assert.True(cleared.IsValid);
    }

    [Fact]
    public async Task Items_MustHaveAtLeastOneLine()
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<SalesOrderLineInput>?>([]) });

        Assert.Equal(["items"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field must have at least 1 items.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Lines_AreCheckedOneByOne()
    {
        var contact = _sales.AddContact("Acme");
        var unknownProduct = Guid.NewGuid();
        _ = _sales.Products.Setup(p => p.ExistsAsync(unknownProduct, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        SalesOrderLineInput[] lines =
        [
            new(null, "ok", 1m, 1m, 22m, 0m),
            new(unknownProduct, null, null, null, null, 150m),
            new(null, new string('d', SalesOrderItem.DescriptionMaxLength + 1), 0m, -1m, 101m, -5m),
            new(null, "x", 1m, 1m, -1m, null),
        ];

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<SalesOrderLineInput>?>(lines) });
        var messages = result.Errors.ToDictionary(e => e.PropertyName, e => e.ErrorMessage, StringComparer.Ordinal);

        Assert.Equal(
            [
                "items.1.description",
                "items.1.discount_percentage",
                "items.1.product_id",
                "items.1.quantity",
                "items.1.tax_rate",
                "items.1.unit_price",
                "items.2.description",
                "items.2.discount_percentage",
                "items.2.quantity",
                "items.2.tax_rate",
                "items.2.unit_price",
                "items.3.tax_rate",
            ],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("The items.1.description field is required.", messages["items.1.description"]);
        Assert.Equal("The items.1.quantity field is required.", messages["items.1.quantity"]);
        Assert.Equal("The selected items.1.product_id is invalid.", messages["items.1.product_id"]);
        Assert.Equal("The items.1.discount_percentage field must not be greater than 100.", messages["items.1.discount_percentage"]);
        Assert.Equal("The items.2.quantity field must be greater than 0.", messages["items.2.quantity"]);
        Assert.Equal("The items.2.unit_price field must be at least 0.", messages["items.2.unit_price"]);
        Assert.Equal("The items.2.description field must not be greater than 1000 characters.", messages["items.2.description"]);
        Assert.Equal("The items.2.tax_rate field must not be greater than 100.", messages["items.2.tax_rate"]);
        Assert.Equal("The items.3.tax_rate field must be at least 0.", messages["items.3.tax_rate"]);
    }

    [Fact]
    public async Task Lines_AcceptTheBoundaryValues()
    {
        var contact = _sales.AddContact("Acme");
        SalesOrderLineInput[] lines =
        [
            new(Guid.NewGuid(), "a", 0.0001m, 0m, 0m, 0m),
            new(null, "b", 1m, 1m, 100m, 100m),
        ];

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<SalesOrderLineInput>?>(lines) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Cancel_RequiresAReasonOfAtMostFiveHundredCharacters()
    {
        var validator = new CancelSalesOrderCommandValidator();

        var missing = await validator.ValidateAsync(new CancelSalesOrderCommand(Guid.NewGuid(), null));
        var blank = await validator.ValidateAsync(new CancelSalesOrderCommand(Guid.NewGuid(), " "));
        var tooLong = await validator.ValidateAsync(new CancelSalesOrderCommand(Guid.NewGuid(), new string('r', CancelSalesOrderCommandValidator.ReasonMaxLength + 1)));
        var valid = await validator.ValidateAsync(new CancelSalesOrderCommand(Guid.NewGuid(), new string('r', CancelSalesOrderCommandValidator.ReasonMaxLength)));

        Assert.Equal("The reason field is required.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("reason", Assert.Single(blank.Errors).PropertyName);
        Assert.Equal("The reason field must not be greater than 500 characters.", Assert.Single(tooLong.Errors).ErrorMessage);
        Assert.True(valid.IsValid);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SaveSalesOrderCommand ValidCreate(Guid contact) => new()
    {
        ContactId = Set<Guid?>(contact),
        Date = Set<DateOnly?>(new DateOnly(2026, 6, 15)),
        Currency = Set<string?>("EUR"),
        Items = Set<IReadOnlyList<SalesOrderLineInput>?>([SalesOrderHarness.Line()]),
    };

    private Task<ValidationResult> Validate(SaveSalesOrderCommand command) =>
        new SaveSalesOrderCommandValidator(_sales.Contacts, _sales.Products.Object).ValidateAsync(command);
}
