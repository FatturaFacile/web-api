// <copyright file="SaveQuoteCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class SaveQuoteCommandValidatorTests
{
    private readonly SalesHarness _sales = new();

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
        var result = await Validate(new SaveQuoteCommand());

        Assert.Equal(["contact_id", "currency", "date", "items"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The contact id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_WithNullValues_ReportsTheRequiredOnes()
    {
        var command = new SaveQuoteCommand
        {
            ContactId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<QuoteLineInput>?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["contact_id", "currency", "date", "items"], Fields(result));
    }

    [Fact]
    public async Task Update_WithoutFields_IsValid()
    {
        var result = await Validate(new SaveQuoteCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_WithNullValues_ReportsTheTypeMessages()
    {
        var command = new SaveQuoteCommand(Guid.NewGuid())
        {
            ContactId = Set<Guid?>(null),
            Date = Set<DateOnly?>(null),
            Currency = Set<string?>(null),
            Items = Set<IReadOnlyList<QuoteLineInput>?>(null),
            Status = Set<string?>(null),
            AllowOptionalSelection = Set<bool?>(null),
        };

        var result = await Validate(command);

        Assert.Equal(["allow_optional_selection", "contact_id", "currency", "date", "items", "status"], Fields(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The contact id field must be a valid UUID.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The date field must be a valid date.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The items field must be an array.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task UnknownContact_IsRejected()
    {
        var result = await Validate(ValidCreate(Guid.NewGuid()));

        Assert.Equal(["contact_id"], Fields(result));
        Assert.Equal("The selected contact id is invalid.", result.Errors.Single().ErrorMessage);
    }

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public async Task Currency_MustHaveThreeCharacters(string currency)
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Currency = Set<string?>(currency) });

        Assert.Equal(["currency"], Fields(result));
    }

    [Fact]
    public async Task LongTextsAndUnknownStatus_AreRejected()
    {
        var contact = _sales.AddContact("Acme");
        var command = ValidCreate(contact.Id) with
        {
            Notes = Set<string?>(new string('n', Quote.NotesMaxLength + 1)),
            CustomText = Set<string?>(new string('c', Quote.CustomTextMaxLength + 1)),
            RevisionNotes = Set<string?>(new string('r', Quote.NotesMaxLength + 1)),
            Status = Set<string?>("approved"),
        };

        var result = await Validate(command);

        Assert.Equal(["custom_text", "notes", "revision_notes", "status"], Fields(result));
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("sent")]
    [InlineData("accepted")]
    [InlineData("rejected")]
    [InlineData("expired")]
    public async Task ManualStatuses_AreAccepted(string status)
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Status = Set<string?>(status) });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidUntil_CannotPrecedeTheDate()
    {
        var contact = _sales.AddContact("Acme");
        var date = new DateOnly(2026, 6, 15);

        var before = await Validate(ValidCreate(contact.Id) with { Date = Set<DateOnly?>(date), ValidUntil = Set<DateOnly?>(date.AddDays(-1)) });
        var same = await Validate(ValidCreate(contact.Id) with { Date = Set<DateOnly?>(date), ValidUntil = Set<DateOnly?>(date) });
        var withoutDate = await Validate(new SaveQuoteCommand(Guid.NewGuid()) { ValidUntil = Set<DateOnly?>(date) });
        var cleared = await Validate(ValidCreate(contact.Id) with { ValidUntil = Set<DateOnly?>(null) });

        Assert.Equal(["valid_until"], Fields(before));
        Assert.True(same.IsValid);
        Assert.True(withoutDate.IsValid);
        Assert.True(cleared.IsValid);
    }

    [Fact]
    public async Task Items_MustNotBeEmpty()
    {
        var contact = _sales.AddContact("Acme");

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<QuoteLineInput>?>([]) });

        Assert.Equal(["items"], Fields(result));
        Assert.Equal("The items field must have at least 1 items.", result.Errors.Single().ErrorMessage);
    }

    [Fact]
    public async Task Lines_AreCheckedWithTheirIndexedKeys()
    {
        var contact = _sales.AddContact("Acme");
        var product = Guid.NewGuid();
        _sales.Products.Setup(p => p.ExistsAsync(product, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        QuoteLineInput[] lines =
        [
            SalesFixtures.Line(),
            new QuoteLineInput(product, " ", null, null, null, 101m, -1m, -2m, null, null, null),
            new QuoteLineInput(null, new string('d', QuoteItem.DescriptionMaxLength + 1), 0m, -1m, 100.5m, -1m, null, null, null, null, null),
            new QuoteLineInput(null, "ok", -1m, 0m, -1m, null, null, null, null, null, null),
        ];

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<QuoteLineInput>?>(lines) });
        var messages = result.Errors.ToDictionary(e => e.PropertyName, e => e.ErrorMessage, StringComparer.Ordinal);

        Assert.Equal(
            [
                "items.1.cost_price",
                "items.1.description",
                "items.1.discount_percentage",
                "items.1.labor_cost",
                "items.1.product_id",
                "items.1.quantity",
                "items.1.tax_rate",
                "items.1.unit_price",
                "items.2.description",
                "items.2.discount_percentage",
                "items.2.quantity",
                "items.2.tax_rate",
                "items.2.unit_price",
                "items.3.quantity",
                "items.3.tax_rate",
            ],
            result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal("The items.1.description field is required.", messages["items.1.description"]);
        Assert.Equal("The items.1.quantity field is required.", messages["items.1.quantity"]);
        Assert.Equal("The selected items.1.product_id is invalid.", messages["items.1.product_id"]);
        Assert.Equal("The items.1.discount_percentage field must not be greater than 100.", messages["items.1.discount_percentage"]);
        Assert.Equal("The items.1.cost_price field must be at least 0.", messages["items.1.cost_price"]);
        Assert.Equal("The items.2.quantity field must be greater than 0.", messages["items.2.quantity"]);
        Assert.Equal("The items.2.description field must not be greater than 1000 characters.", messages["items.2.description"]);
        Assert.Equal("The items.2.tax_rate field must not be greater than 100.", messages["items.2.tax_rate"]);
        Assert.Equal("The items.3.tax_rate field must be at least 0.", messages["items.3.tax_rate"]);
    }

    [Fact]
    public async Task Lines_AcceptTheBoundaryValues()
    {
        var contact = _sales.AddContact("Acme");
        QuoteLineInput[] lines =
        [
            new QuoteLineInput(Guid.NewGuid(), "a", 0.0001m, 0m, 0m, 0m, 0m, 0m, null, true, false),
            new QuoteLineInput(null, "b", 1m, 1m, 100m, 100m, null, null, null, null, null),
        ];

        var result = await Validate(ValidCreate(contact.Id) with { Items = Set<IReadOnlyList<QuoteLineInput>?>(lines) });

        Assert.True(result.IsValid);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SaveQuoteCommand ValidCreate(Guid contact) => new()
    {
        ContactId = Set<Guid?>(contact),
        Date = Set<DateOnly?>(new DateOnly(2026, 6, 15)),
        Currency = Set<string?>("EUR"),
        Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line()]),
    };

    private Task<ValidationResult> Validate(SaveQuoteCommand command) =>
        new SaveQuoteCommandValidator(_sales.Contacts, _sales.Products.Object).ValidateAsync(command);
}
