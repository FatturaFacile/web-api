// <copyright file="FulfilmentValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class FulfilmentValidationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RequiredText_RejectsBlankValues(string? value)
    {
        var failures = Run(context => FulfilmentValidation.RequiredText(value, "delivery_note", 10, context));

        Assert.Equal([("delivery_note", "The delivery note field is required.")], failures);
    }

    [Fact]
    public void RequiredText_AcceptsATextWithinTheLimit() =>
        Assert.Empty(Run(context => FulfilmentValidation.RequiredText("1234567890", "note", 10, context)));

    [Fact]
    public void RequiredText_RejectsATextAboveTheLimit()
    {
        var failures = Run(context => FulfilmentValidation.RequiredText("12345678901", "delivery_note", 10, context));

        Assert.Equal([("delivery_note", "The delivery note field must not be greater than 10 characters.")], failures);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567890")]
    public void OptionalText_AcceptsAbsentAndShortTexts(string? value) =>
        Assert.Empty(Run(context => FulfilmentValidation.OptionalText(value, "note", 10, context)));

    [Fact]
    public void OptionalText_RejectsATextAboveTheLimit()
    {
        var failures = Run(context => FulfilmentValidation.OptionalText("12345678901", "note", 10, context));

        Assert.Equal([("note", "The note field must not be greater than 10 characters.")], failures);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("2026-12-01")]
    [InlineData("12/01/2026")]
    public void LooseDate_AcceptsAbsentAndReadableDates(string? value) =>
        Assert.Empty(Run(context => FulfilmentValidation.LooseDate(value, "confirmed_at", context)));

    [Fact]
    public void LooseDate_RejectsATextThatIsNotADate()
    {
        var failures = Run(context => FulfilmentValidation.LooseDate("tomorrow", "confirmed_at", context));

        Assert.Equal([("confirmed_at", "The confirmed at field must be a valid date.")], failures);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("0.0001")]
    [InlineData("1234.5678")]
    public void PositiveQuantity_AcceptsAPositiveQuantityOfUpToFourDecimals(string value) =>
        Assert.Empty(Run(context => FulfilmentValidation.PositiveQuantity(Parse(value), "quantity", context)));

    [Fact]
    public void PositiveQuantity_RequiresAValue()
    {
        var failures = Run(context => FulfilmentValidation.PositiveQuantity(null, "quantity_received", context));

        Assert.Equal([("quantity_received", "The quantity received field is required.")], failures);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    public void PositiveQuantity_RejectsZeroAndNegativeQuantities(string value)
    {
        var failures = Run(context => FulfilmentValidation.PositiveQuantity(Parse(value), "quantity", context));

        Assert.Equal([("quantity", "The quantity field must be greater than 0.")], failures);
    }

    [Fact]
    public void PositiveQuantity_RejectsMoreThanFourDecimals()
    {
        var failures = Run(context => FulfilmentValidation.PositiveQuantity(1.00001m, "quantity", context));

        Assert.Equal([("quantity", "The quantity field must have 0-4 decimal places.")], failures);
    }

    [Fact]
    public void NonNegative_AcceptsAnAbsentValue() =>
        Assert.Empty(Run(context => FulfilmentValidation.NonNegative(null, "amount", 2, context)));

    [Theory]
    [InlineData("0", 2)]
    [InlineData("10.25", 2)]
    [InlineData("10.123456", 0)]
    public void NonNegative_AcceptsValuesWithinTheDecimals(string value, int decimals) =>
        Assert.Empty(Run(context => FulfilmentValidation.NonNegative(Parse(value), "amount", decimals, context)));

    [Fact]
    public void NonNegative_RejectsANegativeValue()
    {
        var failures = Run(context => FulfilmentValidation.NonNegative(-0.01m, "unit_price", 2, context));

        Assert.Equal([("unit_price", "The unit price field must be at least 0.")], failures);
    }

    [Fact]
    public void NonNegative_RejectsTooManyDecimals()
    {
        var failures = Run(context => FulfilmentValidation.NonNegative(1.005m, "unit_price", 2, context));

        Assert.Equal([("unit_price", "The unit price field must have 0-2 decimal places.")], failures);
    }

    [Fact]
    public void RequiredId_AcceptsAnIdentifier() =>
        Assert.Empty(Run(context => FulfilmentValidation.RequiredId(Guid.NewGuid(), "warehouse_id", context)));

    [Fact]
    public void RequiredId_RejectsAMissingIdentifier()
    {
        var failures = Run(context => FulfilmentValidation.RequiredId(null, "warehouse_id", context));

        Assert.Equal([("warehouse_id", "The warehouse id field is required.")], failures);
    }

    [Fact]
    public void LineField_BuildsTheKeyOfALineMember() => Assert.Equal("lines.3.quantity_received", FulfilmentValidation.LineField(3, "quantity_received"));

    [Fact]
    public void Helpers_RejectAMissingContextOrField()
    {
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.RequiredText<object>("a", "f", 1, null!));
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.OptionalText<object>("a", "f", 1, null!));
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.LooseDate<object>("a", "f", null!));
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.PositiveQuantity<object>(1m, "f", null!));
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.NonNegative<object>(1m, "f", 1, null!));
        Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.RequiredId<object>(null, "f", null!));
        _ = Run(context =>
        {
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.RequiredText("a", null!, 1, context));
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.OptionalText("a", null!, 1, context));
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.LooseDate("a", null!, context));
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.PositiveQuantity(1m, null!, context));
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.NonNegative(1m, null!, 1, context));
            Assert.Throws<ArgumentNullException>(() => FulfilmentValidation.RequiredId(null, null!, context));
        });
    }

    private static decimal Parse(string text) => decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    private static List<(string Field, string Message)> Run(Action<ValidationContext<object>> check)
    {
        var validator = new InlineValidator<object>();
        _ = validator.RuleFor(x => x).Custom((_, context) => check(context));
        return [.. validator.Validate(new object()).Errors.Select(e => (e.PropertyName, e.ErrorMessage))];
    }
}
