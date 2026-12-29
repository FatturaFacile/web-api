// <copyright file="BillDownPaymentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillDownPaymentCommandValidatorTests
{
    private readonly BillDownPaymentCommandValidator _validator = new();

    [Theory]
    [InlineData(0.01)]
    [InlineData(50)]
    [InlineData(100)]
    public async Task APercentageWithinBoundsIsValid(double percentage) =>
        Assert.True((await Validate(WithPercentage(Math.Round((decimal)percentage, 8, MidpointRounding.ToEven)))).IsValid);

    [Theory]
    [InlineData("0.01")]
    [InlineData("25.5")]
    [InlineData("1000")]
    public async Task AnAmountWithTwoDecimalsIsValid(string amount) =>
        Assert.True((await Validate(WithAmount(decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture)))).IsValid);

    [Fact]
    public async Task NeitherPercentageNorAmountIsRefused()
    {
        var result = await Validate(new BillDownPaymentCommand(Guid.NewGuid()));

        Assert.Equal(
            [
                ("amount", "The amount field is required when percentage is not present."),
                ("percentage", "The percentage field is required when amount is not present."),
            ],
            Failures(result));
    }

    [Fact]
    public async Task BothPercentageAndAmountAreRefused()
    {
        var command = new BillDownPaymentCommand(Guid.NewGuid()) { Percentage = Set<decimal?>(10m), Amount = Set<decimal?>(10m) };

        var result = await Validate(command);

        Assert.Equal(
            [
                ("amount", "The amount field prohibits percentage from being present."),
                ("percentage", "The percentage field prohibits amount from being present."),
            ],
            Failures(result));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task ANonPositivePercentageIsRefusedOnce(int percentage) =>
        Assert.Equal([("percentage", "The percentage field must be greater than 0.")], Failures(await Validate(WithPercentage(percentage))));

    [Fact]
    public async Task APercentageAboveOneHundredIsRefused() =>
        Assert.Equal([("percentage", "The percentage field must not be greater than 100.")], Failures(await Validate(WithPercentage(100.01m))));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ANonPositiveAmountIsRefused(int amount) =>
        Assert.Equal([("amount", "The amount field must be greater than 0.")], Failures(await Validate(WithAmount(amount))));

    [Fact]
    public async Task AnAmountWithMoreThanTwoDecimalsIsRefused() =>
        Assert.Equal([("amount", "The amount field must have no more than 2 decimal places.")], Failures(await Validate(WithAmount(10.005m))));

    [Fact]
    public async Task TheOverridesAreChecked()
    {
        var command = WithPercentage(10m) with
        {
            Overrides = new BillingOverrides { Notes = Set<string?>(new string('n', 2001)) },
        };

        var result = await Validate(command);

        Assert.Equal("notes", result.Errors.Single().PropertyName);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static BillDownPaymentCommand WithPercentage(decimal percentage) =>
        new(Guid.NewGuid()) { Percentage = Set<decimal?>(percentage) };

    private static BillDownPaymentCommand WithAmount(decimal amount) =>
        new(Guid.NewGuid()) { Amount = Set<decimal?>(amount) };

    private static (string Field, string Message)[] Failures(ValidationResult result) =>
        [.. result.Errors.Select(e => (e.PropertyName, e.ErrorMessage)).Order()];

    private Task<ValidationResult> Validate(BillDownPaymentCommand command) => _validator.ValidateAsync(command);
}
